using System.Collections.Generic;
using UnityEngine;

namespace RunescapeMagicValheim
{
    public enum SupportedLang
    {
        English,
        Russian,
        German,
        French,
        Spanish,
        Portuguese,
        Polish,
        Chinese,
        Japanese,
        Korean
    }

    public static class ModLocalization
    {
        public static SupportedLang CurrentLanguage { get; private set; } = SupportedLang.English;

        public static void DetectLanguage()
        {
            string valheimLang = null;
            try
            {
                if (Localization.instance != null)
                    valheimLang = Localization.instance.GetSelectedLanguage();
            }
            catch { }

            if (!string.IsNullOrEmpty(valheimLang))
            {
                string l = valheimLang.ToLowerInvariant();
                if (l.Contains("russian")) { CurrentLanguage = SupportedLang.Russian; return; }
                if (l.Contains("german")) { CurrentLanguage = SupportedLang.German; return; }
                if (l.Contains("french")) { CurrentLanguage = SupportedLang.French; return; }
                if (l.Contains("spanish")) { CurrentLanguage = SupportedLang.Spanish; return; }
                if (l.Contains("portuguese")) { CurrentLanguage = SupportedLang.Portuguese; return; }
                if (l.Contains("polish")) { CurrentLanguage = SupportedLang.Polish; return; }
                if (l.Contains("chinese")) { CurrentLanguage = SupportedLang.Chinese; return; }
                if (l.Contains("japanese")) { CurrentLanguage = SupportedLang.Japanese; return; }
                if (l.Contains("korean")) { CurrentLanguage = SupportedLang.Korean; return; }
                if (l.Contains("english")) { CurrentLanguage = SupportedLang.English; return; }
            }

            switch (Application.systemLanguage)
            {
                case SystemLanguage.Russian:
                case SystemLanguage.Ukrainian:
                case SystemLanguage.Belarusian:
                    CurrentLanguage = SupportedLang.Russian;
                    break;
                case SystemLanguage.German:
                    CurrentLanguage = SupportedLang.German;
                    break;
                case SystemLanguage.French:
                    CurrentLanguage = SupportedLang.French;
                    break;
                case SystemLanguage.Spanish:
                    CurrentLanguage = SupportedLang.Spanish;
                    break;
                case SystemLanguage.Portuguese:
                    CurrentLanguage = SupportedLang.Portuguese;
                    break;
                case SystemLanguage.Polish:
                    CurrentLanguage = SupportedLang.Polish;
                    break;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                    CurrentLanguage = SupportedLang.Chinese;
                    break;
                case SystemLanguage.Japanese:
                    CurrentLanguage = SupportedLang.Japanese;
                    break;
                case SystemLanguage.Korean:
                    CurrentLanguage = SupportedLang.Korean;
                    break;
                default:
                    CurrentLanguage = SupportedLang.English;
                    break;
            }
        }

        public static string T(string key)
        {
            if (_translations.TryGetValue(key, out Dictionary<SupportedLang, string> map))
            {
                if (map.TryGetValue(CurrentLanguage, out string val))
                    return val;
                if (map.TryGetValue(SupportedLang.English, out string en))
                    return en;
            }
            string uiVal = ModLocalizationUI.Get(CurrentLanguage, key);
            if (uiVal != null) return uiVal;
            string msVal = ModLocalizationMilestones.Get(CurrentLanguage, key);
            if (msVal != null) return msVal;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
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

        private static readonly Dictionary<string, Dictionary<SupportedLang, string>> _translations =
            new Dictionary<string, Dictionary<SupportedLang, string>>
            {
                // Categories / Sections
                { "cat_general", L(
                    "00. General", "00. Общие настройки", "00. Allgemein", "00. Général", "00. General",
                    "00. Geral", "00. Ogólne", "00. 通用设置", "00. 一般設定", "00. 일반 설정") },
                { "cat_axe", L(
                    "01. Spectral Axe", "01. Призрачный топор", "01. Geisteraxt", "01. Hache spectrale", "01. Hacha espectral",
                    "01. Machado Espectral", "01. Widmowy Topór", "01. 幽灵之斧", "01. スペクトルアックス", "01. 스펙트럴 도끼") },
                { "cat_splinter", L(
                    "02. Splinter", "02. Расщепление", "02. Spalten", "02. Fendre", "02. Astillar",
                    "02. Estilhaçar", "02. Rozszczepienie", "02. 裂木术", "02. スプリンター", "02. 스플린터") },
                { "cat_ore", L(
                    "03. Ore Blast", "03. Рудный взрыв", "03. Erzsprengung", "03. Explosion de minerai", "03. Explosión de mineral",
                    "03. Explosão de Minério", "03. Wysadzanie Rud", "03. 爆裂采矿", "03. オアブラスト", "03. 광석 폭발") },
                { "cat_harvest", L(
                    "04. Area Harvest", "04. Сбор в радиусе", "04. Flächenernte", "04. Récolte de zone", "04. Cosecha en área",
                    "04. Colheita em Área", "04. Zbiór Obszarowy", "04. 范围收割", "04. 範囲収穫", "04. 범위 수확") },
                { "cat_grow", L(
                    "05. Instant Grow", "05. Мгновенный рост", "05. Sofortwachstum", "05. Croissance instantanée", "05. Crecimiento instantáneo",
                    "05. Crescimento Instantâneo", "05. Natychmiastowy Wzrost", "05. 瞬间催熟", "05. 瞬間成長", "05. 즉시 성장") },
                { "cat_inv_repair", L(
                    "06. Inventory Repair", "06. Ремонт снаряжения", "06. Ausrüstungsreparatur", "06. Réparation d'équipement", "06. Reparación de equipo",
                    "06. Reparo de Equipamento", "06. Naprawa Ekwipunku", "06. 装备修复", "06. 装備修理", "06. 장비 수리") },
                { "cat_piece_repair", L(
                    "07. Building Repair", "07. Ремонт построек", "07. Gebäudereparatur", "07. Réparation de bâtiments", "07. Reparación de estructuras",
                    "07. Reparo de Construções", "07. Naprawa Budynków", "07. 建筑修复", "07. 建築修理", "07. 건물 수리") },
                { "cat_overdrive", L(
                    "08. Overdrive", "08. Овердрайв", "08. Überladung", "08. Surcharge", "08. Sobrecarga",
                    "08. Sobrecarga", "08. Przeciążenie", "08. 超频驱动", "08. オーバードライブ", "08. 오버드라이브") },

                // General settings
                { "name_global_stam", L(
                    "Global Stamina Multiplier", "Общий множитель выносливости", "Globaler Ausdauer-Multiplikator", "Multiplicateur global d'endurance", "Multiplicador global de aguante",
                    "Multiplicador global de vigor", "Globalny mnożnik wytrzymałości", "全局耐力消耗倍率", "全体スタミナ倍率", "전체 스태미나 배율") },
                { "desc_global_stam", L(
                    "Multiplies stamina cost for all spells (1.0 = default, 0.0 = free). Synced with host.",
                    "Умножает расход выносливости всех заклинаний (1.0 = стандарт, 0.0 = бесплатно). Синхронизируется с хостом.",
                    "Multipliziert den Ausdauerverbrauch aller Zauber (1.0 = Standard, 0.0 = kostenlos). Wird mit Host synchronisiert.",
                    "Multiplie le coût en endurance de tous les sorts (1.0 = défaut, 0.0 = gratuit). Synchronisé avec l'hôte.",
                    "Multiplica el coste de aguante de todos los hechizos (1.0 = defecto, 0.0 = gratis). Sincronizado con el host.",
                    "Multiplica o custo de vigor de todos os feitiços (1.0 = padrão, 0.0 = grátis). Sincronizado com o host.",
                    "Mnoży koszt wytrzymałości wszystkich zaklęć (1.0 = domyślnie, 0.0 = za darmo). Synchronizowane z hostem.",
                    "缩放所有法术的耐力消耗（1.0 = 默认，0.0 = 免费）。与主机同步。",
                    "すべての呪文のスタミナ消費倍率（1.0 = 標準、0.0 = 無料）。ホストと同期。",
                    "모든 주문의 스태미나 소모 배율 (1.0 = 기본, 0.0 = 무료). 호스트와 동기화됨.") },

                { "name_global_hp", L(
                    "Global Health Multiplier", "Общий множитель здоровья", "Globaler Lebens-Multiplikator", "Multiplicateur global de santé", "Multiplicador global de salud",
                    "Multiplicador global de vida", "Globalny mnożnik zdrowia", "全局生命消耗倍率", "全体体力消費倍率", "전체 체력 소모 배율") },
                { "desc_global_hp", L(
                    "Multiplies health (HP) cost for all spells (1.0 = default, 0.0 = free). Synced with host.",
                    "Умножает расход здоровья (ОЗ) всех заклинаний (1.0 = стандарт, 0.0 = бесплатно). Синхронизируется с хостом.",
                    "Multipliziert den HP-Verbrauch aller Zauber (1.0 = Standard, 0.0 = kostenlos). Wird mit Host synchronisiert.",
                    "Multiplie le coût en PV de tous les sorts (1.0 = défaut, 0.0 = gratuit). Synchronisé avec l'hôte.",
                    "Multiplica el coste de salud (HP) de todos los hechizos (1.0 = defecto, 0.0 = gratis). Sincronizado con el host.",
                    "Multiplica o custo de vida (HP) de todos os feitiços (1.0 = padrão, 0.0 = grátis). Sincronizado com o host.",
                    "Mnoży koszt zdrowia (HP) wszystkich zaklęć (1.0 = domyślnie, 0.0 = za darmo). Synchronizowane z hostem.",
                    "缩放所有法术的生命值消耗（1.0 = 默认，0.0 = 免费）。与主机同步。",
                    "すべての呪文のHP消費倍率（1.0 = 標準、0.0 = 無料）。ホストと同期。",
                    "모든 주문의 HP 소모 배율 (1.0 = 기본, 0.0 = 무료). 호스트와 동기화됨.") },

                { "name_global_rad", L(
                    "Global Radius Multiplier (Max 2.0x)", "Общий множитель радиуса (макс. 2.0x)", "Globaler Radius-Multiplikator (Max. 2.0x)", "Multiplicateur global de rayon (Max 2.0x)", "Multiplicador global de radio (Máx. 2.0x)",
                    "Multiplicador global de raio (Máx. 2.0x)", "Globalny mnożnik zasięgu (Maks. 2.0x)", "全局半径倍率（上限2.0x）", "全体範囲倍率（最大2.0x）", "전체 범위 배율 (최대 2.0x)") },
                { "desc_global_rad", L(
                    "Multiplies spell radius for all spells. Combined global × spell multiplier is strictly capped at 2.0x.",
                    "Умножает радиус всех заклинаний. Итоговый множитель (общий × заклинание) жёстко ограничен 2.0x.",
                    "Multipliziert den Radius aller Zauber. Der kombinierte Faktor ist strikt auf 2.0x begrenzt.",
                    "Multiplie le rayon de tous les sorts. Le produit combiné est strictement plafonné à 2.0x.",
                    "Multiplica el radio de todos los hechizos. El factor combinado está limitado a 2.0x.",
                    "Multiplica o raio de todos os feitiços. O fator combinado é limitado a 2.0x.",
                    "Mnoży zasięg wszystkich zaklęć. Łączny mnożnik jest ściśle ograniczony do 2.0x.",
                    "缩放所有法术的影响半径。全局与单个法术倍率相乘后上限严格为2.0x。",
                    "全呪文の効果範囲倍率。全体×個別の合計倍率は最大2.0xに制限されます。",
                    "모든 주문의 범위 배율. 전체 × 개별 합산 배율은 최대 2.0x로 제한됩니다.") },

                { "name_global_upg_lvl", L(
                    "Global Upgrade Level Multiplier", "Общий множитель уровней прокачки", "Globaler Upgrade-Stufen-Multiplikator", "Multiplicateur global des paliers", "Multiplicador global de mejoras",
                    "Multiplicador global de evolução", "Globalny mnożnik poziomów ulepszeń", "全局升级等级倍率", "全体強化レベル倍率", "전체 강화 레벨 배율") },
                { "desc_global_upg_lvl", L(
                    "Scales skill level thresholds for all spell upgrades (0.5x = twice as fast, 1.0x = default). Synced with host.",
                    "Масштабирует требуемые уровни для улучшений всех заклинаний (0.5x = вдвое быстрее, 1.0x = стандарт). Синхронизируется с хостом.",
                    "Skaliert die Fertigkeitsstufen für alle Zauber-Verbesserungen (0.5x = doppelt so schnell). Mit Host synchronisiert.",
                    "Ajuste les niveaux requis pour toutes les améliorations (0.5x = deux fois plus vite). Synchronisé avec l'hôte.",
                    "Escala los niveles requeridos para todas las mejoras (0.5x = el doble de rápido). Sincronizado con el host.",
                    "Ajusta os níveis para todas as melhorias (0.5x = duas vezes mais rápido). Sincronizado com o host.",
                    "Skaluje poziomy wymagane do wszystkich ulepszeń (0.5x = dwa razy szybciej). Synchronizowane z hostem.",
                    "缩放所有法术升级所需的技能等级（0.5x = 快一倍，1.0x = 默认）。与主机同步。",
                    "全呪文の強化に必要なスキルレベル倍率（0.5x = 2倍速い）。ホストと同期。",
                    "모든 주문 강화에 필요한 스킬 레벨 배율 (0.5x = 2배 빠름). 호스트와 동기화됨.") },

                { "name_upg_lvl_mult", L(
                    "Upgrade Level Multiplier", "Множитель уровней прокачки", "Upgrade-Stufen-Multiplikator", "Multiplicateur des paliers", "Multiplicador de mejoras",
                    "Multiplicador de evolução", "Mnożnik poziomów ulepszeń", "升级等级倍率", "強化レベル倍率", "강화 레벨 배율") },
                { "desc_upg_lvl_mult", L(
                    "Scales skill level thresholds for this spell's upgrades (0.5x = twice as fast, 1.0x = default). Synced with host.",
                    "Масштабирует требуемые уровни для улучшений этого заклинания (0.5x = вдвое быстрее, 1.0x = стандарт). Синхронизируется с хостом.",
                    "Skaliert die Fertigkeitsstufen für die Verbesserungen dieses Zaubers. Mit Host synchronisiert.",
                    "Ajuste les niveaux requis pour les améliorations de ce sort. Synchronisé avec l'hôte.",
                    "Escala los niveles requeridos para las mejoras de este hechizo. Sincronizado con el host.",
                    "Ajusta os níveis para as melhorias deste feitiço. Sincronizado com o host.",
                    "Skaluje poziomy wymagane do ulepszeń tego zaklęcia. Synchronizowane z hostem.",
                    "缩放此法术升级所需的技能等级（0.5x = 快一倍，1.0x = 默认）。与主机同步。",
                    "この呪文の強化に必要なスキルレベル倍率（0.5x = 2倍速い）。ホストと同期。",
                    "이 주문 강화에 필요한 스킬 레벨 배율 (0.5x = 2배 빠름). 호스트와 동기화됨.") },

                { "name_disable_hp", L(
                    "Disable Health Cost", "Отключить расход здоровья", "Lebenskosten deaktivieren", "Désactiver le coût en PV", "Desactivar coste de salud",
                    "Desativar custo de vida", "Wyłącz koszt zdrowia", "禁用生命消耗", "HP消費を無効化", "체력 소모 비활성화") },
                { "desc_disable_hp", L(
                    "If enabled, no spell consumes health (HP). Synced with host.",
                    "Если включено, ни одно заклинание не расходует здоровье (ОЗ). Синхронизируется с хостом.",
                    "Wenn aktiviert, verbraucht kein Zauber HP. Wird mit Host synchronisiert.",
                    "Si activé, aucun sort ne consomme de PV. Synchronisé avec l'hôte.",
                    "Si está activado, ningún hechizo consume salud (HP). Sincronizado con el host.",
                    "Se ativado, nenhum feitiço consome vida (HP). Sincronizado com o host.",
                    "Po włączeniu żadne zaklęcie nie zużywa zdrowia (HP). Synchronizowane z hostem.",
                    "启用后，所有法术均不消耗生命值（HP）。与主机同步。",
                    "有効にすると、すべての呪文でHPを消費しません。ホストと同期。",
                    "활성화 시 모든 주문이 체력(HP)을 소모하지 않습니다. 호스트와 동기화됨.") },

                // Per-spell settings
                { "name_req_lvl", L(
                    "Required Skill Level", "Требуемый уровень навыка", "Erforderliche Fertigkeitsstufe", "Niveau de compétence requis", "Nivel de habilidad requerido",
                    "Nível de habilidade necessário", "Wymagany poziom umiejętności", "所需技能等级", "必要スキルレベル", "필요 스킬 레벨") },
                { "desc_req_lvl", L(
                    "Skill level required to unlock this spell (0–100). Synced with host.",
                    "Уровень навыка для открытия этого заклинания (0–100). Синхронизируется с хостом.",
                    "Erforderliche Stufe zum Freischalten dieses Zaubers (0–100). Wird mit Host synchronisiert.",
                    "Niveau requis pour débloquer ce sort (0–100). Synchronisé avec l'hôte.",
                    "Nivel requerido para desbloquear este hechizo (0–100). Sincronizado con el host.",
                    "Nível necessário para desbloquear este feitiço (0–100). Sincronizado com o host.",
                    "Poziom wymagany do odblokowania tego zaklęcia (0–100). Synchronizowane z hostem.",
                    "解锁此法术所需的技能等级（0–100）。与主机同步。",
                    "この呪文を解放するのに必要なスキルレベル（0–100）。ホストと同期。",
                    "이 주문을 해금하는 데 필요한 스킬 레벨 (0–100). 호스트와 동기화됨.") },

                { "name_stam_mult", L(
                    "Stamina Cost Multiplier", "Множитель выносливости", "Ausdauer-Multiplikator", "Multiplicateur d'endurance", "Multiplicador de aguante",
                    "Multiplicador de vigor", "Mnożnik wytrzymałości", "耐力消耗倍率", "スタミナ消費倍率", "스태미나 소모 배율") },
                { "desc_stam_mult", L(
                    "Stamina cost multiplier for this spell (1.0 = default). Synced with host.",
                    "Множитель расхода выносливости для этого заклинания (1.0 = стандарт). Синхронизируется с хостом.",
                    "Ausdauer-Multiplikator für diesen Zauber (1.0 = Standard). Wird mit Host synchronisiert.",
                    "Multiplicateur d'endurance pour ce sort (1.0 = défaut). Synchronisé avec l'hôte.",
                    "Multiplicador de aguante para este hechizo (1.0 = defecto). Sincronizado con el host.",
                    "Multiplicador de vigor para este feitiço (1.0 = padrão). Sincronizado com o host.",
                    "Mnożnik kosztu wytrzymałości dla tego zaklęcia (1.0 = domyślnie). Synchronizowane z hostem.",
                    "此法术的耐力消耗倍率（1.0 = 默认）。与主机同步。",
                    "この呪文のスタミナ消費倍率（1.0 = 標準）。ホストと同期。",
                    "이 주문의 스태미나 소모 배율 (1.0 = 기본). 호스트와 동기화됨.") },

                { "name_hp_mult", L(
                    "Health Cost Multiplier", "Множитель здоровья", "Lebens-Multiplikator", "Multiplicateur de santé", "Multiplicador de salud",
                    "Multiplicador de vida", "Mnożnik zdrowia", "生命消耗倍率", "HP消費倍率", "체력 소모 배율") },
                { "desc_hp_mult", L(
                    "Health (HP) cost multiplier for this spell (1.0 = default). Synced with host.",
                    "Множитель расхода здоровья (ОЗ) для этого заклинания (1.0 = стандарт). Синхронизируется с хостом.",
                    "HP-Multiplikator für diesen Zauber (1.0 = Standard). Wird mit Host synchronisiert.",
                    "Multiplicateur de PV pour ce sort (1.0 = défaut). Synchronisé avec l'hôte.",
                    "Multiplicador de salud (HP) para este hechizo (1.0 = defecto). Sincronizado con el host.",
                    "Multiplicador de vida (HP) para este feitiço (1.0 = padrão). Sincronizado com o host.",
                    "Mnożnik kosztu zdrowia (HP) dla tego zaklęcia (1.0 = domyślnie). Synchronizowane z hostem.",
                    "此法术的生命值消耗倍率（1.0 = 默认）。与主机同步。",
                    "この呪文のHP消費倍率（1.0 = 標準）。ホストと同期。",
                    "이 주문의 HP 소모 배율 (1.0 = 기본). 호스트와 동기화됨.") },

                { "name_rad_mult", L(
                    "Radius Multiplier (Max 2.0x)", "Множитель радиуса (макс. 2.0x)", "Radius-Multiplikator (Max. 2.0x)", "Multiplicateur de rayon (Max 2.0x)", "Multiplicador de radio (Máx. 2.0x)",
                    "Multiplicador de raio (Máx. 2.0x)", "Mnożnik zasięgu (Maks. 2.0x)", "半径倍率（上限2.0x）", "範囲倍率（最大2.0x）", "범위 배율 (최대 2.0x)") },
                { "desc_rad_mult", L(
                    "Radius multiplier for this spell. Combined global × spell multiplier cannot exceed 2.0x.",
                    "Множитель радиуса для этого заклинания. Итоговый множитель (общий × заклинание) не превысит 2.0x.",
                    "Radius-Multiplikator für diesen Zauber. Gesamt-Multiplikator darf 2.0x nicht überschreiten.",
                    "Multiplicateur de rayon pour ce sort. Le facteur combiné ne peut dépasser 2.0x.",
                    "Multiplicador de radio para este hechizo. El total combinado no puede superar 2.0x.",
                    "Multiplicador de raio para este feitiço. O total combinado não pode exceder 2.0x.",
                    "Mnożnik zasięgu dla tego zaklęcia. Łączny mnożnik nie może przekroczyć 2.0x.",
                    "此法术的影响半径倍率。全局与单个倍率相乘后不得超过2.0x。",
                    "この呪文の範囲倍率。合計倍率は2.0xを超えられません。",
                    "이 주문의 범위 배율. 합산 배율은 2.0x를 초과할 수 없습니다.") },

                // Mode unlock levels
                { "name_pickup_lvl", L(
                    "Ground Pickup Mode Level", "Уровень режима подбора", "Stufe für Aufsammel-Modus", "Niveau mode ramassage", "Nivel modo recogida",
                    "Nível modo coleta", "Poziom trybu podnoszenia", "地面拾取模式等级", "地面回収モード解放レベル", "바닥 줍기 모드 레벨") },
                { "desc_pickup_lvl", L(
                    "Farming skill level required to unlock Mode 1 (Ground Pickup). Default: 50.",
                    "Уровень Земледелия для открытия Режима 1 (Режим подбора). По умолчанию: 50.",
                    "Erforderliche Landwirtschaftsstufe für Modus 1 (Aufsammeln). Standard: 50.",
                    "Niveau d'Agriculture requis pour le Mode 1 (Ramassage). Défaut : 50.",
                    "Nivel de Agricultura requerido para el Modo 1 (Recogida). Defecto: 50.",
                    "Nível de Agricultura necessário para o Modo 1 (Coleta). Padrão: 50.",
                    "Poziom Rolnictwa wymagany do Trybu 1 (Podnoszenie). Domyślnie: 50.",
                    "解锁模式1（地面拾取）所需的耕种等级。默认：50。",
                    "モード1（地面回収）解放に必要な農業レベル。標準：50。",
                    "모드 1 (바닥 줍기) 해금에 필요한 농사 레벨. 기본값: 50.") },

                { "name_fortify_lvl", L(
                    "Fortification Mode Level", "Уровень режима укрепления", "Stufe für Verstärkungs-Modus", "Niveau mode fortification", "Nivel modo fortificación",
                    "Nível modo fortificação", "Poziom trybu wzmocnienia", "加固模式等级", "強化モード解放レベル", "강화 모드 레벨") },
                { "desc_fortify_lvl", L(
                    "Crafting skill level required to unlock Mode 1 (Fortification +50%). Default: 50.",
                    "Уровень Ремесла для открытия Режима 1 (Укрепление +50%). По умолчанию: 50.",
                    "Erforderliche Handwerksstufe für Modus 1 (Verstärkung +50%). Standard: 50.",
                    "Niveau d'Artisanat requis pour le Mode 1 (Fortification +50%). Défaut : 50.",
                    "Nivel de Artesanía requerido para el Modo 1 (Fortificación +50%). Defecto: 50.",
                    "Nível de Artesanato necessário para o Modo 1 (Fortificação +50%). Padrão: 50.",
                    "Poziom Rzemiosła wymagany do Trybu 1 (Wzmocnienie +50%). Domyślnie: 50.",
                    "解锁模式1（建筑加固+50%）所需的制作等级。默认：50。",
                    "モード1（強化+50%）解放に必要な工芸レベル。標準：50。",
                    "모드 1 (강화 +50%) 해금에 필요한 제작 레벨. 기본값: 50.") }
            };
    }
}
