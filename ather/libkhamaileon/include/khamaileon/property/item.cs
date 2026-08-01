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
    /// Authority enumeration.
    /// </summary>
    public enum Authority
    {
        Storageable = 0x01,
        Tradeable = 0x02,
    }

    /// <summary>
    /// EquipPosition enumeration.
    /// </summary>
    public enum EquipPosition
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
        InvalidSlot = 255,
    }

}