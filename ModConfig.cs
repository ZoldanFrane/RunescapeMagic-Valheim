using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace RunescapeMagicValheim
{
    /// <summary>
    /// Атрибуты для BepInEx ConfigurationManager (подхватываются по рефлексии без внешней зависимости).
    /// </summary>
    public sealed class ConfigurationManagerAttributes
    {
        public string DispName;
        public string Category;
        public int? Order;
        public bool? ReadOnly;
        public bool? Browsable;
        public bool? IsAdvanced;
        public string Description;
    }

    public sealed class SpellConfigEntries
    {
        public ConfigEntry<int> RequiredLevel;
        public ConfigEntry<float> UpgradeLevelMultiplier;
        public ConfigEntry<float> StaminaMultiplier;
        public ConfigEntry<float> HealthMultiplier;
        public ConfigEntry<float> RadiusMultiplier; // null для заклинаний без радиуса (InventoryRepair)
    }

    public static class ModConfig
    {
        public const float MaxRadiusMultiplier = 2.0f;
        public const float MinRadiusMultiplier = 0.25f;

        private const string RpcRequestConfig = "RPC_RunescapeRequestConfig";
        private const string RpcSyncConfig = "RPC_RunescapeSyncConfig";

        private static ConfigFile _config;
        private static bool _initialized = false;
        private static bool _rpcRegistered = false;
        private static bool _hasSyncedFromHost = false;
        private static float _pendingBroadcastTimer = -1f;

        // Локальные записи конфига
        public static ConfigEntry<float> GlobalStaminaMultiplier;
        public static ConfigEntry<float> GlobalHealthMultiplier;
        public static ConfigEntry<float> GlobalRadiusMultiplier;
        public static ConfigEntry<float> GlobalUpgradeLevelMultiplier;
        public static ConfigEntry<bool> DisableHealthCost;

        public static ConfigEntry<int> AreaHarvestPickupModeLevel;
        public static ConfigEntry<int> PieceRepairFortifyModeLevel;

        public static readonly Dictionary<SpellType, SpellConfigEntries> Spells =
            new Dictionary<SpellType, SpellConfigEntries>();

        // Хранилище синхронизированных значений с хоста (ключ: "section|key" -> строка)
        private static readonly Dictionary<string, string> _syncedOverrides =
            new Dictionary<string, string>(StringComparer.Ordinal);

        // Полный список синхронизируемых записей
        private static readonly List<ConfigEntryBase> _allEntries = new List<ConfigEntryBase>();

        public static void Init(ConfigFile config)
        {
            if (_initialized || config == null) return;
            _config = config;
            _initialized = true;

            ModLocalization.DetectLanguage();

            // 00. Общие настройки
            string catGen = ModLocalization.T("cat_general");
            GlobalStaminaMultiplier = BindFloat("00. General", "GlobalStaminaMultiplier", 1.0f, 0.0f, 3.0f,
                ModLocalization.T("name_global_stam"), ModLocalization.T("desc_global_stam"), catGen, 40);
            GlobalHealthMultiplier = BindFloat("00. General", "GlobalHealthMultiplier", 1.0f, 0.0f, 3.0f,
                ModLocalization.T("name_global_hp"), ModLocalization.T("desc_global_hp"), catGen, 30);
            GlobalRadiusMultiplier = BindFloat("00. General", "GlobalRadiusMultiplier", 1.0f, MinRadiusMultiplier, MaxRadiusMultiplier,
                ModLocalization.T("name_global_rad"), ModLocalization.T("desc_global_rad"), catGen, 20);
            GlobalUpgradeLevelMultiplier = BindFloat("00. General", "GlobalUpgradeLevelMultiplier", 1.0f, 0.1f, 2.0f,
                ModLocalization.T("name_global_upg_lvl"), ModLocalization.T("desc_global_upg_lvl"), catGen, 15);
            DisableHealthCost = BindBool("00. General", "DisableHealthCost", false,
                ModLocalization.T("name_disable_hp"), ModLocalization.T("desc_disable_hp"), catGen, 10);

            // 01. Призрачный топор
            Spells[SpellType.SpectralAxe] = BindSpell("01. Spectral Axe", ModLocalization.T("cat_axe"), 10, hasHealth: false, hasRadius: true);

            // 02. Расщепление
            Spells[SpellType.Splinter] = BindSpell("02. Splinter", ModLocalization.T("cat_splinter"), 25, hasHealth: true, hasRadius: true);

            // 03. Рудный взрыв
            Spells[SpellType.OreBlast] = BindSpell("03. Ore Blast", ModLocalization.T("cat_ore"), 0, hasHealth: false, hasRadius: true);

            // 04. Сбор в радиусе
            string catHarvest = ModLocalization.T("cat_harvest");
            Spells[SpellType.AreaHarvest] = BindSpell("04. Area Harvest", catHarvest, 0, hasHealth: false, hasRadius: true);
            AreaHarvestPickupModeLevel = BindInt("04. Area Harvest", "PickupModeRequiredLevel", 50, 0, 100,
                ModLocalization.T("name_pickup_lvl"), ModLocalization.T("desc_pickup_lvl"), catHarvest, 5);

            // 05. Мгновенный рост
            Spells[SpellType.InstantGrow] = BindSpell("05. Instant Grow", ModLocalization.T("cat_grow"), 25, hasHealth: true, hasRadius: true);

            // 06. Ремонт снаряжения
            Spells[SpellType.InventoryRepair] = BindSpell("06. Inventory Repair", ModLocalization.T("cat_inv_repair"), 10, hasHealth: true, hasRadius: false);

            // 07. Ремонт построек
            string catPiece = ModLocalization.T("cat_piece_repair");
            Spells[SpellType.PieceRepair] = BindSpell("07. Building Repair", catPiece, 0, hasHealth: true, hasRadius: true);
            PieceRepairFortifyModeLevel = BindInt("07. Building Repair", "FortifyModeRequiredLevel", 50, 0, 100,
                ModLocalization.T("name_fortify_lvl"), ModLocalization.T("desc_fortify_lvl"), catPiece, 5);

            // 08. Овердрайв
            Spells[SpellType.Overdrive] = BindSpell("08. Overdrive", ModLocalization.T("cat_overdrive"), 30, hasHealth: true, hasRadius: true);

            // Подписка на изменения настроек (для мгновенной рассылки хостом)
            _config.SettingChanged += OnConfigSettingChanged;
        }

        private static SpellConfigEntries BindSpell(string section, string displayCategory, int defaultReqLevel, bool hasHealth, bool hasRadius)
        {
            var entry = new SpellConfigEntries
            {
                RequiredLevel = BindInt(section, "RequiredLevel", defaultReqLevel, 0, 100,
                    ModLocalization.T("name_req_lvl"), ModLocalization.T("desc_req_lvl"), displayCategory, 50),
                UpgradeLevelMultiplier = BindFloat(section, "UpgradeLevelMultiplier", 1.0f, 0.1f, 2.0f,
                    ModLocalization.T("name_upg_lvl_mult"), ModLocalization.T("desc_upg_lvl_mult"), displayCategory, 40),
                StaminaMultiplier = BindFloat(section, "StaminaMultiplier", 1.0f, 0.0f, 3.0f,
                    ModLocalization.T("name_stam_mult"), ModLocalization.T("desc_stam_mult"), displayCategory, 30),
                HealthMultiplier = hasHealth
                    ? BindFloat(section, "HealthMultiplier", 1.0f, 0.0f, 3.0f,
                        ModLocalization.T("name_hp_mult"), ModLocalization.T("desc_hp_mult"), displayCategory, 20)
                    : null,
                RadiusMultiplier = hasRadius
                    ? BindFloat(section, "RadiusMultiplier", 1.0f, MinRadiusMultiplier, MaxRadiusMultiplier,
                        ModLocalization.T("name_rad_mult"), ModLocalization.T("desc_rad_mult"), displayCategory, 10)
                    : null
            };
            return entry;
        }

        private static ConfigEntry<float> BindFloat(string section, string key, float defaultVal, float min, float max,
            string dispName, string desc, string category, int order)
        {
            var entry = _config.Bind(section, key, defaultVal,
                new ConfigDescription(desc, new AcceptableValueRange<float>(min, max),
                    new ConfigurationManagerAttributes
                    {
                        DispName = dispName,
                        Category = category,
                        Order = order,
                        Description = desc
                    }));
            _allEntries.Add(entry);
            return entry;
        }

        private static ConfigEntry<int> BindInt(string section, string key, int defaultVal, int min, int max,
            string dispName, string desc, string category, int order)
        {
            var entry = _config.Bind(section, key, defaultVal,
                new ConfigDescription(desc, new AcceptableValueRange<int>(min, max),
                    new ConfigurationManagerAttributes
                    {
                        DispName = dispName,
                        Category = category,
                        Order = order,
                        Description = desc
                    }));
            _allEntries.Add(entry);
            return entry;
        }

        private static ConfigEntry<bool> BindBool(string section, string key, bool defaultVal,
            string dispName, string desc, string category, int order)
        {
            var entry = _config.Bind(section, key, defaultVal,
                new ConfigDescription(desc, null,
                    new ConfigurationManagerAttributes
                    {
                        DispName = dispName,
                        Category = category,
                        Order = order,
                        Description = desc
                    }));
            _allEntries.Add(entry);
            return entry;
        }

        private static void OnConfigSettingChanged(object sender, SettingChangedEventArgs e)
        {
            if (ZNet.instance != null && ZNet.instance.IsServer())
            {
                // Дебаунс: рассылаем через 0.35 сек после последнего движения ползунка
                _pendingBroadcastTimer = 0.35f;
            }
        }

        public static void Tick(float dt)
        {
            if (_pendingBroadcastTimer >= 0f)
            {
                _pendingBroadcastTimer -= dt;
                if (_pendingBroadcastTimer < 0f)
                {
                    BroadcastConfigToAllClients();
                }
            }
        }

        private static bool IsClientSynced()
        {
            return _hasSyncedFromHost && ZNet.instance != null && !ZNet.instance.IsServer();
        }

        private static float GetEffectiveFloat(ConfigEntry<float> entry, float min, float max)
        {
            if (entry == null) return 1.0f;
            float val = entry.Value;
            if (IsClientSynced())
            {
                string id = MakeKey(entry);
                if (_syncedOverrides.TryGetValue(id, out string raw) &&
                    float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                {
                    val = parsed;
                }
            }
            return Mathf.Clamp(val, min, max);
        }

        private static int GetEffectiveInt(ConfigEntry<int> entry, int min, int max)
        {
            if (entry == null) return 0;
            int val = entry.Value;
            if (IsClientSynced())
            {
                string id = MakeKey(entry);
                if (_syncedOverrides.TryGetValue(id, out string raw) &&
                    int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
                {
                    val = parsed;
                }
            }
            return Mathf.Clamp(val, min, max);
        }

        private static bool GetEffectiveBool(ConfigEntry<bool> entry)
        {
            if (entry == null) return false;
            bool val = entry.Value;
            if (IsClientSynced())
            {
                string id = MakeKey(entry);
                if (_syncedOverrides.TryGetValue(id, out string raw) &&
                    bool.TryParse(raw, out bool parsed))
                {
                    val = parsed;
                }
            }
            return val;
        }

        private static string MakeKey(ConfigEntryBase entry)
        {
            return entry.Definition.Section + "|" + entry.Definition.Key;
        }

        // ============================================================
        // Публичные геттеры для заклинаний и UI
        // ============================================================

        public static float GetRequiredLevel(SpellType spell, float fallback = 0f)
        {
            if (!_initialized || !Spells.TryGetValue(spell, out var e) || e.RequiredLevel == null)
                return fallback;
            return GetEffectiveInt(e.RequiredLevel, 0, 100);
        }

        /// <summary>
        /// Масштабирует уровень навыка, необходимый для открытия улучшений (этапов прокачки) заклинания.
        /// </summary>
        public static float ScaleMilestone(SpellType spell, float baseLevel)
        {
            if (!_initialized || baseLevel <= 0f) return baseLevel;
            float gMult = GetEffectiveFloat(GlobalUpgradeLevelMultiplier, 0.1f, 2.0f);
            float sMult = 1f;
            if (Spells.TryGetValue(spell, out var e) && e.UpgradeLevelMultiplier != null)
                sMult = GetEffectiveFloat(e.UpgradeLevelMultiplier, 0.1f, 2.0f);
            return Mathf.Clamp(Mathf.Round(baseLevel * gMult * sMult), 0f, 100f);
        }

        public static float GetStaminaCost(SpellType spell, float baseCost)
        {
            if (!_initialized || baseCost <= 0f) return Mathf.Max(0f, baseCost);
            float gMult = GetEffectiveFloat(GlobalStaminaMultiplier, 0f, 3f);
            float sMult = 1f;
            if (Spells.TryGetValue(spell, out var e) && e.StaminaMultiplier != null)
                sMult = GetEffectiveFloat(e.StaminaMultiplier, 0f, 3f);
            return Mathf.Max(0f, Mathf.Round(baseCost * gMult * sMult * 10f) / 10f);
        }

        public static float GetHealthCost(SpellType spell, float baseCost)
        {
            if (!_initialized || baseCost <= 0f) return 0f;
            if (GetEffectiveBool(DisableHealthCost)) return 0f;
            float gMult = GetEffectiveFloat(GlobalHealthMultiplier, 0f, 3f);
            float sMult = 1f;
            if (Spells.TryGetValue(spell, out var e) && e.HealthMultiplier != null)
                sMult = GetEffectiveFloat(e.HealthMultiplier, 0f, 3f);
            return Mathf.Max(0f, Mathf.Round(baseCost * gMult * sMult * 10f) / 10f);
        }

        /// <summary>
        /// Возвращает итоговый радиус с жёстким ограничением не более 2.0x от базового значения.
        /// Общий множитель * множитель заклинания строго зажимается в [0.25, 2.0].
        /// </summary>
        public static float GetRadius(SpellType spell, float baseRadius)
        {
            if (!_initialized || baseRadius <= 0f) return baseRadius;
            float gMult = GetEffectiveFloat(GlobalRadiusMultiplier, MinRadiusMultiplier, MaxRadiusMultiplier);
            float sMult = 1f;
            if (Spells.TryGetValue(spell, out var e) && e.RadiusMultiplier != null)
                sMult = GetEffectiveFloat(e.RadiusMultiplier, MinRadiusMultiplier, MaxRadiusMultiplier);

            float combined = Mathf.Clamp(gMult * sMult, MinRadiusMultiplier, MaxRadiusMultiplier);
            return Mathf.Round(baseRadius * combined * 10f) / 10f;
        }

        public static float GetAreaHarvestPickupModeLevel()
        {
            if (!_initialized || AreaHarvestPickupModeLevel == null) return 50f;
            return GetEffectiveInt(AreaHarvestPickupModeLevel, 0, 100);
        }

        public static float GetPieceRepairFortifyModeLevel()
        {
            if (!_initialized || PieceRepairFortifyModeLevel == null) return 50f;
            return GetEffectiveInt(PieceRepairFortifyModeLevel, 0, 100);
        }

        // ============================================================
        // Сетевая синхронизация через ZRoutedRpc
        // ============================================================

        public static void RegisterRpcs()
        {
            if (ZRoutedRpc.instance == null || _rpcRegistered) return;
            try
            {
                int reqHash = RpcRequestConfig.GetStableHashCode();
                if (ZRoutedRpc.instance.m_functions == null || !ZRoutedRpc.instance.m_functions.ContainsKey(reqHash))
                {
                    ZRoutedRpc.instance.Register(RpcRequestConfig, OnRpcRequestConfig);
                }

                int syncHash = RpcSyncConfig.GetStableHashCode();
                if (ZRoutedRpc.instance.m_functions == null || !ZRoutedRpc.instance.m_functions.ContainsKey(syncHash))
                {
                    ZRoutedRpc.instance.Register<string>(RpcSyncConfig, OnRpcReceiveConfig);
                }

                _rpcRegistered = true;

                // Если мы клиент — сразу запрашиваем актуальные настройки у хоста
                if (ZNet.instance != null && !ZNet.instance.IsServer())
                {
                    RequestConfigFromServer();
                }
            }
            catch (Exception ex)
            {
                RunescapeMagicPlugin.Log?.LogWarning($"[RunescapeMagic] Failed to register config RPCs: {ex.Message}");
            }
        }

        public static void ResetSync()
        {
            _rpcRegistered = false;
            _hasSyncedFromHost = false;
            _pendingBroadcastTimer = -1f;
            _syncedOverrides.Clear();
        }

        public static void RequestConfigFromServer()
        {
            if (ZRoutedRpc.instance == null || ZNet.instance == null || ZNet.instance.IsServer()) return;
            try
            {
                long serverPeerId = ZRoutedRpc.instance.GetServerPeerID();
                ZRoutedRpc.instance.InvokeRoutedRPC(serverPeerId, RpcRequestConfig);
            }
            catch { }
        }

        private static void OnRpcRequestConfig(long sender)
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer() || ZRoutedRpc.instance == null) return;
            try
            {
                string payload = SerializeConfig();
                ZRoutedRpc.instance.InvokeRoutedRPC(sender, RpcSyncConfig, payload);
            }
            catch (Exception ex)
            {
                RunescapeMagicPlugin.Log?.LogWarning($"[RunescapeMagic] Failed to send config to peer {sender}: {ex.Message}");
            }
        }

        public static void BroadcastConfigToAllClients()
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer() || ZRoutedRpc.instance == null) return;
            try
            {
                string payload = SerializeConfig();
                ZRoutedRpc.instance.InvokeRoutedRPC(ZRoutedRpc.Everybody, RpcSyncConfig, payload);
            }
            catch (Exception ex)
            {
                RunescapeMagicPlugin.Log?.LogWarning($"[RunescapeMagic] Failed to broadcast config: {ex.Message}");
            }
        }

        private static void OnRpcReceiveConfig(long sender, string payload)
        {
            // Хост не перезаписывает свои настройки собственным бродкастом
            if (ZNet.instance != null && ZNet.instance.IsServer()) return;
            if (string.IsNullOrEmpty(payload)) return;

            try
            {
                _syncedOverrides.Clear();
                string[] pairs = payload.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string pair in pairs)
                {
                    int idx = pair.IndexOf('=');
                    if (idx <= 0) continue;
                    string k = pair.Substring(0, idx);
                    string v = pair.Substring(idx + 1);
                    _syncedOverrides[k] = v;
                }
                _hasSyncedFromHost = true;
                RunescapeMagicPlugin.Log?.LogInfo($"[RunescapeMagic] Config synchronized from host ({_syncedOverrides.Count} entries).");
            }
            catch (Exception ex)
            {
                RunescapeMagicPlugin.Log?.LogWarning($"[RunescapeMagic] Failed to parse host config: {ex.Message}");
            }
        }

        private static string SerializeConfig()
        {
            var sb = new StringBuilder();
            foreach (var entry in _allEntries)
            {
                string key = MakeKey(entry);
                object val = entry.BoxedValue;
                string strVal;
                if (val is float f)
                    strVal = f.ToString(CultureInfo.InvariantCulture);
                else if (val is int i)
                    strVal = i.ToString(CultureInfo.InvariantCulture);
                else if (val is bool b)
                    strVal = b.ToString();
                else
                    strVal = Convert.ToString(val, CultureInfo.InvariantCulture);

                sb.Append(key).Append('=').Append(strVal).Append('\n');
            }
            return sb.ToString();
        }
    }
}
