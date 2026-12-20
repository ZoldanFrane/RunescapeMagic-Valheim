using System.Collections.Generic;

namespace RunescapeMagicValheim
{
    public static class ModLocalizationMilestones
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
                // Spectral Axe
                { "ms_axe_1", L(
                    "Fells trees at 15m (requires axe in inventory)",
                    "Срубает деревья на 15м (требуется топор в инвентаре)",
                    "Fällt Bäume auf 15m (Axt im Inventar nötig)",
                    "Abat les arbres à 15m (hache requise)",
                    "Tala árboles a 15m (requiere hacha)",
                    "Derruba árvores a 15m (requer machado)",
                    "Ścina drzewa z 15m (wymaga siekiery)",
                    "15米内伐木（背包需有斧头）",
                    "15m先の木を伐採（斧が必要）",
                    "15m 내 벌목 (도끼 필요)") },
                { "ms_axe_2", L("Stamina cost reduced to 15", "Затраты выносливости снижены до 15", "Ausdauer auf 15 reduziert", "Endurance réduite à 15", "Aguante reducido a 15", "Vigor reduzido para 15", "Koszt wytrzymałości: 15", "耐力消耗降至15", "スタミナ消費が15に減少", "스태미나 소모 15로 감소") },
                { "ms_axe_3", L("Felling radius increased to 10m", "Радиус срубания увеличен до 10 метров", "Radius auf 10m erhöht", "Rayon augmenté à 10m", "Radio aumentado a 10m", "Raio aumentado para 10m", "Promień zwiększony do 10m", "伐木半径增至10米", "伐採範囲が10mに拡大", "벌목 범위 10m로 증가") },
                { "ms_axe_4", L("Stamina cost reduced to 5", "Затраты выносливости снижены до 5", "Ausdauer auf 5 reduziert", "Endurance réduite à 5", "Aguante reducido a 5", "Vigor reduzido para 5", "Koszt wytrzymałości: 5", "耐力消耗降至5", "スタミナ消費が5に減少", "스태미나 소모 5로 감소") },

                // Splinter
                { "ms_spl_1", L(
                    "Splits logs in 10m radius (requires axe in inventory)",
                    "Расщепляет бревна в радиусе 10м (требуется топор в инвентаре)",
                    "Spaltet Stämme im 10m-Radius (Axt nötig)",
                    "Fend les troncs dans 10m (hache requise)",
                    "Astilla troncos en 10m (requiere hacha)",
                    "Estilhaça troncos em 10m (requer machado)",
                    "Rozszczepia kłody w 10m (wymaga siekiery)",
                    "10米内劈木（背包需有斧头）",
                    "10m内の丸太を分割（斧が必要）",
                    "10m 내 통나무 쪼개기 (도끼 필요)") },
                { "ms_spl_2", L("Split radius increased to 15m", "Радиус расщепления увеличен до 15 метров", "Radius auf 15m erhöht", "Rayon augmenté à 15m", "Radio aumentado a 15m", "Raio aumentado para 15m", "Promień zwiększony do 15m", "劈木半径增至15米", "分割範囲が15mに拡大", "쪼개기 범위 15m로 증가") },
                { "ms_spl_3", L("Health cost removed (0 HP)", "Затраты здоровья убраны (0 ОЗ)", "HP-Kosten entfernt (0 HP)", "Coût en PV retiré (0 PV)", "Coste de salud eliminado (0 HP)", "Custo de vida removido (0 HP)", "Usunięto koszt HP (0 HP)", "移除生命消耗（0 HP）", "HP消費なし（0 HP）", "HP 소모 제거 (0 HP)") },
                { "ms_spl_4", L("Stamina cost reduced to 15", "Затраты выносливости снижены до 15", "Ausdauer auf 15 reduziert", "Endurance réduite à 15", "Aguante reducido a 15", "Vigor reduzido para 15", "Koszt wytrzymałości: 15", "耐力消耗降至15", "スタミナ消費が15に減少", "스태미나 소모 15로 감소") },
                { "ms_spl_5", L("Split radius increased to 25m", "Радиус расщепления увеличен до 25 метров", "Radius auf 25m erhöht", "Rayon augmenté à 25m", "Radio aumentado a 25m", "Raio aumentado para 25m", "Promień zwiększony do 25m", "劈木半径增至25米", "分割範囲が25mに拡大", "쪼개기 범위 25m로 증가") },

                // Ore Blast
                { "ms_ore_1", L("Mines stone in 2m radius (pickaxe required)", "Добыча камней в радиусе 2м (требуется кирка в инвентаре)", "Baut Stein in 2m ab (Spitzhacke nötig)", "Mine la pierre dans 2m (pioche requise)", "Mina piedra en 2m (pico requerido)", "Minera pedra em 2m (picareta necessária)", "Wydobywa kamień w 2m (wymaga kilofa)", "2米内采石（需铁镐）", "2m内の石を採掘（ツルハシ必要）", "2m 내 돌 채광 (곡괭이 필요)") },
                { "ms_ore_2", L("Copper & tin mining (any pickaxe)", "Добыча меди и олова (любая кирка)", "Kupfer & Zinn (beliebige Spitzhacke)", "Cuivre & étain (toute pioche)", "Cobre y estaño (cualquier pico)", "Cobre e estanho (qualquer picareta)", "Miedź i cyna (dowolny kilof)", "开采铜矿和锡矿（任意镐）", "銅・錫の採掘（全ツルハシ）", "구리 및 주석 채광 (아무 곡괭이)") },
                { "ms_ore_3", L("Iron mining (bronze pickaxe+)", "Добыча железа (бронзовая кирка или лучше)", "Eisenabbau (Bronzespitzhacke+)", "Fer (pioche en bronze+)", "Hierro (pico de bronce+)", "Ferro (picareta de bronze+)", "Żelazo (kilof z brązu+)", "开采铁矿（青铜镐+）", "鉄の採掘（青銅ツルハシ+）", "철 채광 (청동 곡괭이+)") },
                { "ms_ore_4", L("Silver & obsidian (iron pickaxe+)", "Добыча серебра и обсидиана (железная кирка или лучше)", "Silber & Obsidian (Eisenspitzhacke+)", "Argent & obsidienne (pioche en fer+)", "Plata y obsidiana (pico de hierro+)", "Prata e obsidiana (picareta de ferro+)", "Srebro i obsydian (żelazny kilof+)", "开采银矿与黑曜石（铁镐+）", "銀・黒曜石（鉄ツルハシ+）", "은 및 흑요석 (철 곡괭이+)") },
                { "ms_ore_5", L("Blast radius increased to 4m", "Радиус взрыва увеличен до 4 метров", "Sprengradius auf 4m erhöht", "Rayon d'explosion : 4m", "Radio de explosión: 4m", "Raio de explosão: 4m", "Promień wybuchu: 4m", "爆破半径增至4米", "爆破範囲が4mに拡大", "폭발 범위 4m로 증가") },
                { "ms_ore_6", L("Black marble (black metal pickaxe+)", "Добыча черного мрамора (кирка из черного металла+)", "Schwarzer Marmor (Schwarzmetall+)", "Marbre noir (métal noir+)", "Mármol negro (metal negro+)", "Mármore negro (metal negro+)", "Czarny marmur (czarny metal+)", "开采黑大理石（黑金属镐+）", "黒大理石（黒金属ツルハシ+）", "검은 대리석 (흑금속 곡괭이+)") },
                { "ms_ore_7", L("Flametal mining (ashlands pickaxe)", "Добыча огнеметалла (пепловая кирка)", "Flammenmetall-Abbau", "Flamétal", "Flametal", "Flametal", "Płomienny metal", "开采焰金属", "フラメタル採掘", "플레임메탈 채광") },
                { "ms_ore_8", L("Stamina cost reduced to 10", "Затраты выносливости снижены до 10", "Ausdauer auf 10 reduziert", "Endurance réduite à 10", "Aguante reducido a 10", "Vigor reduzido para 10", "Koszt wytrzymałości: 10", "耐力消耗降至10", "スタミナ消費が10に減少", "스태미나 소모 10으로 감소") },
                { "ms_ore_9", L("Rare ores & ice mining", "Добыча редких руд и льда", "Seltene Erze & Eis", "Minerais rares et glace", "Minerales raros y hielo", "Minérios raros e gelo", "Rzadkie rudy i lód", "开采稀有矿石与冰", "レア鉱石・氷の採掘", "희귀 광석 및 얼음 채광") },
                { "ms_ore_10", L("Blast radius increased to 6m", "Радиус взрыва увеличен до 6 метров", "Sprengradius auf 6m erhöht", "Rayon d'explosion : 6m", "Radio de explosión: 6m", "Raio de explosão: 6m", "Promień wybuchu: 6m", "爆破半径增至6米", "爆破範囲が6mに拡大", "폭발 범위 6m로 증가") },

                // Area Harvest
                { "ms_hrv_1", L("Harvests crops & berries in 5m (15 stam)", "Сбор растений и ягод в радиусе 5м (15 выносливости)", "Ernte in 5m (15 Ausdauer)", "Récolte dans 5m (15 end.)", "Cosecha en 5m (15 agu.)", "Colheita em 5m (15 vig.)", "Zbiór w 5m (15 wyt.)", "5米内收割（15耐力）", "5m内の作物を収穫（スタミナ15）", "5m 내 수확 (스태미나 15)") },
                { "ms_hrv_2", L("Harvest radius increased to 10m", "Радиус сбора увеличен до 10 метров", "Ernteradius auf 10m erhöht", "Rayon augmenté à 10m", "Radio aumentado a 10m", "Raio aumentado para 10m", "Promień zwiększony do 10m", "收割半径增至10米", "収穫範囲が10mに拡大", "수확 범위 10m로 증가") },
                { "ms_hrv_3", L("Stamina cost reduced to 10", "Затраты выносливости снижены до 10", "Ausdauer auf 10 reduziert", "Endurance réduite à 10", "Aguante reducido a 10", "Vigor reduzido para 10", "Koszt wytrzymałości: 10", "耐力消耗降至10", "スタミナ消費が10に減少", "스태미나 소모 10으로 감소") },
                { "ms_hrv_4", L("Auto-pickup directly into inventory", "Автосбор ресурсов сразу в инвентарь", "Auto-Aufsammeln ins Inventar", "Ramassage auto dans l'inventaire", "Auto-recogida al inventario", "Coleta automática ao inventário", "Auto-podnoszenie do ekwipunku", "自动拾取进背包", "インベントリへ自動回収", "인벤토리 자동 회수") },
                { "ms_hrv_5", L("Radius 15m, stamina cost 5", "Радиус увеличен до 15м, затраты снижены до 5", "Radius 15m, Ausdauer 5", "Rayon 15m, end. 5", "Radio 15m, agu. 5", "Raio 15m, vig. 5", "Promień 15m, wyt. 5", "半径15米，耐力消耗5", "範囲15m、スタミナ5", "범위 15m, 스태미나 5") },

                // Instant Grow
                { "ms_grw_1", L("Grows veggies & saplings (6m, 30 stam, 15 HP)", "Рост овощей и саженцев (Радиус: 6м, 30 вын., 15 ОЗ)", "Wachstum für Gemüse (6m, 30 Ausd., 15 HP)", "Croissance légumes (6m, 30 end., 15 PV)", "Crecimiento vegetales (6m, 30 agu., 15 HP)", "Cresce vegetais (6m, 30 vig., 15 HP)", "Wzrost warzyw (6m, 30 wyt., 15 HP)", "催熟蔬菜和树苗（6米，30耐力，15生命）", "野菜・苗木を成長（6m、スタミナ30、HP15）", "채소/묘목 성장 (6m, 스태미나 30, HP 15)") },
                { "ms_grw_2", L("Grows barley, flax, birch & oak", "Выращивание ячменя, льна, берез и дубов", "Gerste, Flachs, Birke & Eiche", "Orge, lin, bouleau & chêne", "Cebada, lino, abedul y roble", "Cevada, linho, bétula e carvalho", "Jęczmień, len, brzoza i dąb", "催熟大麦、亚麻、桦树和橡树", "大麦・亜麻・シラカバ・オーク", "보리, 아마, 자작나무, 참나무") },
                { "ms_grw_3", L("Growth radius increased to 10m", "Радиус мгновенного роста увеличен до 10 метров", "Wachstumsradius auf 10m erhöht", "Rayon augmenté à 10m", "Radio aumentado a 10m", "Raio aumentado para 10m", "Promień zwiększony do 10m", "催熟半径增至10米", "成長範囲が10mに拡大", "성장 범위 10m로 증가") },
                { "ms_grw_4", L("Grows magecaps, puffballs & vineberries", "Выращивание маг-грибов, паффов и пеплоносца", "Magiekappen, Stäublinge & Wein", "Champimages, vesses & vignes", "Setas mágicas, bolitas y vides", "Cogumelos mágicos, bufos e videiras", "Magiczne grzyby i winorośle", "催熟魔菇、菌球与灰烬藤", "メイジキャップ・パフ・ツルベリー", "마법버섯, 퍼프볼, 덩굴열매") },
                { "ms_grw_5", L("Cost reduced to 15 stam & 5 HP", "Затраты снижены до 15 выносливости и 5 ОЗ", "Kosten: 15 Ausdauer, 5 HP", "Coût : 15 end., 5 PV", "Coste: 15 agu., 5 HP", "Custo: 15 vig., 5 HP", "Koszt: 15 wyt., 5 HP", "消耗降至15耐力和5生命", "消費がスタミナ15・HP5に減少", "소모량 스태미나 15, HP 5로 감소") },
                { "ms_grw_6", L("Radius 15m, health cost removed (0 HP)", "Радиус 15м, затраты здоровья убраны (0 ОЗ)", "Radius 15m, 0 HP", "Rayon 15m, 0 PV", "Radio 15m, 0 HP", "Raio 15m, 0 HP", "Promień 15m, 0 HP", "半径15米，0生命消耗", "範囲15m、HP消費0", "범위 15m, HP 소모 0") },

                // Inventory Repair
                { "ms_inv_1", L("Repairs any gear by 20% (30 stam, 20 HP)", "Починка любого снаряжения на 20% (30 вын., 20 ОЗ)", "Reparatur 20% (30 Ausd., 20 HP)", "Réparation 20% (30 end., 20 PV)", "Repara 20% (30 agu., 20 HP)", "Repara 20% (30 vig., 20 HP)", "Naprawa 20% (30 wyt., 20 HP)", "修复装备20%耐久（30耐力，20生命）", "装備を20%修理（スタミナ30、HP20）", "장비 20% 수리 (스태미나 30, HP 20)") },
                { "ms_inv_2", L("Repairs any gear by 40%", "Починка любого снаряжения на 40% прочности", "Reparatur 40%", "Réparation 40%", "Repara 40%", "Repara 40%", "Naprawa 40%", "修复装备40%耐久", "装備を40%修理", "장비 40% 수리") },
                { "ms_inv_3", L("Repairs any gear by 60%", "Починка любого снаряжения на 60% прочности", "Reparatur 60%", "Réparation 60%", "Repara 60%", "Repara 60%", "Naprawa 60%", "修复装备60%耐久", "装備を60%修理", "장비 60% 수리") },
                { "ms_inv_4", L("Repairs any gear by 80%", "Починка любого снаряжения на 80% прочности", "Reparatur 80%", "Réparation 80%", "Repara 80%", "Repara 80%", "Naprawa 80%", "修复装备80%耐久", "装備を80%修理", "장비 80% 수리") },
                { "ms_inv_5", L("Full 100% repair in one cast", "Полная починка любого снаряжения на 100% за применение", "Volle 100% Reparatur", "Réparation complète 100%", "Reparación completa 100%", "Reparo completo 100%", "Pełna naprawa 100%", "一次修复100%耐久", "1回で100%完全修理", "한 번에 100% 완전 수리") },
                { "ms_inv_6", L("Cost reduced to 15 stam & 10 HP", "Затраты снижены до 15 выносливости и 10 ОЗ", "Kosten: 15 Ausdauer, 10 HP", "Coût : 15 end., 10 PV", "Coste: 15 agu., 10 HP", "Custo: 15 vig., 10 HP", "Koszt: 15 wyt., 10 HP", "消耗降至15耐力和10生命", "消費がスタミナ15・HP10に減少", "소모량 스태미나 15, HP 10으로 감소") },
                { "ms_inv_7", L("Health cost removed (0 HP)", "Затраты здоровья убраны (0 ОЗ)", "HP-Kosten entfernt (0 HP)", "Coût en PV retiré (0 PV)", "Coste de salud eliminado (0 HP)", "Custo de vida removido (0 HP)", "Usunięto koszt HP (0 HP)", "移除生命消耗（0 HP）", "HP消費なし（0 HP）", "HP 소모 제거 (0 HP)") },

                // Building Repair
                { "ms_prc_1", L("Repairs buildings in 10m (25 stam, workbench)", "Ремонт построек в радиусе 10м (25 вын., нужен верстак)", "Gebäudereparatur 10m (25 Ausd., Werkbank)", "Répare bâtiments 10m (25 end., établi)", "Repara 10m (25 agu., mesa)", "Repara 10m (25 vig., bancada)", "Naprawa 10m (25 wyt., warsztat)", "10米内修复建筑（25耐力，需工作台）", "10m内の建物を修理（スタミナ25、作業台）", "10m 내 건물 수리 (스태미나 25, 작업대)") },
                { "ms_prc_2", L("Repair radius increased to 15m", "Радиус ремонта увеличен до 15 метров", "Radius auf 15m erhöht", "Rayon augmenté à 15m", "Radio aumentado a 15m", "Raio aumentado para 15m", "Promień zwiększony do 15m", "修复半径增至15米", "修理範囲が15mに拡大", "수리 범위 15m로 증가") },
                { "ms_prc_3", L("No workbench required nearby", "Ремонт построек без наличия верстака рядом", "Keine Werkbank nötig", "Sans établi requis", "Sin mesa de trabajo", "Sem bancada necessária", "Bez warsztatu", "无需附近有工作台", "作業台不要", "작업대 불필요") },
                { "ms_prc_4", L("Stamina cost reduced to 10", "Затраты выносливости снижены до 10", "Ausdauer auf 10 reduziert", "Endurance réduite à 10", "Aguante reducido a 10", "Vigor reduzido para 10", "Koszt wytrzymałości: 10", "耐力消耗降至10", "スタミナ消費が10に減少", "스태미나 소모 10으로 감소") },
                { "ms_prc_5", L("Repair radius increased to 25m", "Радиус ремонта увеличен до 25 метров", "Radius auf 25m erhöht", "Rayon augmenté à 25m", "Radio aumentado a 25m", "Raio aumentado para 25m", "Promień zwiększony do 25m", "修复半径增至25米", "修理範囲が25mに拡大", "수리 범위 25m로 증가") },

                // Overdrive
                { "ms_od_1", L("Processes 3 items in 10m (40 stam, 25 HP)", "Переработка 3 ед. сырья в механизмах 10м (40 вын., 25 ОЗ)", "3 Einheiten in 10m (40 Ausd., 25 HP)", "3 objets dans 10m (40 end., 25 PV)", "3 unidades en 10m (40 agu., 25 HP)", "3 itens em 10m (40 vig., 25 HP)", "3 szt. w 10m (40 wyt., 25 HP)", "10米内加速处理3个材料（40耐力，25生命）", "10m内で3個処理（スタミナ40、HP25）", "10m 내 3개 가속 (스태미나 40, HP 25)") },
                { "ms_od_2", L("Instant processing up to 5 items", "Мгновенная переработка до 5 ед. сырья", "Bis zu 5 Einheiten sofort", "Jusqu'à 5 objets instant.", "Hasta 5 unidades", "Até 5 itens", "Do 5 szt. natychmiast", "瞬间处理最多5个材料", "最大5個まで瞬間処理", "최대 5개 즉시 처리") },
                { "ms_od_3", L("Radius 15m, up to 10 items", "Радиус 15м, переработка до 10 ед. сырья", "Radius 15m, bis zu 10 Einheiten", "Rayon 15m, jusqu'à 10 objets", "Radio 15m, hasta 10", "Raio 15m, até 10 itens", "Promień 15m, do 10 szt.", "半径15米，最多10个材料", "範囲15m、最大10個", "범위 15m, 최대 10개") },
                { "ms_od_4", L("Cost reduced to 20 stam & 10 HP", "Затраты снижены до 20 выносливости и 10 ОЗ", "Kosten: 20 Ausdauer, 10 HP", "Coût : 20 end., 10 PV", "Coste: 20 agu., 10 HP", "Custo: 20 vig., 10 HP", "Koszt: 20 wyt., 10 HP", "消耗降至20耐力和10生命", "消費がスタミナ20・HP10に減少", "소모량 스태미나 20, HP 10으로 감소") },
                { "ms_od_5", L("Radius 15m, ALL items, 0 HP cost", "Радиус 15м, переработка ВСЕГО сырья без затрат ОЗ", "Radius 15m, ALLE Einheiten, 0 HP", "Rayon 15m, TOUT, 0 PV", "Radio 15m, TODO, 0 HP", "Raio 15m, TUDO, 0 HP", "Promień 15m, WSZYSTKO, 0 HP", "半径15米，全部材料，0生命消耗", "範囲15m、全材料、HP消費0", "범위 15m, 전체 재료, HP 0") }
            };
    }
}
