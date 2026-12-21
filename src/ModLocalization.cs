using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;

namespace WhiteDragonDefect;

public readonly record struct LocalizedModInfo(string Name, string Description);

public static class ModLocalization
{
	private static bool _subscribed;

	public static readonly string[] SupportedLanguages = new string[16]
	{
		"deu", "eng", "esp", "fra", "ind", "ita", "jpn", "kor",
		"pol", "ptb", "rus", "spa", "tha", "tur", "zhs", "zht"
	};

	private static readonly Dictionary<string, LocalizedModInfo> Entries = new Dictionary<string, LocalizedModInfo>(StringComparer.OrdinalIgnoreCase)
	{
		["zhs"] = new LocalizedModInfo(
			"GPT龙娘（故障机器人替换外观）",
			"依据白紫色龙娘三视图制作的故障机器人纯视觉外观替换 MOD。替换战斗角色外观、月夜动态选角背景、头像与图标、火堆休息与商店姿态、专属受击/疲惫/逃跑死亡动画，以及 91 张故障机器人卡牌插画。不修改游戏数值与规则，无前置依赖。已适配 STS2 皮肤管理器（Sts2SkinManager）与皮肤切换器（STS2-SkinChanger），支持全部 16 种官方语言。"),
		["zht"] = new LocalizedModInfo(
			"GPT龍娘（故障機器人替換外觀）",
			"依據白紫色龍娘三視圖製作的故障機器人純視覺外觀替換 MOD。替換戰鬥角色外觀、月夜動態選角背景、頭像與圖示、火堆休息與商店姿態、專屬受擊／疲憊／逃跑死亡動畫，以及 91 張故障機器人卡牌插畫。不修改遊戲數值與規則，無前置依賴。已適配 STS2 皮膚管理器（Sts2SkinManager）與皮膚切換器（STS2-SkinChanger），支援全部 16 種官方語言。"),
		["eng"] = new LocalizedModInfo(
			"GPT Dragon Girl (The Defect Skin)",
			"A visual-only replacement skin for The Defect based on a white-and-purple dragon girl design. Replaces combat visuals, animated moonlit character-select background, portraits & map icons, campfire rest and merchant poses, custom hit/low-HP/fleeing-death animations, and all 91 Defect card illustrations. Affects visuals only with no required dependencies. Compatible with Sts2SkinManager and STS2-SkinChanger, with full 16-language support."),
		["kor"] = new LocalizedModInfo(
			"GPT 드래곤 걸 (디펙트 스킨)",
			"흰색과 보라색 백룡 소녀 콘셉트로 제작된 디펙트 전용 비주얼 스킨 모드입니다. 전투 캐릭터 외형, 달밤 애니메이션 캐릭터 선택 배경, 초상화 및 맵 아이콘, 화톳불 휴식/상점 포즈, 피격·저체력·도주 사망 전용 애니메이션, 그리고 디펙트 카드 일러스트 91종을 모두 교체합니다. 게임플레이 수치나 규칙은 변경하지 않으며 선행 모드가 필요 없습니다. Sts2SkinManager 및 STS2-SkinChanger와 호환되며 공식 16개 언어를 모두 지원합니다."),
		["jpn"] = new LocalizedModInfo(
			"GPTドラゴン娘（ディフェクトスキン）",
			"白と紫のドラゴン娘をモチーフにしたディフェクト専用の見た目変更MODです。戦闘グラフィック、月夜のアニメーション付きキャラ選択背景、アイコン・マップマーカー、休憩所・ショップのポーズ、被弾・低HP・逃走敗北アニメ、カードイラスト91枚を差し替えます。ゲームバランス無影響・前提MOD不要。Sts2SkinManagerとSTS2-SkinChangerに対応、公式全16言語をサポートしています。"),
		["deu"] = new LocalizedModInfo(
			"GPT-Drachenmädchen (Skin: Das Defekte)",
			"Ein rein visueller Ersatz-Skin für Das Defekte im weiß-violetten Drachenmädchen-Design. Ersetzt Kampfgrafik, animierten Mondlicht-Auswahlhintergrund, Porträts & Kartensymbole, Lagerfeuer- und Händlerposen, eigene Treffer-/Erschöpfungs-/Flucht-Todesanimationen sowie alle 91 Defekte-Kartenillustrationen. Keine Spielmechanik-Änderungen und keine Abhängigkeiten. Kompatibel mit Sts2SkinManager und STS2-SkinChanger, unterstützt alle 16 offiziellen Sprachen."),
		["fra"] = new LocalizedModInfo(
			"Fille Dragon GPT (Skin : Le Défectueux)",
			"Skin purement visuel pour Le Défectueux inspiré d'une fille dragon blanche et violette. Remplace l'apparence en combat, le fond animé au clair de lune, les portraits/icônes, les poses au feu de camp et chez le marchand, les animations de dégâts/fatigue/fuite et les 91 illustrations de cartes. Sans impact sur le gameplay ni dépendance. Compatible Sts2SkinManager et STS2-SkinChanger, 16 langues officielles."),
		["spa"] = new LocalizedModInfo(
			"Chica Dragón GPT (Aspecto: El Defectuoso)",
			"Un aspecto puramente visual para El Defectuoso basado en una chica dragón blanca y púrpura. Sustituye el aspecto en combate, el fondo animado de selección a la luz de la luna, los retratos e iconos, las poses de descanso y tienda, las animaciones de daño, fatiga y derrota huyendo, y las 91 ilustraciones de cartas del Defectuoso. No modifica la jugabilidad ni requiere dependencias. Compatible con Sts2SkinManager y STS2-SkinChanger, con soporte para los 16 idiomas oficiales."),
		["esp"] = new LocalizedModInfo(
			"Chica Dragón GPT (Aspecto: El Defectuoso)",
			"Un aspecto puramente visual para El Defectuoso basado en una chica dragón blanca y morada. Reemplaza la apariencia en combate, el fondo animado de selección bajo la luna, retratos e íconos, poses de fogata y tienda, animaciones de daño, cansancio y derrota huyendo, y las 91 ilustraciones de cartas de El Defectuoso. No altera la jugabilidad ni requiere dependencias. Compatible con Sts2SkinManager y STS2-SkinChanger, con soporte para los 16 idiomas oficiales."),
		["ptb"] = new LocalizedModInfo(
			"Garota Dragão GPT (Skin: O Defeituoso)",
			"Uma skin puramente visual para O Defeituoso inspirada em uma garota dragão branca e roxa. Substitui o visual de combate, o fundo animado ao luar da seleção de personagem, retratos e ícones, poses de fogueira e loja, animações de dano, fadiga e fuga na derrota, além das 91 ilustrações de cartas do Defeituoso. Não altera a jogabilidade e não exige dependências. Compatível com Sts2SkinManager e STS2-SkinChanger, com suporte a todos os 16 idiomas oficiais."),
		["rus"] = new LocalizedModInfo(
			"Девушка-дракон GPT (Скин: Дефект)",
			"Чисто косметический скин для Дефекта в образе бело-фиолетовой девушки-дракона. Заменяет боевую модель, анимированный лунный фон выбора персонажа, портреты и значки, позы у костра и в магазине, анимации получения урона, усталости и побега при поражении, а также все 91 иллюстрацию карт Дефекта. Не меняет баланс и не требует зависимостей. Совместим с Sts2SkinManager и STS2-SkinChanger, поддерживает все 16 официальных языков."),
		["ita"] = new LocalizedModInfo(
			"Ragazza Drago GPT (Skin: Defect)",
			"Una skin puramente estetica per Defect ispirata a una ragazza drago bianca e viola. Sostituisce l'aspetto in combattimento, lo sfondo animato al chiaro di luna della selezione personaggio, ritratti e icone, pose al falò e dal mercante, animazioni di danno, stanchezza e fuga alla sconfitta, oltre a tutte le 91 illustrazioni delle carte di Defect. Non modifica il gameplay e non richiede dipendenze. Compatibile con Sts2SkinManager e STS2-SkinChanger, con supporto per tutte le 16 lingue ufficiali."),
		["pol"] = new LocalizedModInfo(
			"Smocza Dziewczyna GPT (Skórka: Defekt)",
			"Czysto wizualna skórka dla Defekta przedstawiająca biało-fioletową smoczą dziewczynę. Zastępuje wygląd w walce, animowane księżycowe tło wyboru postaci, portrety i ikony, pozy przy ognisku i w sklepie, animacje trafienia, zmęczenia i ucieczki po porażce oraz wszystkie 91 ilustracji kart Defekta. Nie zmienia rozgrywki ani nie wymaga innych modów. Kompatybilna z Sts2SkinManager i STS2-SkinChanger, obsługuje wszystkie 16 oficjalnych języków."),
		["tur"] = new LocalizedModInfo(
			"GPT Ejderha Kız (Arıza Görünümü)",
			"Arıza için beyaz-mor ejderha kız tasarımına sahip tamamen görsel bir görünüm modu. Savaş görünümünü, ay ışıklı hareketli karakter seçim arka planını, portre ve harita simgelerini, kamp ateşi ve tüccar pozlarını, hasar/düşük can/kaçarak yenilgi animasyonlarını ve 91 Arıza kart çiziminin tamamını değiştirir. Oynanışı etkilemez ve ön koşul mod gerektirmez. Sts2SkinManager ve STS2-SkinChanger ile uyumludur ve 16 resmi dilin tamamını destekler."),
		["tha"] = new LocalizedModInfo(
			"สาวมังกร GPT (สกินนักเวทแปรพักตร์)",
			"ม็อดเปลี่ยนรูปลักษณ์เฉพาะด้านภาพสำหรับนักเวทแปรพักตร์ในธีมสาวมังกรสีขาว-ม่วง เปลี่ยนภาพตัวละครขณะต่อสู้ พื้นหลังหน้าเลือกตัวละครใต้แสงจันทร์แบบเคลื่อนไหว รูปโปรไฟล์และไอคอน ท่าทางที่กองไฟและร้านค้า แอนิเมชันรับความเสียหาย/เหนื่อยล้า/วิ่งหนีเมื่อพ่ายแพ้ รวมถึงภาพการ์ดนักเวทแปรพักตร์ครบทั้ง 91 ใบ ไม่มีผลต่อระบบการเล่นและไม่ต้องใช้ม็อดเสริม รองรับ Sts2SkinManager, STS2-SkinChanger และครบทั้ง 16 ภาษาทางการ"),
		["ind"] = new LocalizedModInfo(
			"Gadis Naga GPT (Skin Si Defect)",
			"Mod skin khusus visual untuk Si Defect bertema gadis naga putih-ungu. Mengganti tampilan pertempuran, latar pemilihan karakter malam bulan beranimasi, potret & ikon peta, pose api unggun dan toko, animasi terkena serangan/lelah/kabur saat kalah, serta seluruh 91 ilustrasi kartu Defect. Tidak mengubah mekanik permainan dan tanpa dependensi wajib. Kompatibel dengan Sts2SkinManager dan STS2-SkinChanger, mendukung seluruh 16 bahasa resmi.")
	};

	public static string NormalizeLanguageCode(string? rawLanguage)
	{
		if (string.IsNullOrWhiteSpace(rawLanguage))
		{
			return "eng";
		}

		string normalized = rawLanguage.Trim().Replace('_', '-').ToLowerInvariant();
		if (Entries.ContainsKey(normalized))
		{
			return normalized;
		}

		if (normalized.StartsWith("zh-hant") || normalized.StartsWith("zh-tw") || normalized.StartsWith("zh-hk") || normalized.StartsWith("zh-mo") || normalized == "tchinese")
		{
			return "zht";
		}
		if (normalized.StartsWith("zh") || normalized == "schinese")
		{
			return "zhs";
		}
		if (normalized.StartsWith("ko") || normalized == "koreana")
		{
			return "kor";
		}
		if (normalized.StartsWith("ja") || normalized == "japanese")
		{
			return "jpn";
		}
		if (normalized.StartsWith("de") || normalized == "german")
		{
			return "deu";
		}
		if (normalized.StartsWith("fr") || normalized == "french")
		{
			return "fra";
		}
		if (normalized == "es-419" || normalized == "es-latam" || normalized == "latam" || normalized.StartsWith("es-mx") || normalized.StartsWith("es-ar") || normalized.StartsWith("es-cl") || normalized.StartsWith("es-co") || normalized.StartsWith("es-pe"))
		{
			return "esp";
		}
		if (normalized.StartsWith("es") || normalized == "spanish")
		{
			return "spa";
		}
		if (normalized.StartsWith("pt") || normalized == "brazilian" || normalized == "portuguese")
		{
			return "ptb";
		}
		if (normalized.StartsWith("ru") || normalized == "russian")
		{
			return "rus";
		}
		if (normalized.StartsWith("it") || normalized == "italian")
		{
			return "ita";
		}
		if (normalized.StartsWith("pl") || normalized == "polish")
		{
			return "pol";
		}
		if (normalized.StartsWith("tr") || normalized == "turkish")
		{
			return "tur";
		}
		if (normalized.StartsWith("th") || normalized == "thai")
		{
			return "tha";
		}
		if (normalized.StartsWith("id") || normalized == "indonesian")
		{
			return "ind";
		}

		return "eng";
	}

	public static string ResolveCurrentLanguage(string? languageOverride = null)
	{
		if (!string.IsNullOrWhiteSpace(languageOverride))
		{
			return NormalizeLanguageCode(languageOverride);
		}

		try
		{
			string? gameLang = LocManager.Instance?.Language;
			if (!string.IsNullOrWhiteSpace(gameLang))
			{
				return NormalizeLanguageCode(gameLang);
			}
		}
		catch
		{
		}

		try
		{
			string godotLocale = TranslationServer.GetLocale();
			if (!string.IsNullOrWhiteSpace(godotLocale))
			{
				return NormalizeLanguageCode(godotLocale);
			}
		}
		catch
		{
		}

		try
		{
			string osLocale = OS.GetLocale();
			if (!string.IsNullOrWhiteSpace(osLocale))
			{
				return NormalizeLanguageCode(osLocale);
			}
		}
		catch
		{
		}

		return NormalizeLanguageCode(CultureInfo.CurrentUICulture.Name);
	}

	public static LocalizedModInfo GetInfo(string? languageOverride = null)
	{
		string code = ResolveCurrentLanguage(languageOverride);
		return Entries.TryGetValue(code, out LocalizedModInfo info) ? info : Entries["eng"];
	}

	public static void Initialize()
	{
		TrySubscribeLocaleChange();
		ApplyToLoadedMod();
	}

	public static void TrySubscribeLocaleChange()
	{
		if (_subscribed)
		{
			return;
		}

		try
		{
			LocManager? instance = LocManager.Instance;
			if (instance != null)
			{
				instance.SubscribeToLocaleChange(OnLocaleChanged);
				_subscribed = true;
			}
		}
		catch
		{
		}
	}

	private static void OnLocaleChanged()
	{
		ApplyToLoadedMod();
	}

	public static bool ApplyToMod(Mod? mod, string? languageOverride = null)
	{
		if (mod?.manifest == null ||
		    !string.Equals(mod.manifest.id, Main.ModId, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}

		LocalizedModInfo info = GetInfo(languageOverride);
		mod.manifest.name = info.Name;
		mod.manifest.description = info.Description;
		return true;
	}

	public static bool ApplyToLoadedMod(string? languageOverride = null)
	{
		bool applied = false;
		try
		{
			foreach (Mod mod in ModManager.Mods)
			{
				if (ApplyToMod(mod, languageOverride))
				{
					applied = true;
				}
			}
		}
		catch
		{
		}

		return applied;
	}
}
