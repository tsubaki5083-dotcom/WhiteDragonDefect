#!/usr/bin/env python3
"""
Builds WhiteDragonDefect.pck, preview.png, and src/CardPortraitCatalog.cs
for full compatibility with Vanilla STS2, Sts2SkinManager, and STS2-SkinChanger.
"""

from __future__ import annotations

import argparse
import hashlib
import io
import os
import re
import shutil
import struct
from pathlib import Path
from PIL import Image, ImageFilter

MAGIC_GDPC = b"GDPC"
PCK_FORMAT_V3 = 3
GODOT_MAJOR, GODOT_MINOR, GODOT_PATCH = 4, 5, 1
PACK_REL_FILEBASE = 2
PCK_FILE_BASE = 112

GST2_MAGIC = b"GST2"
GST2_VERSION = 1
GST2_FLAGS_NO_MIPMAPS = 0x0D000000
GST2_MIPMAP_LIMIT = 0xFFFFFFFF
GST2_DATA_FORMAT_WEBP = 2
IMAGE_FORMAT_RGB8 = 4
IMAGE_FORMAT_RGBA8 = 5


def read_pck_index(pck_path: Path) -> tuple[int, dict[str, tuple[int, int]]]:
    with pck_path.open("rb") as f:
        if f.read(4) != MAGIC_GDPC:
            raise ValueError(f"Not a GDPC PCK: {pck_path}")
        fmt, _maj, _min, _pat, _flags = struct.unpack("<5I", f.read(20))
        file_base = struct.unpack("<Q", f.read(8))[0]
        if fmt >= 3:
            dir_off = struct.unpack("<Q", f.read(8))[0]
            f.seek(dir_off)
        else:
            f.seek(64, 1)
        count = struct.unpack("<I", f.read(4))[0]
        index: dict[str, tuple[int, int]] = {}
        for _ in range(count):
            plen = struct.unpack("<I", f.read(4))[0]
            path = f.read(plen).rstrip(b"\x00").decode("utf-8", "replace")
            off, size = struct.unpack("<QQ", f.read(16))
            f.read(16)  # md5
            if fmt >= 2:
                f.read(4)  # flags
            index[path] = (file_base + off, size)
        return file_base, index


def read_pck_entry(pck_path: Path, index: dict[str, tuple[int, int]], entry: str) -> bytes:
    off, size = index[entry]
    with pck_path.open("rb") as f:
        f.seek(off)
        return f.read(size)


def make_gst2_webp_ctex(img: Image.Image, *, rgba: bool, lossless: bool = False, quality: int = 92) -> bytes:
    converted = img.convert("RGBA" if rgba else "RGB")
    w, h = converted.size
    buf = io.BytesIO()
    if lossless:
        converted.save(buf, format="WEBP", lossless=True, quality=100, method=6)
    else:
        converted.save(buf, format="WEBP", quality=quality, method=6)
    webp_bytes = buf.getvalue()
    img_fmt = IMAGE_FORMAT_RGBA8 if rgba else IMAGE_FORMAT_RGB8
    header = (
        GST2_MAGIC
        + struct.pack(
            "<9I",
            GST2_VERSION,
            w,
            h,
            GST2_FLAGS_NO_MIPMAPS,
            GST2_MIPMAP_LIMIT,
            0,
            0,
            0,
            GST2_DATA_FORMAT_WEBP,
        )
        + struct.pack("<HHIII", w, h, 0, img_fmt, len(webp_bytes))
    )
    return header + webp_bytes


def make_import_text(uid: str, ctex_res_path: str) -> bytes:
    text = (
        "[remap]\n\n"
        'importer="texture"\n'
        'type="CompressedTexture2D"\n'
        f'uid="{uid}"\n'
        f'path="{ctex_res_path}"\n'
        "metadata={\n"
        '"vram_texture": false\n'
        "}\n"
    )
    return text.encode("utf-8")


def parse_import_meta(import_bytes: bytes) -> tuple[str, str]:
    text = import_bytes.decode("utf-8", "replace")
    uid_m = re.search(r'uid="([^"]+)"', text)
    path_m = re.search(r'path(?:\.[a-z0-9_]+)?="(res://[^"]+)"', text)
    if not uid_m or not path_m:
        raise ValueError(f"Could not parse uid/path from .import:\n{text}")
    return uid_m.group(1), path_m.group(1)


def inject_root_scene_meta(tscn_bytes: bytes, meta_line: str = "metadata/WhiteDragonDefect = true") -> bytes:
    text = tscn_bytes.decode("utf-8")
    if meta_line in text:
        return tscn_bytes
    # Insert right after the root [node ...] block's script = ... line (or right after [node ...]).
    m = re.search(r'(\[node [^\]]+\]\r?\n(?:[^\[]*?script\s*=\s*[^\r\n]+\r?\n)?)', text)
    if not m:
        raise ValueError("Could not find root [node] block in .tscn")
    insert_pos = m.end(1)
    updated = text[:insert_pos] + meta_line + "\n" + text[insert_pos:]
    return updated.encode("utf-8")


def write_pck_v3(out_path: Path, files: dict[str, bytes]) -> None:
    ordered = sorted(files.items(), key=lambda kv: kv[0])
    body = bytearray()
    entries: list[tuple[str, int, int, bytes]] = []
    for path, data in ordered:
        pad_body = (-len(body)) % 16
        if pad_body:
            body.extend(b"\x00" * pad_body)
        rel_off = len(body)
        body.extend(data)
        entries.append((path, rel_off, len(data), hashlib.md5(data).digest()))

    dir_offset = PCK_FILE_BASE + len(body)
    out_path.parent.mkdir(parents=True, exist_ok=True)
    with out_path.open("wb") as f:
        f.write(MAGIC_GDPC)
        f.write(
            struct.pack(
                "<5I",
                PCK_FORMAT_V3,
                GODOT_MAJOR,
                GODOT_MINOR,
                GODOT_PATCH,
                PACK_REL_FILEBASE,
            )
        )
        f.write(struct.pack("<QQ", PCK_FILE_BASE, dir_offset))
        f.write(b"\x00" * (PCK_FILE_BASE - 40))
        f.write(body)
        f.write(struct.pack("<I", len(entries)))
        for path, rel_off, size, md5 in entries:
            pb = path.encode("utf-8")
            # Always include at least 1 NUL byte and align to 4 bytes (matches Godot PCKPacker).
            aligned_len = ((len(pb) + 4) // 4) * 4
            f.write(struct.pack("<I", aligned_len))
            f.write(pb)
            f.write(b"\x00" * (aligned_len - len(pb)))
            f.write(struct.pack("<QQ", rel_off, size))
            f.write(md5)
            f.write(struct.pack("<I", 0))


def build_select_portrait(dragon_idle: Image.Image) -> Image.Image:
    # Exact replica of original SelectPortrait.cs crop & purple gradient backdrop (176x260).
    sx = dragon_idle.width / 1024.0
    sy = dragon_idle.height / 1536.0
    x0 = round(404.0 * sx)
    y0 = round(8.0 * sy)
    cw = round(320.0 * sx)
    ch = round(473.0 * sy)
    cropped = dragon_idle.crop((x0, y0, x0 + cw, y0 + ch)).convert("RGBA")
    cropped = cropped.resize((176, 260), Image.Resampling.LANCZOS)

    bg = Image.new("RGBA", (176, 260))
    c0 = (0x21, 0x19, 0x2F)
    c1 = (0x4D, 0x3A, 0x65)
    px = bg.load()
    for y in range(260):
        t = y / 259.0
        r = round(c0[0] + (c1[0] - c0[0]) * t)
        g = round(c0[1] + (c1[1] - c0[1]) * t)
        b = round(c0[2] + (c1[2] - c0[2]) * t)
        for x in range(176):
            px[x, y] = (r, g, b, 255)
    bg.alpha_composite(cropped)
    return bg


def build_face_icon(dragon_idle: Image.Image, size: int) -> Image.Image:
    # Exact replica of Main.Face() crop (408, 20, 320, 320) -> size x size.
    cropped = dragon_idle.crop((408, 20, 408 + 320, 20 + 320)).convert("RGBA")
    return cropped.resize((size, size), Image.Resampling.LANCZOS)


def build_face_outline(face_128: Image.Image) -> Image.Image:
    alpha = face_128.getchannel("A")
    dilated = alpha.filter(ImageFilter.MaxFilter(7))
    outline = Image.new("RGBA", face_128.size, (255, 255, 255, 0))
    outline.putalpha(dilated)
    return outline


def build_preview_png(selection_bg: Image.Image, dragon_idle: Image.Image) -> Image.Image:
    # 512x640 rich preview card for Sts2SkinManager hover preview.
    target_w, target_h = 512, 640
    bg_ratio = selection_bg.width / selection_bg.height
    tgt_ratio = target_w / target_h
    if bg_ratio > tgt_ratio:
        new_h = target_h
        new_w = round(target_h * bg_ratio)
    else:
        new_w = target_w
        new_h = round(target_w / bg_ratio)
    bg = selection_bg.convert("RGBA").resize((new_w, new_h), Image.Resampling.LANCZOS)
    left = (new_w - target_w) // 2
    top = (new_h - target_h) // 2
    canvas = bg.crop((left, top, left + target_w, top + target_h))

    # Scale dragon_idle to fit comfortably inside 512x640 using its non-transparent bbox.
    bbox = dragon_idle.getbbox()
    fg = dragon_idle.crop(bbox) if bbox else dragon_idle
    scale = min((target_w * 0.90) / fg.width, (target_h * 0.92) / fg.height)
    fg_resized = fg.resize((round(fg.width * scale), round(fg.height * scale)), Image.Resampling.LANCZOS)
    dx = (target_w - fg_resized.width) // 2
    dy = target_h - fg_resized.height - 14
    canvas.alpha_composite(fg_resized, (dx, dy))
    return canvas.convert("RGB")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "--game-pck",
        type=Path,
        default=Path(r"C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"),
    )
    parser.add_argument(
        "--source-assets",
        type=Path,
        default=Path(r"C:\Program Files (x86)\Steam\steamapps\workshop\content\2868840\3811986603\assets"),
    )
    parser.add_argument(
        "--project-root",
        type=Path,
        default=Path(__file__).resolve().parent.parent,
    )
    args = parser.parse_args()

    print(f"Reading game PCK index: {args.game_pck}")
    _, base_idx = read_pck_index(args.game_pck)

    pck_files: dict[str, bytes] = {}

    # 1. Character scenes (vanilla scenes tagged with metadata/WhiteDragonDefect = true)
    for scene_path in [
        "scenes/creature_visuals/defect.tscn",
        "scenes/rest_site/characters/defect_rest_site.tscn",
        "scenes/merchant/characters/defect_merchant.tscn",
    ]:
        raw = read_pck_entry(args.game_pck, base_idx, scene_path)
        pck_files[scene_path] = inject_root_scene_meta(raw)
        print(f"  + {scene_path} ({len(pck_files[scene_path])} bytes)")

    # 2. Character select portrait, top panel icon + outline, map marker
    dragon_idle = Image.open(args.source_assets / "dragon_idle.png").convert("RGBA")
    selection_bg = Image.open(args.source_assets / "selection_bg.png").convert("RGBA")

    select_portrait = build_select_portrait(dragon_idle)
    face_128 = build_face_icon(dragon_idle, 128)
    face_outline = build_face_outline(face_128)
    map_marker = build_face_icon(dragon_idle, 64)

    icon_specs = [
        ("images/packed/character_select/char_select_defect.png.import", select_portrait, True),
        ("images/ui/top_panel/character_icon_defect.png.import", face_128, True),
        ("images/ui/top_panel/character_icon_defect_outline.png.import", face_outline, True),
        ("images/packed/map/icons/map_marker_defect.png.import", map_marker, True),
    ]
    for imp_path, img, lossless in icon_specs:
        uid, base_ctex = parse_import_meta(read_pck_entry(args.game_pck, base_idx, imp_path))
        # Normalize .bptc.ctex / .s3tc.ctex -> plain .ctex (vram_texture=false) for cross-GPU compatibility.
        clean_ctex_res = re.sub(r"\.(?:bptc|s3tc|etc2|astc)\.ctex$", ".ctex", base_ctex)
        clean_ctex_rel = clean_ctex_res.removeprefix("res://")
        pck_files[imp_path] = make_import_text(uid, clean_ctex_res)
        pck_files[clean_ctex_rel] = make_gst2_webp_ctex(img, rgba=True, lossless=lossless)
        print(f"  + {imp_path} -> {clean_ctex_rel} ({len(pck_files[clean_ctex_rel])} bytes)")

    # 3. All 91 Defect card portraits -> images/packed/card_portraits/defect/{entry}.png.import + .ctex
    base_cards: dict[str, tuple[str, str]] = {}
    for p in base_idx:
        if p.startswith("images/packed/card_portraits/defect/") and p.endswith(".png.import") and "/beta/" not in p:
            entry = p.split("/")[-1][: -len(".png.import")]
            base_cards[entry.replace("_", "").lower()] = (entry, p)

    cards_dir = args.source_assets / "cards"
    catalog_lines: list[str] = []
    card_count = 0
    for png_path in sorted(cards_dir.glob("*.png")):
        stem = png_path.stem
        key = stem.replace("_", "").lower()
        if key not in base_cards:
            raise KeyError(f"Card PNG {png_path.name} did not match any Defect card in SlayTheSpire2.pck")
        entry, imp_path = base_cards[key]
        uid, base_ctex = parse_import_meta(read_pck_entry(args.game_pck, base_idx, imp_path))
        ctex_rel = base_ctex.removeprefix("res://")

        with Image.open(png_path) as card_img:
            resized = card_img.convert("RGB").resize((1000, 760), Image.Resampling.LANCZOS)
            ctex_bytes = make_gst2_webp_ctex(resized, rgba=False, lossless=False, quality=92)

        pck_files[imp_path] = make_import_text(uid, base_ctex)
        pck_files[ctex_rel] = ctex_bytes
        catalog_lines.append(
            f'\t\t["{stem}"] = "res://images/packed/card_portraits/defect/{entry}.png",'
        )
        card_count += 1

    print(f"  + Packed {card_count} Defect card portraits (1000x760 WebP GST2 .ctex)")

    # Write src/CardPortraitCatalog.cs
    catalog_cs = args.project_root / "src" / "CardPortraitCatalog.cs"
    catalog_cs.write_text(
        "using System;\n"
        "using System.Collections.Generic;\n\n"
        "namespace WhiteDragonDefect;\n\n"
        "internal static class CardPortraitCatalog\n"
        "{\n"
        "\tpublic static readonly IReadOnlyDictionary<string, string> Paths = new Dictionary<string, string>(StringComparer.Ordinal)\n"
        "\t{\n"
        + "\n".join(catalog_lines)
        + "\n\t};\n"
        "}\n",
        encoding="utf-8",
        newline="\n",
    )
    print(f"Wrote {catalog_cs}")

    # Stage dist/WhiteDragonDefect
    dist_dir = args.project_root / "dist" / "WhiteDragonDefect"
    dist_dir.mkdir(parents=True, exist_ok=True)
    pck_out = dist_dir / "WhiteDragonDefect.pck"
    write_pck_v3(pck_out, pck_files)
    print(f"Wrote {pck_out} ({pck_out.stat().st_size / 1024 / 1024:.2f} MB, {len(pck_files)} entries)")

    # Write preview.png
    preview = build_preview_png(selection_bg, dragon_idle)
    preview_out = dist_dir / "preview.png"
    preview.save(preview_out, format="PNG", optimize=True)
    print(f"Wrote {preview_out} ({preview_out.stat().st_size / 1024:.1f} KB)")

    # Copy manifest + runtime pose/bg assets (without duplicate 145 MB loose cards/)
    shutil.copy2(args.project_root / "WhiteDragonDefect.json", dist_dir / "WhiteDragonDefect.json")
    dist_assets = dist_dir / "assets"
    dist_poses = dist_assets / "poses"
    dist_poses.mkdir(parents=True, exist_ok=True)
    for name in ["dragon_idle.png", "selection_bg.png"]:
        shutil.copy2(args.source_assets / name, dist_assets / name)
    for pose_png in sorted((args.source_assets / "poses").glob("*.png")):
        shutil.copy2(pose_png, dist_poses / pose_png.name)
    print(f"Copied character & pose assets to {dist_assets}")


if __name__ == "__main__":
    main()
