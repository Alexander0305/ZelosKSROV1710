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
    /// Item authority flags defining item permissions.
    /// </summary>
    [Flags]
    public enum ItemAuthority
    {
        Storageable = 0x01,
        Tradeable = 0x02
    }

    /// <summary>
    /// Equipment slot positions for items.
    /// </summary>
    public enum ItemEquipPosition
    {
        HeadSlot,
        ChestSlot,
        ShoulderSlot,
        HandSlot,
        LegSlot,
        FootSlot,
        WeaponSlot,
        ShieldSlot,
        JobCapeSlot,
        EarringSlot,
        NecklaceSlot,
        LeftRingSlot,
        RightRingSlot,
        MaxEquipmentSlot,
        InvalidSlot = 255
    }

    /// <summary>
    /// Properties defining an item's characteristics and stats.
    /// </summary>
    public class ItemProperty
    {
        public uint RefID;
        public string RefName;
        public string RefTransName;          // Transgender refname
        public string RefResName;
        public string RefDescName;
        public sbyte[] Types;                // Size: ITEM_TYPE_FLAG_SIZE (6)
        public uint SpawnTimeout;
        public byte Race;
        public byte Sox;
        public byte Authority;
        public ushort StoreFeed;
        public uint SellPrice;
        public List<Tuple<short, byte>> Requirements;   // <Mastery ID, Level> - Max 4 items
        public short QSP;
        public string Model;
        public string DropModel;
        public string Icon;
        public string GP;
        public ushort MaxStack;
        public byte Gender;
        public byte Degree;
        public byte SetID;
        public Tuple<uint, uint> Durability;  // Minimum and Maximum durability
        public Tuple<double, double> PD;      // Minimum and Maximum Physical Defense
        public double PDLv;                   // PD increase per enchanting level
        public Tuple<double, double> PA;      // Minimum and Maximum Physical Absorb
        public double PALv;                   // PA increase per enchanting level
        public Tuple<byte, byte> BR;          // Minimum and Maximum Blocking ratio
        public Tuple<double, double> MD;      // Minimum and Maximum Magical Defense
        public double MDLv;                   // MD increase per level
        public Tuple<double, double> MA;      // Minimum and Maximum Magical Absorb
        public double MALv;                   // MA increase per enchanting level
        public ushort PDR;                    // Physical Defense reinforce
        public ushort PR;                     // Parry ratio
        public ushort MDR;                    // Magical Defense reinforce
        public ushort AttkDist;               // Attack distance
        public Tuple<ushort, ushort> MinPatk; // Minimum Physical Attack range
        public Tuple<ushort, ushort> MaxPatk; // Maximum Physical Attack range
        public double PatkLv;                 // Physical Attack increase per level
        public Tuple<ushort, ushort> MinMatk; // Minimum Magical Attack range
        public Tuple<ushort, ushort> MaxMatk; // Maximum Magical Attack range
        public double MatkLv;                 // Magical Attack increase per level
        public Tuple<ushort, ushort> MinPhyRef; // Minimum Physical Reinforce Range
        public Tuple<ushort, ushort> MaxPhyRef; // Maximum Physical Reinforce Range
        public Tuple<ushort, ushort> MinMagRef; // Minimum Magical Reinforce Range
        public Tuple<ushort, ushort> MaxMagRef; // Maximum Magical Reinforce Range
        public Tuple<ushort, ushort> AR;      // Maximum and Minimum Attack Rating
        public Tuple<byte, byte> Crit;        // Maximum and Minimum Critical
        public List<Tuple<int, string>> Effects; // Max 20 items
        public byte MaxOpts;
        public bool AvatarFlag;

        private readonly ItemType _type;

        public ItemProperty()
        {
            Types = new sbyte[6];
            Requirements = new List<Tuple<short, byte>>();
            Effects = new List<Tuple<int, string>>();
            _type = ItemType.ItemNotRegistered;
        }

        /// <summary>
        /// Gets the item type.
        /// </summary>
        public ItemType GetType()
        {
            return _type;
        }

        /// <summary>
        /// Gets the type mask for the item.
        /// </summary>
        public ushort GetTypeMask()
        {
            // Implementation would go here
            return 0;
        }

        /// <summary>
        /// Gets the default equipment position for this item.
        /// </summary>
        public ItemEquipPosition GetDefaultPosition()
        {
            // Implementation would go here
            return ItemEquipPosition.InvalidSlot;
        }
    }

    /// <summary>
    /// Helper class for item-related utility functions.
    /// </summary>
    public static class ItemHelper
    {
        /// <summary>
        /// Determines the item type based on type bytes.
        /// </summary>
        /// <param name="t4">Type byte 4</param>
        /// <param name="t5">Type byte 5</param>
        /// <param name="t6">Type byte 6</param>
        /// <returns>The corresponding ItemType</returns>
        public static ItemType GetItemType(byte t4, byte t5, byte t6)
        {
            // Implementation would go here
            return ItemType.ItemNotRegistered;
        }
    }
}
