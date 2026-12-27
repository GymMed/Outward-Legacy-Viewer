using System;
using System.Collections.Generic;
using UnityEngine;

namespace OutwardLegacyViewer.UI.Stats
{
    /// <summary>
    /// Extracts displayable stat entries from an item using the same data/labels the game uses.
    /// Kept separate from UI row rendering for reuse.
    /// </summary>
    public static class ItemStatExtractor
    {
        public static List<StatEntry> GetStatEntries(Item item)
        {
            List<StatEntry> entries = new List<StatEntry>();
            if (item == null)
            {
                return entries;
            }

            ItemDetailsDisplay.DisplayedInfos[] infos = item.DisplayedInfos;
            if (infos == null)
            {
                return entries;
            }

            Weapon weapon = item as Weapon;
            Equipment equipment = item as Equipment;
            Skill skill = item as Skill;

            for (int i = 0; i < infos.Length; i++)
            {
                try
                {
                    StatEntry entry = CreateEntry(item, weapon, equipment, skill, infos[i]);
                    if (entry != null)
                    {
                        entries.Add(entry);
                    }
                }
                catch (Exception ex)
                {
                    OutwardLegacyViewer.Log?.LogWarning($"[ItemStatExtractor] Failed to build stat '{infos[i]}' for item {item.ItemID}: {ex.Message}");
                }
            }

            return entries;
        }

        private static StatEntry CreateEntry(Item item, Weapon weapon, Equipment equipment, Skill skill, ItemDetailsDisplay.DisplayedInfos infoType)
        {
            switch (infoType)
            {
                case ItemDetailsDisplay.DisplayedInfos.Type:
                    return StatEntry.Text(Loc("ItemStat_Type"), item.TypeDisplay);

                case ItemDetailsDisplay.DisplayedInfos.Weight:
                    return StatEntry.Text(Loc("ItemStat_Weight"), item.RawWeight.ToString("0.0"));

                case ItemDetailsDisplay.DisplayedInfos.Durability:
                    if (item.IsIndestructible)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_Durability"), item.MaxDurability.ToString());

                case ItemDetailsDisplay.DisplayedInfos.Damage:
                    if (weapon == null)
                    {
                        return null;
                    }
                    DamageList damageList = weapon.Damage.Clone();
                    if (damageList.TotalDamage == 0f)
                    {
                        return null;
                    }
                    if (weapon.Stats != null)
                    {
                        damageList *= weapon.Stats.Effectiveness;
                    }
                    return StatEntry.Damages(Loc("ItemStat_Damage"), damageList, false, false);

                case ItemDetailsDisplay.DisplayedInfos.Impact:
                    if (weapon == null || weapon.Impact == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_Impact"), weapon.Impact.ToString());

                case ItemDetailsDisplay.DisplayedInfos.AttackSpeed:
                    if (weapon == null || weapon.Type == Weapon.WeaponType.Shield || weapon.Type == Weapon.WeaponType.Bow)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_AttackSpeed"), weapon.BaseAttackSpeed.ToString());

                case ItemDetailsDisplay.DisplayedInfos.DamageModifier:
                    return BuildDamageModifier(equipment);

                case ItemDetailsDisplay.DisplayedInfos.ImpactModifier:
                    if (equipment == null || equipment.ImpactModifier == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_Impact"), string.Format("{0}{1}%", equipment.ImpactModifier > 0f ? "+" : "", equipment.ImpactModifier));

                case ItemDetailsDisplay.DisplayedInfos.DamageProtection:
                    return BuildProtection(equipment);

                case ItemDetailsDisplay.DisplayedInfos.DamageResistance:
                    return BuildResistance(equipment);

                case ItemDetailsDisplay.DisplayedInfos.BarrierProtection:
                    if (equipment == null || equipment.BarrierProt == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_Barrier"), Mathf.Round(equipment.BarrierProt).ToString(), UIUtilities.BarrierProtIcon);

                case ItemDetailsDisplay.DisplayedInfos.ImpactResistance:
                    if (equipment == null || equipment.ImpactResistance == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_ImpactRes"), Mathf.Round(equipment.ImpactResistance).ToString());

                case ItemDetailsDisplay.DisplayedInfos.StabilityRecovery:
                    if (equipment == null || equipment.StabilityRegenModifier == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("CharacterStat_StabilityRegen"), equipment.StabilityRegenModifier.ToString());

                case ItemDetailsDisplay.DisplayedInfos.ColdProtection:
                    if (equipment == null || equipment.ColdProtection == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_ColdProtection"), equipment.ColdProtection.ToString());

                case ItemDetailsDisplay.DisplayedInfos.HeatProtection:
                    if (equipment == null || equipment.HeatProtection == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_HeatProtection"), equipment.HeatProtection.ToString());

                case ItemDetailsDisplay.DisplayedInfos.StamUsePenalty:
                    if (equipment == null)
                    {
                        return null;
                    }
                    float staminaUsePenalty = equipment.StaminaUsePenalty + -equipment.StaminaCostReduction;
                    if (staminaUsePenalty == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_StaminaUsePenalty"), GetPenaltyDisplay(staminaUsePenalty, true, true));

                case ItemDetailsDisplay.DisplayedInfos.MovementPenalty:
                    if (equipment == null || equipment.MovementPenalty == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_MovementPenalty"), GetPenaltyDisplay(-equipment.MovementPenalty, false, true));

                case ItemDetailsDisplay.DisplayedInfos.ManaCost:
                    if (skill != null && skill.ManaCost > 0f)
                    {
                        return StatEntry.Text(Loc("ItemStat_ManaCost"), skill.ManaCost.ToString());
                    }
                    if (equipment != null && equipment.ManaUseModifier != 0f)
                    {
                        return StatEntry.Text(Loc("ItemStat_ManaCost"), GetPenaltyDisplay(equipment.ManaUseModifier, true, true));
                    }
                    return null;

                case ItemDetailsDisplay.DisplayedInfos.StaminaCost:
                    if (skill != null && skill.StaminaCost > 0f)
                    {
                        return StatEntry.Text(Loc("ItemStat_StaminaCost"), skill.StaminaCost.ToString());
                    }
                    return null;

                case ItemDetailsDisplay.DisplayedInfos.HealthCost:
                    if (skill != null && skill.HealthCost > 0f)
                    {
                        return StatEntry.Text(Loc("ItemStat_HealthCost"), skill.HealthCost.ToString());
                    }
                    return null;

                case ItemDetailsDisplay.DisplayedInfos.CooldownReduction:
                    if (equipment == null || equipment.CooldownReductionModifier == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_CooldownReduction"), GetPenaltyDisplay(equipment.CooldownReductionModifier, true, true));

                case ItemDetailsDisplay.DisplayedInfos.HealthRegen:
                    if (equipment == null || equipment.HealthRegenBonus == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("CharacterStat_HealthRegen"), equipment.HealthRegenBonus.ToString());

                case ItemDetailsDisplay.DisplayedInfos.PouchCapacityBonus:
                    if (equipment == null || equipment.PouchCapacityBonus <= 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_PouchCapacity"), equipment.PouchCapacityBonus.ToString());

                case ItemDetailsDisplay.DisplayedInfos.GlobalStatusResistance:
                    if (equipment == null || equipment.GlobalStatusEffectResistance == 0f)
                    {
                        return null;
                    }
                    return StatEntry.Text(Loc("ItemStat_StatusResist"), GetPenaltyDisplay(equipment.GlobalStatusEffectResistance, false, true));

                default:
                    return null;
            }
        }

        private static StatEntry BuildDamageModifier(Equipment equipment)
        {
            if (equipment == null)
            {
                return null;
            }

            DamageList damageList = new DamageList();
            for (int i = 0; i < 9; i++)
            {
                float value = equipment.GetDamageAttack((DamageType.Types)i, false);
                if (value != 0f)
                {
                    damageList.Add(new DamageType((DamageType.Types)i, value));
                }
            }

            if (damageList.Count == 0)
            {
                return null;
            }

            return StatEntry.Damages(Loc("ItemStat_DamageModifier"), damageList, false, true);
        }

        private static StatEntry BuildProtection(Equipment equipment)
        {
            if (equipment == null)
            {
                return null;
            }

            DamageList damageList = new DamageList();
            for (int i = 0; i < 9; i++)
            {
                float value = equipment.GetDamageProtection((DamageType.Types)i);
                if (value != 0f)
                {
                    damageList.Add(new DamageType((DamageType.Types)i, value));
                }
            }

            if (damageList.Count == 0)
            {
                return null;
            }

            return StatEntry.Damages(Loc("ItemStat_DamageProtection"), damageList, true, false);
        }

        private static StatEntry BuildResistance(Equipment equipment)
        {
            if (equipment == null)
            {
                return null;
            }

            DamageList damageList = new DamageList();
            for (int i = 0; i < 9; i++)
            {
                float value = equipment.GetDamageResistance((DamageType.Types)i);
                if (value != 0f)
                {
                    damageList.Add(new DamageType((DamageType.Types)i, value));
                }
            }

            if (damageList.Count == 0)
            {
                return null;
            }

            return StatEntry.Damages(Loc("ItemStat_DamageResistance"), damageList, false, false);
        }

        private static string GetPenaltyDisplay(float value, bool negativeIsPositive, bool showPercent)
        {
            Color color = (value * (negativeIsPositive ? -1f : 1f) > 0f) ? Global.LIGHT_GREEN : Global.LIGHT_RED;
            string sign = value > 0f ? "+" : string.Empty;
            string suffix = showPercent ? "%" : string.Empty;
            return Global.SetTextColor(sign + value.ToString() + suffix, color);
        }

        private static string Loc(string key)
        {
            try
            {
                return LocalizationManager.Instance != null ? LocalizationManager.Instance.GetLoc(key) : key;
            }
            catch
            {
                return key;
            }
        }
    }
}
