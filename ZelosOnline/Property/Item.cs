/*********************************************************************************
 *
 * This file is part of ZelosOnline.
 *
 * ZelosOnline is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as
 * published by the Free Software Foundation, either version 3 of the
 * License, or (at your option) any later version.
 *
 * ZelosOnline is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 *
 * Copyright  2013  Rafael Dominguez (npcdoom)
 *
 *********************************************************************************/

using System;
using System.Collections.Generic;

namespace Khamaileon.Property
{
    /// <summary>
    /// Represents an item requirement (Mastery ID, Level)
    /// </summary>
    public struct ItemRequirement
    {
        public short MasteryId;
        public byte Level;

        public ItemRequirement(short masteryId, byte level)
        {
            MasteryId = masteryId;
            Level = level;
        }
    }

    /// <summary>
    /// Represents an item effect (Effect ID, Effect String)
    /// </summary>
    public struct ItemEffect
    {
        public int EffectId;
        public string EffectString;

        public ItemEffect(int effectId, string effectString)
        {
            EffectId = effectId;
            EffectString = effectString;
        }
    }

    /// <summary>
    /// Item property class containing all item attributes
    /// </summary>
    public class ItemProperty
    {
        private const int ItemTypeFlagSize = 6;
        private const int MaxItemRequirements = 4;
        private const int MaxItemEffects = 20;

        // Type flags array
        public sbyte[] Types { get; set; }

        // Basic properties
        public uint RefID { get; set; }
        public string RefName { get; set; }
        public string RefTransName { get; set; }      // Transgender refname
        public string RefResName { get; set; }
        public string RefDescName { get; set; }

        // Spawn and ownership
        public uint SpawnTimeout { get; set; }
        public byte Race { get; set; }
        public byte Sox { get; set; }
        public byte Authority { get; set; }
        public ushort StoreFeed { get; set; }
        public uint SellPrice { get; set; }

        // Requirements (Mastery ID, Level)
        public List<ItemRequirement> Requirements { get; set; }

        // Quality and appearance
        public short QSP { get; set; }
        public string Model { get; set; }
        public string DropModel { get; set; }
        public string Icon { get; set; }
        public string GP { get; set; }

        // Stack and gender
        public ushort MaxStack { get; set; }
        public byte Gender { get; set; }
        public byte Degree { get; set; }
        public byte SetID { get; set; }

        // Durability
        public Tuple<uint, uint> Durability { get; set; }  // Minimum and Maximum durability

        // Defense stats
        public Tuple<double, double> PD { get; set; }      // Minimum and Maximum Physical Defense
        public double PDLv { get; set; }                   // PD increase per enchanting level
        public Tuple<double, double> PA { get; set; }      // Minimum and Maximum Physical Absorb
        public double PALv { get; set; }                   // PA increase per enchanting level
        public Tuple<byte, byte> BR { get; set; }          // Minimum and Maximum Blocking ratio
        public Tuple<double, double> MD { get; set; }      // Minimum and Maximum Magical Defense
        public double MDLv { get; set; }                   // MD increase per level
        public Tuple<double, double> MA { get; set; }      // Minimum and Maximum Magical Absorb
        public double MALv { get; set; }                   // MA increase per enchanting level

        // Reinforce and attack stats
        public ushort PDR { get; set; }                    // Physical Defense reinforce
        public ushort PR { get; set; }                     // Parry ratio
        public ushort MDR { get; set; }                    // Magical Defense reinforce
        public ushort AttkDist { get; set; }               // Attack distance

        // Physical attack ranges
        public Tuple<ushort, ushort> MinPatk { get; set; }  // Minimum Physical Attack range
        public Tuple<ushort, ushort> MaxPatk { get; set; }  // Maximum Physical Attack range
        public double PatkLv { get; set; }                  // Physical Attack increase per level

        // Magical attack ranges
        public Tuple<ushort, ushort> MinMatk { get; set; }  // Minimum Magical Attack range
        public Tuple<ushort, ushort> MaxMatk { get; set; }  // Maximum Magical Attack range
        public double MatkLv { get; set; }                  // Magical Attack increase per level

        // Reinforce ranges
        public Tuple<ushort, ushort> MinPhyRef { get; set; } // Minimum Physical Reinforce Range
        public Tuple<ushort, ushort> MaxPhyRef { get; set; } // Maximum Physical Reinforce Range
        public Tuple<ushort, ushort> MinMagRef { get; set; } // Minimum Magical Reinforce Range
        public Tuple<ushort, ushort> MaxMagRef { get; set; } // Maximum Magical Reinforce Range

        // Attack rating and critical
        public Tuple<ushort, ushort> AR { get; set; }       // Maximum and Minimum Attack Rating
        public Tuple<byte, byte> Crit { get; set; }         // Maximum and Minimum Critical

        // Effects
        public List<ItemEffect> Effects { get; set; }
        public byte MaxOpts { get; set; }
        public bool AvatarFlag { get; set; }

        /// <summary>
        /// Constructor - initializes collections
        /// </summary>
        public ItemProperty()
        {
            Types = new sbyte[ItemTypeFlagSize];
            Requirements = new List<ItemRequirement>();
            Effects = new List<ItemEffect>();
        }

        /// <summary>
        /// Gets the item type based on type flags
        /// </summary>
        public ItemType GetType()
        {
            return ItemHelper.GetItemType(Types[3], Types[4], Types[5]);
        }

        /// <summary>
        /// Gets the type mask from type flags
        /// </summary>
        public ushort GetTypeMask()
        {
            ushort mask = (ushort)(Types[0] | (Types[1] << 1) | (Types[2] << 2) |
                                   (Types[3] << 5) | (Types[4] << 7) | (Types[5] << 11));
            return mask;
        }

        /// <summary>
        /// Gets the default equipment position for this item
        /// </summary>
        public ItemEquipPosition GetDefaultPosition()
        {
            return ItemHelper.GetDefaultPosition(this);
        }
    }

    /// <summary>
    /// Helper class for item type operations
    /// </summary>
    public static class ItemHelper
    {
        // Compile-time lookup tables for weapon types
        private static readonly HashSet<ItemType> WeaponTypes = new HashSet<ItemType>
        {
            ItemType.ChSword, ItemType.ChBlade, ItemType.ChSpear, ItemType.ChBow,
            ItemType.ChTBlade, ItemType.EuSword, ItemType.EuTSword, ItemType.EuAxe,
            ItemType.EuDagger, ItemType.EuCrossbow, ItemType.EuHarp, ItemType.EuTStaff,
            ItemType.EuStaff, ItemType.EuDarkStaff
        };

        // Compile-time lookup table for shield types
        private static readonly HashSet<ItemType> ShieldTypes = new HashSet<ItemType>
        {
            ItemType.ChShield, ItemType.EuShield, ItemType.Arrow, ItemType.Bolt
        };

        // Compile-time lookup table for job cape types
        private static readonly HashSet<ItemType> JobCapeTypes = new HashSet<ItemType>
        {
            ItemType.JobTrader, ItemType.JobThief, ItemType.JobHunter, ItemType.PVPCape
        };

        /// <summary>
        /// Determines item type from type codes (t4, t5, t6)
        /// t4: Main category (1=Equipment, 2=COS/Pet, 3=Consumable/Scroll)
        /// t5: Sub-category
        /// t6: Specific item type
        /// </summary>
        public static ItemType GetItemType(byte t4, byte t5, byte t6)
        {
            // Chinese Armor Sets (t4=1, t5=1..3)
            if (t4 == 1 && t5 >= 1 && t5 <= 3 && t6 >= 1 && t6 <= 6)
            {
                ItemType[,] chineseArmor = new ItemType[3, 6]
                {
                    { ItemType.ChClothesHA, ItemType.ChClothesSA, ItemType.ChClothesBA,
                      ItemType.ChClothesLA, ItemType.ChClothesAA, ItemType.ChClothesFA },
                    { ItemType.ChLightHA, ItemType.ChLightSA, ItemType.ChLightBA,
                      ItemType.ChLightLA, ItemType.ChLightAA, ItemType.ChLightFA },
                    { ItemType.ChHeavyHA, ItemType.ChHeavySA, ItemType.ChHeavyBA,
                      ItemType.ChHeavyLA, ItemType.ChHeavyAA, ItemType.ChHeavyFA }
                };
                return chineseArmor[t5 - 1, t6 - 1];
            }

            // Shields (t4=1, t5=4)
            if (t4 == 1 && t5 == 4)
            {
                if (t6 == 1) return ItemType.ChShield;
                if (t6 == 2) return ItemType.EuShield;
                return ItemType.NotRegistered;
            }

            // Chinese Accessories (t4=1, t5=5)
            if (t4 == 1 && t5 == 5 && t6 >= 1 && t6 <= 3)
            {
                ItemType[] chAccessories = new ItemType[3]
                {
                    ItemType.ChEarring, ItemType.ChNecklace, ItemType.ChRing
                };
                return chAccessories[t6 - 1];
            }

            // Weapons (t4=1, t5=6)
            if (t4 == 1 && t5 == 6 && t6 >= 2 && t6 <= 16)
            {
                ItemType[] weapons = new ItemType[16]
                {
                    ItemType.NotRegistered,  // index 0 unused (t6=1)
                    ItemType.ChSword, ItemType.ChBlade, ItemType.ChSpear,
                    ItemType.ChTBlade, ItemType.ChBow, ItemType.EuSword,
                    ItemType.EuTSword, ItemType.EuAxe, ItemType.EuDarkStaff,
                    ItemType.EuTStaff, ItemType.EuCrossbow, ItemType.EuDagger,
                    ItemType.EuHarp, ItemType.EuStaff, ItemType.FortressWeapon
                };
                return weapons[t6 - 1];
            }

            // Job Capes (t4=1, t5=7)
            if (t4 == 1 && t5 == 7)
            {
                switch (t6)
                {
                    case 1:
                    case 6: return ItemType.JobTrader;
                    case 2: return ItemType.JobThief;
                    case 3:
                    case 7: return ItemType.JobHunter;
                    case 5: return ItemType.PVPCape;
                    default: return ItemType.NotRegistered;
                }
            }

            // European Armor Sets (t4=1, t5=9..11)
            if (t4 == 1 && t5 >= 9 && t5 <= 11 && t6 >= 1 && t6 <= 6)
            {
                ItemType[,] euArmor = new ItemType[3, 6]
                {
                    { ItemType.EuClothesHA, ItemType.EuClothesSA, ItemType.EuClothesBA,
                      ItemType.EuClothesLA, ItemType.EuClothesAA, ItemType.EuClothesFA },
                    { ItemType.EuLightHA, ItemType.EuLightSA, ItemType.EuLightBA,
                      ItemType.EuLightLA, ItemType.EuLightAA, ItemType.EuLightFA },
                    { ItemType.EuHeavyHA, ItemType.EuHeavySA, ItemType.EuHeavyBA,
                      ItemType.EuHeavyLA, ItemType.EuHeavyAA, ItemType.EuHeavyFA }
                };
                return euArmor[t5 - 9, t6 - 1];
            }

            // European Accessories (t4=1, t5=12)
            if (t4 == 1 && t5 == 12 && t6 >= 1 && t6 <= 3)
            {
                ItemType[] euAccessories = new ItemType[3]
                {
                    ItemType.EuEarring, ItemType.EuNecklace, ItemType.EuRing
                };
                return euAccessories[t6 - 1];
            }

            // Avatar Items (t4=1, t5=13)
            if (t4 == 1 && t5 == 13 && t6 >= 1 && t6 <= 4)
            {
                ItemType[] avatars = new ItemType[4]
                {
                    ItemType.AvatarHat, ItemType.AvatarArmor,
                    ItemType.AvatarAttach, ItemType.AvatarFlag
                };
                return avatars[t6 - 1];
            }

            // Avatar Nasrun (t4=1, t5=14)
            if (t4 == 1 && t5 == 14 && t6 == 1)
            {
                return ItemType.AvatarNasrun;
            }

            // COS/Pet Items (t4=2)
            if (t4 == 2)
            {
                if (t5 == 1)
                {
                    if (t6 == 1) return ItemType.CosPet;
                    if (t6 == 2) return ItemType.CosGrabPet;
                    return ItemType.NotRegistered;
                }
                if (t5 == 2 && t6 == 0)
                {
                    return ItemType.MonsterMask;
                }
                if (t5 == 3 && t6 == 1)
                {
                    return ItemType.MagicCubeElixir;
                }
            }

            // Consumables and Scrolls (t4=3)
            if (t4 == 3)
            {
                // Potions and Recovery (t5=1)
                if (t5 == 1)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.HPPot;
                        case 2: return ItemType.MPPot;
                        case 3: return ItemType.AllPot;
                        case 4: return ItemType.CosHPPot;
                        case 6: return ItemType.CosRevival;
                        case 8: return ItemType.BersekScroll;
                        case 9: return ItemType.HGPPot;
                        case 10: return ItemType.FortressRepairKit;
                        default: break;
                    }
                }
                // Cure Items (t5=2)
                else if (t5 == 2)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.PurificationPill;
                        case 6: return ItemType.CureAll;
                        case 7: return ItemType.CosCureAll;
                        default: break;
                    }
                }
                // Scrolls (t5=3)
                else if (t5 == 3)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.ReturnScroll;
                        case 2: return ItemType.CosScroll;
                        case 3: return ItemType.ReverseReturnScroll;
                        case 4: return ItemType.StallAvatarScroll;
                        case 5: return ItemType.GlobalChat;
                        case 6: return ItemType.FortressMobScroll;
                        case 7: return ItemType.FortressGuardScroll;
                        case 8: return ItemType.FortressStructScroll;
                        case 9: return ItemType.FortressFlagScroll;
                        case 10: return ItemType.SPExpScroll;
                        case 11: return ItemType.FortressScroll;
                        default: break;
                    }
                }
                // Ammunition (t5=4)
                else if (t5 == 4)
                {
                    if (t6 == 1) return ItemType.Arrow;
                    if (t6 == 2) return ItemType.Bolt;
                    return ItemType.NotRegistered;
                }
                // Currency (t5=5)
                else if (t5 == 5)
                {
                    if (t6 == 0) return ItemType.Gold;
                    if (t6 == 1) return ItemType.SDToken;
                    return ItemType.NotRegistered;
                }
                // Event Items (t5=6)
                else if (t5 == 6)
                {
                    if (t6 == 1) return ItemType.Fireworks;
                    if (t6 == 2) return ItemType.FortressShockBomb;
                    return ItemType.NotRegistered;
                }
                // Camp Fire (t5=7)
                else if (t5 == 7 && t6 == 1)
                {
                    return ItemType.CampFire;
                }
                // Trade Items (t5=8)
                else if (t5 == 8)
                {
                    if (t6 == 0) return ItemType.EtcScroll;
                    if (t6 == 1) return ItemType.TradeItem;
                    if (t6 == 2) return ItemType.TradeSpecial;
                    return ItemType.NotRegistered;
                }
                // Quest Items (t5=9)
                else if (t5 == 9 && t6 == 0)
                {
                    return ItemType.Quest;
                }
                // Alchemy Elixirs (t5=10)
                else if (t5 == 10)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.AlchemyElixir;
                        case 2: return ItemType.AlchemyLuckyPowder;
                        case 4: return ItemType.AlchemyAdvancedElixir;
                        default: break;
                    }
                }
                // Alchemy Stones/Materials (t5=11)
                else if (t5 == 11)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.AlchemyMagicStone;
                        case 2: return ItemType.AlchemyAttrStone;
                        case 3: return ItemType.AlchemyTablet;
                        case 4: return ItemType.AlchemyMaterial;
                        case 5: return ItemType.AlchemyElement;
                        case 6: return ItemType.AlchemyRondo;
                        case 7: return ItemType.AlchemyStatusStone;
                        default: break;
                    }
                }
                // Guild Items (t5=12)
                else if (t5 == 12)
                {
                    switch (t6)
                    {
                        case 1: return ItemType.GuildSoldierScroll;
                        case 2: return ItemType.GuildEmblemScroll;
                        case 3: return ItemType.GuildRecallScroll;
                        default: break;
                    }
                }
                // Special Scrolls (t5=13)
                else if (t5 == 13)
                {
                    switch (t6)
                    {
                        case 0: return ItemType.SkillRestorePot;
                        case 1: return ItemType.Buff;
                        case 4: return ItemType.XPSPTicket;
                        case 5: return ItemType.SPTicket;
                        case 6: return ItemType.ResurrectScroll;
                        case 7: return ItemType.RepairScroll;
                        case 8: return ItemType.TransgenderScroll;
                        case 9: return ItemType.SkinScroll;
                        case 10: return ItemType.WarehouseScroll;
                        case 11: return ItemType.EnchantScroll;
                        case 12: return ItemType.CosExtScroll;
                        case 13: return ItemType.StatScroll;
                        case 14: return ItemType.XPScroll;
                        case 15: return ItemType.PetScroll;
                        case 16: return ItemType.DevilExtScroll;
                        case 17: return ItemType.StorageSpaceExpansion;
                        default: break;
                    }
                }
                // Lottery Cards (t5=14)
                else if (t5 == 14)
                {
                    if (t6 == 1) return ItemType.LotteryCard;
                    if (t6 == 2) return ItemType.LotteryCardResult;
                    return ItemType.NotRegistered;
                }
                // Pandora Boxes (t5=15)
                else if (t5 == 15)
                {
                    if (t6 == 1) return ItemType.PandoraBox;
                    if (t6 == 2) return ItemType.PandoraPartyBox;
                    return ItemType.NotRegistered;
                }
            }

            return ItemType.NotRegistered;
        }

        /// <summary>
        /// Gets the default equipment position for an item
        /// </summary>
        public static ItemEquipPosition GetDefaultPosition(ItemProperty item)
        {
            ItemType itemType = item.GetType();

            // Check weapons
            if (WeaponTypes.Contains(itemType))
            {
                return ItemEquipPosition.WeaponSlot;
            }

            // Check accessories
            if (itemType == ItemType.ChRing || itemType == ItemType.EuRing)
            {
                return ItemEquipPosition.LeftRingSlot;
            }

            if (itemType == ItemType.ChEarring || itemType == ItemType.EuEarring)
            {
                return ItemEquipPosition.EarringSlot;
            }

            if (itemType == ItemType.ChNecklace || itemType == ItemType.EuNecklace)
            {
                return ItemEquipPosition.NecklaceSlot;
            }

            // Check shields
            if (ShieldTypes.Contains(itemType))
            {
                return ItemEquipPosition.ShieldSlot;
            }

            // Armor type determination based on type codes
            byte t4 = item.Types[3];
            byte t5 = item.Types[4];
            byte t6 = item.Types[5];

            // Chinese armor: t5=1..3 (1=Cloth, 2=Light, 3=Heavy)
            if (t4 == 1 && t5 >= 1 && t5 <= 3)
            {
                switch (t6)
                {
                    case 1: return ItemEquipPosition.HeadSlot;
                    case 2: return ItemEquipPosition.ShoulderSlot;
                    case 3: return ItemEquipPosition.ChestSlot;
                    case 4: return ItemEquipPosition.LegSlot;
                    case 5: return ItemEquipPosition.HandSlot;
                    case 6: return ItemEquipPosition.FootSlot;
                    default: break;
                }
            }
            // European armor: t5=9..11 (9=Cloth, 10=Light, 11=Heavy)
            else if (t4 == 1 && t5 >= 9 && t5 <= 11)
            {
                switch (t6)
                {
                    case 1: return ItemEquipPosition.HeadSlot;
                    case 2: return ItemEquipPosition.ShoulderSlot;
                    case 3: return ItemEquipPosition.ChestSlot;
                    case 4: return ItemEquipPosition.LegSlot;
                    case 5: return ItemEquipPosition.HandSlot;
                    case 6: return ItemEquipPosition.FootSlot;
                    default: break;
                }
            }

            // Check job capes
            if (JobCapeTypes.Contains(itemType))
            {
                return ItemEquipPosition.JobCapeSlot;
            }

            return ItemEquipPosition.InvalidSlot;
        }
    }
}
