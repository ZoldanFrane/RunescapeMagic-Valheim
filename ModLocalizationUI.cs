using System.Collections.Generic;

namespace RunescapeMagicValheim
{
    public static class ModLocalizationUI
    {
        public static string Get(SupportedLang lang, string key)
        {
            if (_map.TryGetValue(key, out Dictionary<SupportedLang, string> d))
            {
                if (d.TryGetValue(lang, out string val)) return val;
                if (d.TryGetValue(SupportedLang.English, out string en)) return en;
            }
            return null;
        }

        private static Dictionary<SupportedLang, string> L(
            string en, string ru, string de, string fr, string es,
            string pt, string pl, string zh, string ja, string ko)
        {
            return new Dictionary<SupportedLang, string>
            {
                { SupportedLang.English, en },
                { SupportedLang.Russian, ru },
                { SupportedLang.German, de },
                { SupportedLang.French, fr },
                { SupportedLang.Spanish, es },
                { SupportedLang.Portuguese, pt },
                { SupportedLang.Polish, pl },
                { SupportedLang.Chinese, zh },
                { SupportedLang.Japanese, ja },
                { SupportedLang.Korean, ko }
            };
        }

        private static readonly Dictionary<string, Dictionary<SupportedLang, string>> _map =
            new Dictionary<string, Dictionary<SupportedLang, string>>
            {
                // Wand item
                { "wand_name", L(
                    "Magic Wand", "Волшебная палочка", "Zauberstab", "Baguette magique", "Varita mágica",
                    "Varinha Mágica", "Magiczna Różdżka", "魔法杖", "魔法の杖", "마법 지팡이") },
                { "wand_desc", L(
                    "<color=#ffd700>Utility magic</color>\nRMB — choose spell\nLMB — cast spell",
                    "<color=#ffd700>Бытовая магия</color>\nПКМ — выбор заклинания\nЛКМ — сотворение магии",
                    "<color=#ffd700>Nützlichkeitsmagie</color>\nRM — Zauber wählen\nLM — Zauber wirken",
                    "<color=#ffd700>Magie utilitaire</color>\nClic D — choisir le sort\nClic G — lancer le sort",
                    "<color=#ffd700>Magia útil</color>\nClic D — elegir hechizo\nClic I — lanzar hechizo",
                    "<color=#ffd700>Magia utilitária</color>\nBotão D — escolher feitiço\nBotão E — lançar feitiço",
                    "<color=#ffd700>Magia użytkowa</color>\nPPM — wybór zaklęcia\nLPM — rzucenie zaklęcia",
                    "<color=#ffd700>实用魔法</color>\n右键 — 选择法术\n左键 — 施放法术",
                    "<color=#ffd700>実用魔法</color>\n右クリック — 呪文選択\n左クリック — 詠唱",
                    "<color=#ffd700>유틸리티 마법</color>\n우클릭 — 주문 선택\n좌클릭 — 시전") },

                // Skill names
                { "skill_wood", L("WOODCUTTING", "РУБКА ЛЕСА", "HOLZFÄLLEN", "BÛCHERONNAGE", "TALA", "LENHADOR", "DRWALSTWO", "伐木", "伐採", "벌목") },
                { "skill_pick", L("MINING", "ШАХТЕР", "BERGBAU", "MINAGE", "MINERÍA", "MINERAÇÃO", "GÓRNICTWO", "采矿", "採掘", "채광") },
                { "skill_farm", L("FARMING", "ЗЕМЛЕДЕЛИЕ", "LANDWIRTSCHAFT", "AGRICULTURE", "AGRICULTURA", "AGRICULTURA", "ROLNICTWO", "耕种", "農業", "농사") },
                { "skill_craft", L("CRAFTING", "РЕМЕСЛО", "HANDWERK", "ARTISANAT", "ARTESANÍA", "ARTESANATO", "RZEMIOSŁO", "制作", "工芸", "제작") },

                // Spell names
                { "spell_axe", L("Spectral Axe", "Призрачный топор", "Geisteraxt", "Hache spectrale", "Hacha espectral", "Machado Espectral", "Widmowy Topór", "幽灵之斧", "スペクトルアックス", "스펙트럴 도끼") },
                { "spell_splinter", L("Splinter", "Расщепление", "Spalten", "Fendre", "Astillar", "Estilhaçar", "Rozszczepienie", "裂木术", "スプリンター", "스플린터") },
                { "spell_ore", L("Ore Blast", "Рудный взрыв", "Erzsprengung", "Explosion de minerai", "Explosión de mineral", "Explosão de Minério", "Wysadzanie Rud", "爆裂采矿", "オアブラスト", "광석 폭발") },
                { "spell_harvest", L("Area Harvest", "Сбор в радиусе", "Flächenernte", "Récolte de zone", "Cosecha en área", "Colheita em Área", "Zbiór Obszarowy", "范围收割", "範囲収穫", "범위 수확") },
                { "spell_grow", L("Instant Grow", "Мгновенный рост", "Sofortwachstum", "Croissance instantanée", "Crecimiento instantáneo", "Crescimento Instantâneo", "Natychmiastowy Wzrost", "瞬间催熟", "瞬間成長", "즉시 성장") },
                { "spell_inv_rep", L("Inventory Repair", "Ремонт снаряжения", "Ausrüstungsreparatur", "Réparation d'équipement", "Reparación de equipo", "Reparo de Equipamento", "Naprawa Ekwipunku", "装备修复", "装備修理", "장비 수리") },
                { "spell_piece_rep", L("Building Repair", "Ремонт построек", "Gebäudereparatur", "Réparation de bâtiments", "Reparación de estructuras", "Reparo de Construções", "Naprawa Budynków", "建筑修复", "建築修理", "건물 수리") },
                { "spell_overdrive", L("Overdrive", "Овердрайв механизмов", "Überladung", "Surcharge", "Sobrecarga", "Sobrecarga", "Przeciążenie", "超频驱动", "オーバードライブ", "오버드라이브") },

                // Radial Menu Labels
                { "ui_stam", L("STAM", "ВЫНОСЛ.", "AUSD.", "END.", "AGU.", "VIG.", "WYT.", "耐力", "スタミナ", "스태미나") },
                { "ui_hp", L("HP", "ОЗ", "HP", "PV", "HP", "HP", "HP", "生命", "HP", "HP") },
                { "ui_req", L("REQ", "ТРЕБ", "ERF", "REQ", "REQ", "REQ", "WYM", "需要", "必要", "필요") },
                { "ui_cur", L("CUR", "ТЕК", "AKT", "ACT", "ACT", "ATU", "OBEC", "当前", "現在", "현재") },
                { "ui_lv", L("LV", "УР.", "ST.", "NIV.", "NIV.", "NV.", "POZ.", "等级", "LV", "LV") },
                { "ui_desc_title", L("DESCRIPTION", "ОПИСАНИЕ", "BESCHREIBUNG", "DESCRIPTION", "DESCRIPCIÓN", "DESCRIÇÃO", "OPIS", "说明", "説明", "설명") },
                { "ui_modes_hdr", L("Mode descriptions:", "Описание режимов:", "Modi:", "Description des modes :", "Modos:", "Modos:", "Tryby:", "模式说明：", "モード説明:", "모드 설명:") },
                { "ui_modes_hint", L("(Switch: Mouse Wheel)", "(Смена: Колесо мыши)", "(Wechsel: Mausrad)", "(Changer : Molette)", "(Cambiar: Rueda)", "(Trocar: Roda)", "(Zmiana: Kółko)", "(切换: 滚轮)", "(切替: ホイール)", "(전환: 휠)") },
                { "ui_upgrades_hdr", L("Progress and upgrades:", "Прогресс и улучшения:", "Fortschritt & Upgrades:", "Progrès et améliorations :", "Progreso y mejoras:", "Progresso e melhorias:", "Postęp i ulepszenia:", "进度与强化：", "進行と強化:", "진행 및 강화:") },
                { "ui_requires_lv", L("[Requires {0} lv.]", "[Требуется {0} ур.]", "[Erfordert St. {0}]", "[Requis niv. {0}]", "[Requiere niv. {0}]", "[Requer nv. {0}]", "[Wymaga poz. {0}]", "[需要 {0} 级]", "[必要Lv.{0}]", "[{0} Lv 필요]") },

                // Mode names
                { "mode_axe_0_n", L("Lumberjack", "Режим лесоруба", "Holzfäller", "Bûcheron", "Leñador", "Lenhador", "Drwal", "伐木模式", "伐採モード", "벌목 모드") },
                { "mode_axe_0_d", L("Fells only standing mature trees", "Срубает только целые стоячие деревья", "Fällt nur stehende Bäume", "Abat uniquement les arbres sur pied", "Tala solo árboles en pie", "Derruba apenas árvores em pé", "Ścina tylko stojące drzewa", "只砍伐直立的成年树木", "立木のみを伐採", "서 있는 나무만 벌목") },
                { "mode_axe_1_n", L("Brushcutter", "Режим кустореза", "Freischneider", "Débroussailleur", "Desbrozadora", "Roçadeira", "Kosa", "割灌模式", "草刈りモード", "제초 모드") },
                { "mode_axe_1_d", L("Cuts bushes, saplings & young beech (protects mature trees & stumps)", "Срубает кустарники, молодняк и бук (не трогает взрослые деревья и пни)", "Schneidet Büsche & junge Buchen", "Coupe buissons et jeunes hêtres", "Corta arbustos y hayas jóvenes", "Corta arbustos e faias jovens", "Ścina krzewy i młode buki", "清除灌木和幼苗（保护大树与树桩）", "茂みや若木を伐採（大木・切り株は保護）", "덤불과 어린 나무 제거 (성목·그루터기 보호)") },

                { "mode_spl_0_n", L("Standard", "Стандартный режим", "Standard", "Standard", "Estándar", "Padrão", "Standardowy", "标准模式", "標準モード", "기본 모드") },
                { "mode_spl_0_d", L("Splits all fallen logs in full radius", "Расщепляет бревна в полном радиусе действия", "Spaltet alle Stämme im Radius", "Fend les troncs dans le rayon", "Astilla troncos en el radio", "Estilhaça troncos no raio", "Rozszczepia kłody w zasięgu", "劈开范围内的所有倒木", "範囲内の丸太をすべて分割", "범위 내 모든 통나무 쪼개기") },
                { "mode_spl_1_n", L("Targeted", "Точечный режим", "Gezielt", "Ciblé", "Dirigido", "Alvo", "Celowany", "精确模式", "ピンポイント", "단일 모드") },
                { "mode_spl_1_d", L("Splits targeted log or stump (0 HP cost)", "Расщепляет выбранное бревно или пенёк под прицелом (без затрат здоровья)", "Spaltet gezielten Stamm/Stumpf (0 HP)", "Fend le tronc ou la souche visé (0 PV)", "Astilla tronco/tocón apuntado (0 HP)", "Estilhaça tronco/toco alvo (0 HP)", "Rozszczepia wskazaną kłodę lub pień (0 HP)", "只劈开瞄准的倒木或树桩（0生命）", "狙った丸太・切り株のみ（HP消費0）", "조준한 통나무/그루터기만 (HP 0)") },

                { "mode_ore_0_n", L("Standard", "Стандартный режим", "Standard", "Standard", "Estándar", "Padrão", "Standardowy", "标准模式", "標準モード", "기본 모드") },
                { "mode_ore_0_d", L("Blasts ore veins and rocks in full radius", "Подрывает рудные жилы и валуны в полном радиусе", "Sprengt Erzadern & Felsen im Radius", "Explose minerais et rochers", "Detona vetas y rocas en el radio", "Explode minérios e rochas", "Wysadza rudy i skały", "爆破范围内的矿脉和岩石", "範囲内の鉱脈・岩を爆破", "범위 내 광맥과 바위 폭파") },
                { "mode_ore_1_n", L("Compact", "Компактный режим", "Kompakt", "Compact", "Compacto", "Compacto", "Kompaktowy", "紧凑模式", "コンパクト", "소형 모드") },
                { "mode_ore_1_d", L("Half radius and half stamina cost", "Уменьшенный вдвое радиус взрыва и сниженный вдвое расход выносливости", "Halber Radius & halbe Ausdauer", "Rayon et endurance réduits de moitié", "Mitad de radio y aguante", "Metade do raio e vigor", "Połowa zasięgu i kosztu", "半径和耐力消耗减半", "範囲とスタミナ消費が半分", "범위 및 스태미나 절반") },
                { "mode_ore_2_n", L("Pickaxe Strike", "Режим кирки", "Spitzhacken-Schlag", "Coup de pioche", "Golpe de pico", "Golpe de Picareta", "Uderzenie kilofem", "镐击模式", "ツルハシ撃", "곡괭이 타격") },
                { "mode_ore_2_d", L("Single targeted strike (low stamina)", "Точечный удар по жиле под прицелом (низкий расход выносливости)", "Gezielter Schlag (wenig Ausdauer)", "Frappe ciblée (faible coût)", "Golpe preciso (bajo coste)", "Golpe preciso (baixo custo)", "Pojedyncze uderzenie (niski koszt)", "单体精准敲击（低耐力）", "狙った一点のみ（低スタミナ）", "단일 정밀 타격 (저비용)") },

                { "mode_hrv_0_n", L("Standard", "Стандартный режим", "Standard", "Standard", "Estándar", "Padrão", "Standardowy", "标准模式", "標準モード", "기본 모드") },
                { "mode_hrv_0_d", L("Harvests all ripe crops, berries & mushrooms in radius", "Собирает все спелые культуры, ягоды и грибы в радиусе", "Erntet alle reifen Pflanzen im Radius", "Récolte toutes les cultures mûres", "Cosecha todos los cultivos maduros", "Colhe todas as plantações maduras", "Zbiera wszystkie dojrzałe plony", "收割范围内所有成熟作物", "範囲内の成熟作物を全収穫", "범위 내 모든 성숙 작물 수확") },
                { "mode_hrv_1_n", L("Ground Pickup", "Режим подбора", "Aufsammeln", "Ramassage", "Recogida", "Coleta", "Podnoszenie", "地面拾取", "地面回収", "바닥 줍기") },
                { "mode_hrv_1_d", L("Collects only loose ground items into inventory", "Собирает только лежащие на земле ресурсы прямо в инвентарь", "Sammelt nur lose Gegenstände ein", "Ramasse uniquement les objets au sol", "Recoge solo objetos del suelo", "Coleta apenas itens no chão", "Podnosi tylko przedmioty z ziemi", "只拾取地面的掉落物进背包", "地面のアイテムのみ回収", "바닥 아이템만 인벤토리로 회수") },
                { "mode_hrv_2_n", L("Targeted", "Точечный сбор", "Gezielte Ernte", "Récolte ciblée", "Cosecha selectiva", "Colheita Alvo", "Zbiór celowany", "指定收割", "選別収穫", "선별 수확") },
                { "mode_hrv_2_d", L("Collects only the crop or item type under crosshair", "Собирает только урожай или лежащие предметы того вида, на который наведен прицел", "Erntet nur den anvisierten Typ", "Récolte uniquement le type visé", "Cosecha solo el tipo apuntado", "Colhe apenas o tipo mirado", "Zbiera tylko wskazany typ", "只收割准星所指的同种作物/物品", "狙った種類のみ収穫", "조준한 종류만 수확") },

                { "mode_grw_0_n", L("Standard", "Стандартный режим", "Standard", "Standard", "Estándar", "Padrão", "Standardowy", "标准模式", "標準モード", "기본 모드") },
                { "mode_grw_0_d", L("Instantly grows all crops and saplings in radius", "Мгновенно ускоряет рост всех культур и саженцев в радиусе", "Lässt alle Pflanzen im Radius wachsen", "Fait pousser toutes les plantes", "Hace crecer todo en el radio", "Cresce todas as plantas no raio", "Przyspiesza wzrost w zasięgu", "瞬间催熟范围内所有作物和树苗", "範囲内の全作物を瞬間成長", "범위 내 모든 작물 즉시 성장") },
                { "mode_grw_1_n", L("Compact", "Компактный режим", "Kompakt", "Compact", "Compacto", "Compacto", "Kompaktowy", "紧凑模式", "コンパクト", "소형 모드") },
                { "mode_grw_1_d", L("Half radius and half cost", "Уменьшенный вдвое радиус роста (расход ресурсов уменьшен вдвое)", "Halber Radius & halbe Kosten", "Rayon et coût réduits de moitié", "Mitad de radio y coste", "Metade do raio e custo", "Połowa zasięgu i kosztu", "半径和消耗减半", "範囲と消費が半分", "범위와 소모량 절반") },
                { "mode_grw_2_n", L("Targeted", "Точечный рост", "Gezieltes Wachstum", "Croissance ciblée", "Crecimiento selectivo", "Crescimento Alvo", "Wzrost celowany", "指定催熟", "選別成長", "선별 성장") },
                { "mode_grw_2_d", L("Grows only the crop type under crosshair (half cost)", "Ускоряет рост только саженцев того вида, на который наведен прицел (расход уменьшен вдвое)", "Wächst nur den anvisierten Typ", "Fait pousser le type visé", "Crece solo el tipo apuntado", "Cresce apenas o tipo mirado", "Tylko wskazany gatunek", "只催熟准星所指的同种作物（减半消耗）", "狙った種類のみ成長（消費半分）", "조준한 종류만 성장 (소모 절반)") },

                { "mode_inv_0_n", L("Self Inventory", "Свой инвентарь", "Eigenes Inventar", "Mon inventaire", "Mi inventario", "Meu inventário", "Własny ekwipunek", "自身背包", "自分インベントリ", "내 인벤토리") },
                { "mode_inv_0_d", L("Repairs gear and tools in your inventory", "Чинит экипировку и инструменты в вашем инвентаре", "Repariert deine Ausrüstung", "Répare votre équipement", "Repara tu equipo", "Repara seu equipamento", "Naprawia twój ekwipunek", "修复自己背包中的装备", "自分の装備を修理", "내 인벤토리 장비 수리") },
                { "mode_inv_1_n", L("Target Mode", "Режим прицела", "Zielmodus", "Mode cible", "Modo objetivo", "Modo alvo", "Tryb celu", "目标模式", "ターゲット", "대상 모드") },
                { "mode_inv_1_d", L("Repairs items in chest, armor stand, or ally", "Чинит вещи в сундуке, на стойке или у союзника под прицелом", "Repariert Truhe, Ständer oder Verbündeten", "Repare coffre, support ou allié", "Repara cofre, soporte o aliado", "Repara baú, suporte ou aliado", "Naprawia skrzynię, stojak lub sojusznika", "修复准星所指箱子、盔甲架或队友的装备", "箱・マネキン・味方の装備を修理", "상자·거치대·아군 장비 수리") },

                { "mode_prc_0_n", L("Standard Repair", "Стандартный ремонт", "Standard-Reparatur", "Réparation standard", "Reparación estándar", "Reparo padrão", "Standardowa naprawa", "标准修复", "標準修理", "기본 수리") },
                { "mode_prc_0_d", L("Restores damaged buildings to 100% HP", "Восстанавливает прочность поврежденных построек до 100%", "Repariert Gebäude auf 100%", "Répare les bâtiments à 100%", "Repara estructuras al 100%", "Repara construções para 100%", "Naprawia budynki do 100%", "将受损建筑恢复至100%耐久", "建物を100%まで修理", "건물을 100%까지 수리") },
                { "mode_prc_1_n", L("Fortify", "Режим укрепления", "Verstärken", "Fortifier", "Fortificar", "Fortificar", "Wzmocnienie", "加固模式", "強化モード", "강화 모드") },
                { "mode_prc_1_d", L("Boosts building HP up to 150% (+50% shield)", "Временно поднимает прочность построек до 150% (+50% щит)", "Erhöht Gebäude-HP auf 150%", "Monte les PV des bâtiments à 150%", "Aumenta la vida al 150%", "Aumenta vida para 150%", "Zwiększa HP budynków do 150%", "临时将建筑耐久提升至150%（+50%护盾）", "建物耐久を150%まで強化", "건물 내구도를 150%로 강화") },

                { "mode_od_0_n", L("Standard", "Стандартный режим", "Standard", "Standard", "Estándar", "Padrão", "Standardowy", "标准模式", "標準モード", "기본 모드") },
                { "mode_od_0_d", L("Overdrives all furnaces and stations in radius", "Перегружает все печи и механизмы в радиусе действия", "Überlädt alle Öfen im Radius", "Surcharge tous les fours", "Sobrecarga todas las estaciones", "Sobrecarga todas as estações", "Przeciąża wszystkie piece", "超频范围内的所有熔炉和工作站", "範囲内の設備を全加速", "범위 내 모든 설비 가속") },
                { "mode_od_1_n", L("Targeted", "Точечный разгон", "Gezielte Überladung", "Surcharge ciblée", "Sobrecarga selectiva", "Sobrecarga alvo", "Przeciążenie celowane", "指定超频", "単体加速", "단일 가속") },
                { "mode_od_1_d", L("Overdrives only the targeted station (half cost)", "Перегружает только ту станцию, на которую направлен прицел (расход уменьшен вдвое)", "Überlädt nur die Zielstation (halbe Kosten)", "Surcharge la station visée", "Sobrecarga la estación apuntada", "Sobrecarga a estação alvo", "Tylko wskazana stacja", "只超频瞄准的设备（减半消耗）", "狙った設備のみ加速（消費半分）", "조준한 설비만 가속 (소모 절반)") },

                // Messages
                { "msg_req_skill", L(
                    "Requires {0} lv. {1} (current: {2})",
                    "Требуется {0} ур. {1} (текущий: {2})",
                    "Erfordert {0} St. {1} (aktuell: {2})",
                    "Requis {0} niv. {1} (actuel : {2})",
                    "Requiere {0} niv. {1} (actual: {2})",
                    "Requer {0} nv. {1} (atual: {2})",
                    "Wymaga {0} poz. {1} (obecnie: {2})",
                    "需要 {0} 等级 {1}（当前：{2}）",
                    "{0} Lv.{1} が必要（現在: {2}）",
                    "{0} Lv.{1} 필요 (현재: {2})") },
                { "msg_mode_locked", L(
                    "{0} unlocks at skill level {1}!",
                    "{0} открывается на {1} уровне навыка!",
                    "{0} wird auf Stufe {1} freigeschaltet!",
                    "{0} se débloque au niveau {1} !",
                    "{0} se desbloquea en el nivel {1}!",
                    "{0} desbloqueia no nível {1}!",
                    "{0} odblokowuje się na poziomie {1}!",
                    "{0} 将在技能 {1} 级解锁！",
                    "{0} はスキルLv.{1}で解放されます！",
                    "{0}은(는) 스킬 Lv.{1}에 해금됩니다!") },
                { "msg_repaired_by", L(
                    "{0} repaired your equipment!",
                    "{0} восстановил прочность вашего снаряжения!",
                    "{0} hat deine Ausrüstung repariert!",
                    "{0} a réparé votre équipement !",
                    "{0} reparó tu equipo!",
                    "{0} reparou seu equipamento!",
                    "{0} naprawił twój ekwipunek!",
                    "{0} 修复了你的装备！",
                    "{0} があなたの装備を修理しました！",
                    "{0}님이 당신의 장비를 수리했습니다!") },
                { "msg_no_stam", L(
                    "Not enough stamina! Need: {0}",
                    "Недостаточно выносливости! Нужно: {0}",
                    "Nicht genug Ausdauer! Benötigt: {0}",
                    "Endurance insuffisante ! Requis : {0}",
                    "Aguante insuficiente! Necesario: {0}",
                    "Vigor insuficiente! Necessário: {0}",
                    "Za mało wytrzymałości! Potrzeba: {0}",
                    "耐力不足！需要：{0}",
                    "スタミナ不足！必要: {0}",
                    "스태미나 부족! 필요: {0}") },
                { "msg_no_hp", L(
                    "Not enough health! Need: {0}",
                    "Недостаточно здоровья! Нужно: {0}",
                    "Nicht genug Leben! Benötigt: {0}",
                    "Santé insuffisante ! Requis : {0}",
                    "Salud insuficiente! Necesario: {0}",
                    "Vida insuficiente! Necessário: {0}",
                    "Za mało zdrowia! Potrzeba: {0}",
                    "生命不足！需要：{0}",
                    "HP不足！必要: {0}",
                    "체력 부족! 필요: {0}") },

                // Extra stats labels
                { "stat_range_rad", L("{0} | Range: 20m | Radius: {1}m", "{0} | Дальность: 20м | Радиус: {1}м", "{0} | Reichweite: 20m | Radius: {1}m", "{0} | Portée : 20m | Rayon : {1}m", "{0} | Alcance: 20m | Radio: {1}m", "{0} | Alcance: 20m | Raio: {1}m", "{0} | Zasięg: 20m | Promień: {1}m", "{0} | 射程: 20m | 半径: {1}m", "{0} | 射程: 20m | 範囲: {1}m", "{0} | 사거리: 20m | 범위: {1}m") },
                { "stat_radius", L("Radius: {0}m", "Радиус: {0}м", "Radius: {0}m", "Rayon : {0}m", "Radio: {0}m", "Raio: {0}m", "Promień: {0}m", "半径: {0}m", "範囲: {0}m", "범위: {0}m") },
                { "stat_compact", L("Compact radius: {0}m", "Компактный радиус: {0}м", "Kompakter Radius: {0}m", "Rayon compact : {0}m", "Radio compacto: {0}m", "Raio compacto: {0}m", "Kompaktowy promień: {0}m", "紧凑半径: {0}m", "小範囲: {0}m", "소형 범위: {0}m") },
                { "stat_spl_tgt", L("Targeted split (log / stump)", "Точечное расщепление (дерево / пенёк)", "Gezieltes Spalten (Stamm / Stumpf)", "Fente ciblée (tronc / souche)", "Astilla dirigida (tronco / tocón)", "Estilhaço alvo (tronco / toco)", "Celowane rozszczepienie (kłoda / pień)", "精确裂木（倒木/树桩）", "単体分割（丸太/切り株）", "단일 쪼개기 (통나무/그루터기)") },
                { "stat_ore_pick", L("Targeted pickaxe strike", "Точечный удар киркой", "Gezielter Spitzhackenschlag", "Coup de pioche ciblé", "Golpe de pico dirigido", "Golpe de picareta alvo", "Celowane uderzenie kilofem", "精确镐击", "単体ツルハシ撃", "단일 곡괭이 타격") },
                { "stat_hrv_pick", L("Ground pickup: {0}m", "Сбор с земли: {0}м", "Aufsammeln: {0}m", "Ramassage : {0}m", "Recogida: {0}m", "Coleta: {0}m", "Podnoszenie: {0}m", "地面拾取: {0}m", "地面回収: {0}m", "바닥 줍기: {0}m") },
                { "stat_hrv_tgt", L("Targeted crop: {0}m", "Точечный сбор: {0}м", "Gezielte Ernte: {0}m", "Récolte ciblée : {0}m", "Cosecha selectiva: {0}m", "Colheita alvo: {0}m", "Celowany zbiór: {0}m", "指定收割: {0}m", "選別収穫: {0}m", "선별 수확: {0}m") },
                { "stat_hrv_auto", L("Radius: {0}m (Auto-pickup)", "Радиус: {0}м (Автоподбор)", "Radius: {0}m (Auto)", "Rayon : {0}m (Auto)", "Radio: {0}m (Auto)", "Raio: {0}m (Auto)", "Promień: {0}m (Auto)", "半径: {0}m（自动拾取）", "範囲: {0}m (自動回収)", "범위: {0}m (자동 줍기)") },
                { "stat_grw_tgt", L("Targeted growth: {0}m", "Точечный рост: {0}м", "Gezieltes Wachstum: {0}m", "Croissance ciblée : {0}m", "Crecimiento selectivo: {0}m", "Crescimento alvo: {0}m", "Celowany wzrost: {0}m", "指定催熟: {0}m", "選別成長: {0}m", "선별 성장: {0}m") },
                { "stat_inv_self", L("Own inventory ({0}%)", "Свой инвентарь ({0}% прочности)", "Eigenes Inventar ({0}%)", "Mon inventaire ({0}%)", "Mi inventario ({0}%)", "Meu inventário ({0}%)", "Własny ekwipunek ({0}%)", "自身背包 ({0}%)", "自分 ({0}%)", "내 인벤토리 ({0}%)") },
                { "stat_inv_tgt", L("Chest / stand / ally ({0}%)", "Сундук / стойка / союзник ({0}%)", "Truhe / Ständer / Verbündeter ({0}%)", "Coffre / support / allié ({0}%)", "Cofre / soporte / aliado ({0}%)", "Baú / suporte / aliado ({0}%)", "Skrzynia / stojak / sojusznik ({0}%)", "箱子/盔甲架/队友 ({0}%)", "箱/マネキン/味方 ({0}%)", "상자/거치대/아군 ({0}%)") },
                { "stat_prc_std", L("Repair buildings: {0}m", "Ремонт построек: {0}м", "Reparatur: {0}m", "Réparation : {0}m", "Reparación: {0}m", "Reparo: {0}m", "Naprawa: {0}m", "建筑修复: {0}m", "修理範囲: {0}m", "수리 범위: {0}m") },
                { "stat_prc_fort", L("Fortify to 150%: {0}m", "Укрепление до 150%: {0}м", "Verstärken 150%: {0}m", "Fortification 150% : {0}m", "Fortificación 150%: {0}m", "Fortificação 150%: {0}m", "Wzmocnienie 150%: {0}m", "加固至150%: {0}m", "強化150%: {0}m", "강화 150%: {0}m") },
                { "stat_od_std", L("Radius: {0}m ({1})", "Радиус: {0}м ({1})", "Radius: {0}m ({1})", "Rayon : {0}m ({1})", "Radio: {0}m ({1})", "Raio: {0}m ({1})", "Promień: {0}m ({1})", "半径: {0}m ({1})", "範囲: {0}m ({1})", "범위: {0}m ({1})") },
                { "stat_od_tgt", L("Targeted ({0})", "Точечный разгон ({0})", "Gezielt ({0})", "Ciblé ({0})", "Dirigido ({0})", "Alvo ({0})", "Celowany ({0})", "单台 ({0})", "単体 ({0})", "단일 ({0})") },
                { "stat_all", L("All items", "Всё сырьё", "Alle", "Tout", "Todo", "Tudo", "Wszystko", "全部材料", "全材料", "전체") },
                { "stat_upto", L("Up to {0}", "До {0} ед.", "Bis {0}", "Jusqu'à {0}", "Hasta {0}", "Até {0}", "Do {0}", "最多 {0}", "{0}個まで", "최대 {0}") }
            };
    }
}
