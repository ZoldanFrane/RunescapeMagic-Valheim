using System;
using System.Collections.Generic;

namespace RunescapeMagicValheim
{
    public struct SpellModeInfo
    {
        public int ModeIndex;
        private readonly string _nameKey;
        private readonly string _descKey;
        public string Name => ModLocalization.T(_nameKey);
        public string Description => ModLocalization.T(_descKey);
        public float ReqLevel;
        public Skills.SkillType Skill;

        public SpellModeInfo(int modeIndex, string nameKey, string descKey, float reqLevel = 0f, Skills.SkillType skill = Skills.SkillType.None)
        {
            ModeIndex = modeIndex;
            _nameKey = nameKey;
            _descKey = descKey;
            ReqLevel = reqLevel;
            Skill = skill;
        }

        public float GetEffectiveReqLevel()
        {
            if (Skill == Skills.SkillType.Farming && ModeIndex == 1 && ReqLevel > 0f)
                return ModConfig.GetAreaHarvestPickupModeLevel();
            if (Skill == Skills.SkillType.Crafting && ModeIndex == 1 && ReqLevel > 0f)
                return ModConfig.GetPieceRepairFortifyModeLevel();
            return ReqLevel;
        }

        public bool IsUnlocked(Player player)
        {
            float req = GetEffectiveReqLevel();
            if (req <= 0f || Skill == Skills.SkillType.None) return true;
            return RunescapeMagicPlugin.GetEffectiveSkillLevel(player, Skill) >= req;
        }
    }

    public static class SpellModeManager
    {
        private static readonly Dictionary<SpellType, int> _activeModes = new Dictionary<SpellType, int>();

        public static readonly Dictionary<SpellType, SpellModeInfo[]> Modes = new Dictionary<SpellType, SpellModeInfo[]>
        {
            {
                SpellType.SpectralAxe, new[]
                {
                    new SpellModeInfo(0, "mode_axe_0_n", "mode_axe_0_d"),
                    new SpellModeInfo(1, "mode_axe_1_n", "mode_axe_1_d")
                }
            },
            {
                SpellType.Splinter, new[]
                {
                    new SpellModeInfo(0, "mode_spl_0_n", "mode_spl_0_d"),
                    new SpellModeInfo(1, "mode_spl_1_n", "mode_spl_1_d")
                }
            },
            {
                SpellType.OreBlast, new[]
                {
                    new SpellModeInfo(0, "mode_ore_0_n", "mode_ore_0_d"),
                    new SpellModeInfo(1, "mode_ore_1_n", "mode_ore_1_d"),
                    new SpellModeInfo(2, "mode_ore_2_n", "mode_ore_2_d")
                }
            },
            {
                SpellType.AreaHarvest, new[]
                {
                    new SpellModeInfo(0, "mode_hrv_0_n", "mode_hrv_0_d"),
                    new SpellModeInfo(1, "mode_hrv_1_n", "mode_hrv_1_d", 50f, Skills.SkillType.Farming),
                    new SpellModeInfo(2, "mode_hrv_2_n", "mode_hrv_2_d")
                }
            },
            {
                SpellType.InstantGrow, new[]
                {
                    new SpellModeInfo(0, "mode_grw_0_n", "mode_grw_0_d"),
                    new SpellModeInfo(1, "mode_grw_1_n", "mode_grw_1_d"),
                    new SpellModeInfo(2, "mode_grw_2_n", "mode_grw_2_d")
                }
            },
            {
                SpellType.InventoryRepair, new[]
                {
                    new SpellModeInfo(0, "mode_inv_0_n", "mode_inv_0_d"),
                    new SpellModeInfo(1, "mode_inv_1_n", "mode_inv_1_d")
                }
            },
            {
                SpellType.PieceRepair, new[]
                {
                    new SpellModeInfo(0, "mode_prc_0_n", "mode_prc_0_d"),
                    new SpellModeInfo(1, "mode_prc_1_n", "mode_prc_1_d", 50f, Skills.SkillType.Crafting)
                }
            },
            {
                SpellType.Overdrive, new[]
                {
                    new SpellModeInfo(0, "mode_od_0_n", "mode_od_0_d"),
                    new SpellModeInfo(1, "mode_od_1_n", "mode_od_1_d")
                }
            }
        };

        public static int GetCurrentMode(SpellType spell)
        {
            if (_activeModes.TryGetValue(spell, out int mode))
                return mode;
            return 0;
        }

        public static SpellModeInfo GetCurrentModeInfo(Player player, SpellType spell)
        {
            if (!Modes.TryGetValue(spell, out SpellModeInfo[] list) || list.Length == 0)
                return new SpellModeInfo(0, "mode_spl_0_n", "");

            int cur = GetCurrentMode(spell);
            if (cur < 0 || cur >= list.Length) cur = 0;
            return list[cur];
        }

        public static void CycleMode(Player player, SpellType spell, int direction)
        {
            if (!Modes.TryGetValue(spell, out SpellModeInfo[] list) || list.Length <= 1)
                return;

            int cur = GetCurrentMode(spell);
            int next = cur;
            int count = list.Length;

            for (int i = 0; i < count; i++)
            {
                next = (next + direction + count) % count;
                if (list[next].IsUnlocked(player))
                {
                    _activeModes[spell] = next;
                    TopModePlateUI.Instance?.OnModeChanged();
                    return;
                }
            }

            // Если доступен только один режим, сообщим игроку о требуемом уровне для заблокированного
            for (int i = 0; i < count; i++)
            {
                int checkIdx = (cur + direction + count) % count;
                if (!list[checkIdx].IsUnlocked(player))
                {
                    player.Message(MessageHud.MessageType.Center, ModLocalization.F("msg_mode_locked", list[checkIdx].Name, list[checkIdx].GetEffectiveReqLevel()));
                    break;
                }
            }
        }
    }
}
