# สาวมังกร GPT (สกินนักเวทแปรพักตร์) / WhiteDragonDefect

[简体中文](../../README.md) | [繁體中文](README.zht.md) | [English](README.eng.md) | [한국어](README.kor.md) | [日本語](README.jpn.md) | [Deutsch](README.deu.md) | [Français](README.fra.md) | [Español (ES)](README.spa.md) | [Español (LATAM)](README.esp.md) | [Português (BR)](README.ptb.md) | [Русский](README.rus.md) | [Italiano](README.ita.md) | [Polski](README.pol.md) | [Türkçe](README.tur.md) | **ไทย** | [Bahasa Indonesia](README.ind.md)

ม็อดเปลี่ยนรูปลักษณ์เฉพาะด้านภาพสำหรับ **นักเวทแปรพักตร์ (The Defect)** ใน *Slay the Spire 2* รองรับครบ **16 ภาษาทางการ** และใช้งานร่วมกับ **Sts2SkinManager** และ **STS2-SkinChanger** ได้เต็มรูปแบบ

![Preview](../../preview.png)

## คุณสมบัติเด่น

- **เปลี่ยนรูปลักษณ์ตัวละครครบทุกฉาก**: การต่อสู้ กองไฟ ร้านค้า และหน้าเลือกตัวละคร พร้อมแอนิเมชันโจมตี ตะปบ ป้องกัน ร่ายเวท พลัง กระโดด โดนโจมตี เหนื่อยล้า และวิ่งหนีเมื่อแพ้
- **ภาพการ์ดเฉพาะ 91 ใบ**: แพ็กเป็น Godot 4.5.1 `.pck` (`1000×760` WebP `.ctex`) ทับ `images/packed/card_portraits/defect/` โดยตรง
- **รูปโปรไฟล์และไอคอน**: ภาพหน้าเลือกตัวละคร ไอคอนแถบด้านบน เส้นขอบ และหมุดแผนที่รวมอยู่ใน `WhiteDragonDefect.pck`
- **รองรับ 16 ภาษา (v1.1.1)**: ชื่อและคำอธิบายในหน้าม็อดเปลี่ยนตามภาษาเกมอัตโนมัติ โดยคงชื่อและข้อความเดิมของตัวละครไว้
- **เฉพาะด้านภาพเท่านั้น**: ไม่กระทบระบบการเล่น (`affects_gameplay: false`) และไม่มีม็อดที่ต้องติดตั้งก่อน

## ความเข้ากันได้กับตัวจัดการสกิน

- **Sts2SkinManager**:
  - ตรวจจับอัตโนมัติเป็น**ม็อดสกินผสมของนักเวทแปรพักตร์** (ตัวละคร + การ์ด 91 ใบ)
  - มีภาพตัวอย่าง `preview.png` เมื่อชี้เมาส์
  - สลับภาพการ์ดเดิม/การ์ดม็อด และเปลี่ยนตัวละครแยกจากกันได้
- **STS2-SkinChanger**:
  - ประกาศ `TargetCharacterId = "defect"` แสดงทั้งในรายการ**สกินตัวละคร**และ**สกินการ์ด**อัตโนมัติ
  - สลับใช้งานแยกกันได้ทันที คืนค่าเดิมสะอาด มีพรีวิวและแยกผู้เล่นหลายคน

## วิธีติดตั้ง

1. **Steam Workshop (แนะนำ)**: กดติดตามที่ [Steam Workshop #3811986603](https://steamcommunity.com/sharedfiles/filedetails/?id=3811986603)
2. **ติดตั้งด้วยตนเอง**: ดาวน์โหลด `WhiteDragonDefect-v1.1.1.zip` จาก [Releases](https://github.com/tsubaki5083-dotcom/WhiteDragonDefect/releases) แล้วแตกโฟลเดอร์ `WhiteDragonDefect` ไปไว้ใน `<โฟลเดอร์เกม>/mods/WhiteDragonDefect/`
3. เปิดเกมเพื่อใช้งานได้ทันที หากมี **Sts2SkinManager** หรือ **STS2-SkinChanger** สามารถสลับในเกมได้เลย

## การบิลด์จากซอร์สโค้ด

- สภาพแวดล้อม: .NET 9 SDK, Python 3 + Pillow, `SlayTheSpire2.pck` และ `data_sts2_windows_x86_64/`
- สร้าง `.pck`, `preview.png` และ `src/CardPortraitCatalog.cs`:
  ```bash
  python tools/build_pck.py --game-pck "<path-to-SlayTheSpire2.pck>" --source-assets "<path-to-assets>"
  ```
- คอมไพล์ DLL:
  ```bash
  dotnet build WhiteDragonDefect.csproj -c Release -p:Sts2DataDir="<path-to-data_sts2_windows_x86_64>"
  ```

> หมายเหตุ: ม็อดเฉพาะด้านภาพที่มีเนื้อหา AIGC เวอร์ชัน `v1.1.1` ตรวจสอบแล้วบน `v0.111.x`
