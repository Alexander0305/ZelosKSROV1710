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

#include "property/item.h"
#include <array>
#include <tuple>

ITEM_TYPE ItemProperty::GetType() const
{
    return ItemType(Types[3], Types[4], Types[5]);
}

uint16_t ItemProperty::GetTypeMask() const
{
    uint16_t mask = Types[0] | (Types[1] << 1) | (Types[2] << 2) |
                    (Types[3] << 5) | (Types[4] << 7) | (Types[5] << 11);

    return mask;
}

namespace {

// Helper structure for mapping item types to equipment slots
struct ItemSlotMapping {
    ITEM_TYPE type;
    ITEM_EQUIP_POSITION slot;
};

// Compile-time lookup table for weapon types
constexpr std::array<ITEM_TYPE, 14> WEAPON_TYPES = {{
    ITEM_CH_SWORD, ITEM_CH_BLADE, ITEM_CH_SPEAR, ITEM_CH_BOW,
    ITEM_CH_TBLADE, ITEM_EU_SWORD, ITEM_EU_TSWORD, ITEM_EU_AXE,
    ITEM_EU_DAGGER, ITEM_EU_CROSSBOW, ITEM_EU_HARP, ITEM_EU_TSTAFF,
    ITEM_EU_STAFF, ITEM_EU_DARKSTAFF
}};

// Compile-time lookup table for accessory types
constexpr std::array<ITEM_TYPE, 6> ACCESSORY_TYPES = {{
    ITEM_CH_RING, ITEM_EU_RING, ITEM_CH_EARRING, ITEM_EU_EARRING,
    ITEM_CH_NECKLACE, ITEM_EU_NECKLACE
}};

// Compile-time lookup table for shield types
constexpr std::array<ITEM_TYPE, 4> SHIELD_TYPES = {{
    ITEM_CH_SHIELD, ITEM_EU_SHIELD, ITEM_ARROW, ITEM_BOLT
}};

// Compile-time lookup table for job cape types
constexpr std::array<ITEM_TYPE, 4> JOB_CAPE_TYPES = {{
    ITEM_JOB_TRADER, ITEM_JOB_THIEF, ITEM_JOB_HUNTER, ITEM_PVP_CAPE
}};

} // anonymous namespace

ITEM_EQUIP_POSITION ItemProperty::getDefaultPosition() const
{
    const ITEM_TYPE itemType = GetType();

    // Check weapons
    for (const auto& weaponType : WEAPON_TYPES) {
        if (itemType == weaponType) {
            return WEAPON_SLOT;
        }
    }

    // Check accessories
    if (itemType == ITEM_CH_RING || itemType == ITEM_EU_RING) {
        return LEFT_RING_SLOT;
    }
    
    if (itemType == ITEM_CH_EARRING || itemType == ITEM_EU_EARRING) {
        return EARRING_SLOT;
    }
    
    if (itemType == ITEM_CH_NECKLACE || itemType == ITEM_EU_NECKLACE) {
        return NECKLACE_SLOT;
    }

    // Check shields
    for (const auto& shieldType : SHIELD_TYPES) {
        if (itemType == shieldType) {
            return SHIELD_SLOT;
        }
    }

    // Check armor pieces using type groups
    const uint8_t t4 = Types[3];
    const uint8_t t5 = Types[4];
    const uint8_t t6 = Types[5];
    
    // Armor type determination based on t5 value
    if (t4 == 1 && t5 >= 1 && t5 <= 3) {
        // Chinese armor: 1=Cloth, 2=Light, 3=Heavy
        switch (t6) {
            case 1: return HEAD_SLOT;
            case 2: return SHOULDER_SLOT;
            case 3: return CHEST_SLOT;
            case 4: return LEG_SLOT;
            case 5: return HAND_SLOT;
            case 6: return FOOT_SLOT;
            default: break;
        }
    } else if (t4 == 1 && t5 >= 9 && t5 <= 11) {
        // European armor: 9=Cloth, 10=Light, 11=Heavy
        switch (t6) {
            case 1: return HEAD_SLOT;
            case 2: return SHOULDER_SLOT;
            case 3: return CHEST_SLOT;
            case 4: return LEG_SLOT;
            case 5: return HAND_SLOT;
            case 6: return FOOT_SLOT;
            default: break;
        }
    }

    // Check job capes
    for (const auto& capeType : JOB_CAPE_TYPES) {
        if (itemType == capeType) {
            return JOB_CAPE_SLOT;
        }
    }

    return INVALID_SLOT;
}

ITEM_TYPE ItemType (uint8_t t4, uint8_t t5, uint8_t t6)
{
    // Item type mapping based on type codes (t4, t5, t6)
    // t4: Main category (1=Equipment, 2=COS/Pet, 3=Consumable/Scroll)
    // t5: Sub-category
    // t6: Specific item type
    
    // Chinese Armor Sets (t4=1, t5=1..3)
    if (t4 == 1 && t5 >= 1 && t5 <= 3 && t6 >= 1 && t6 <= 6) {
        static const ITEM_TYPE chineseArmor[3][6] = {
            {ITEM_CH_CLOTHES_HA, ITEM_CH_CLOTHES_SA, ITEM_CH_CLOTHES_BA,
             ITEM_CH_CLOTHES_LA, ITEM_CH_CLOTHES_AA, ITEM_CH_CLOTHES_FA},
            {ITEM_CH_LIGHT_HA, ITEM_CH_LIGHT_SA, ITEM_CH_LIGHT_BA,
             ITEM_CH_LIGHT_LA, ITEM_CH_LIGHT_AA, ITEM_CH_LIGHT_FA},
            {ITEM_CH_HEAVY_HA, ITEM_CH_HEAVY_SA, ITEM_CH_HEAVY_BA,
             ITEM_CH_HEAVY_LA, ITEM_CH_HEAVY_AA, ITEM_CH_HEAVY_FA}
        };
        return chineseArmor[t5 - 1][t6 - 1];
    }
    
    // Shields (t4=1, t5=4)
    if (t4 == 1 && t5 == 4) {
        return (t6 == 1) ? ITEM_CH_SHIELD : 
               (t6 == 2) ? ITEM_EU_SHIELD : ITEM_NOT_REGISTERED;
    }
    
    // Chinese Accessories (t4=1, t5=5)
    if (t4 == 1 && t5 == 5 && t6 >= 1 && t6 <= 3) {
        static const ITEM_TYPE chAccessories[3] = {
            ITEM_CH_EARRING, ITEM_CH_NECKLACE, ITEM_CH_RING
        };
        return chAccessories[t6 - 1];
    }
    
    // Weapons (t4=1, t5=6)
    if (t4 == 1 && t5 == 6 && t6 >= 2 && t6 <= 16) {
        static const ITEM_TYPE weapons[15] = {
            ITEM_NOT_REGISTERED,  // index 0 unused (t6=1)
            ITEM_CH_SWORD, ITEM_CH_BLADE, ITEM_CH_SPEAR,
            ITEM_CH_TBLADE, ITEM_CH_BOW, ITEM_EU_SWORD,
            ITEM_EU_TSWORD, ITEM_EU_AXE, ITEM_EU_DARKSTAFF,
            ITEM_EU_TSTAFF, ITEM_EU_CROSSBOW, ITEM_EU_DAGGER,
            ITEM_EU_HARP, ITEM_EU_STAFF, ITEM_FORTRESS_WEAPON
        };
        return weapons[t6 - 1];
    }
    
    // Job Capes (t4=1, t5=7)
    if (t4 == 1 && t5 == 7) {
        switch (t6) {
            case 1: case 6: return ITEM_JOB_TRADER;
            case 2: return ITEM_JOB_THIEF;
            case 3: case 7: return ITEM_JOB_HUNTER;
            case 5: return ITEM_PVP_CAPE;
            default: return ITEM_NOT_REGISTERED;
        }
    }
    
    // European Armor Sets (t4=1, t5=9..11)
    if (t4 == 1 && t5 >= 9 && t5 <= 11 && t6 >= 1 && t6 <= 6) {
        static const ITEM_TYPE euArmor[3][6] = {
            {ITEM_EU_CLOTHES_HA, ITEM_EU_CLOTHES_SA, ITEM_EU_CLOTHES_BA,
             ITEM_EU_CLOTHES_LA, ITEM_EU_CLOTHES_AA, ITEM_EU_CLOTHES_FA},
            {ITEM_EU_LIGHT_HA, ITEM_EU_LIGHT_SA, ITEM_EU_LIGHT_BA,
             ITEM_EU_LIGHT_LA, ITEM_EU_LIGHT_AA, ITEM_EU_LIGHT_FA},
            {ITEM_EU_HEAVY_HA, ITEM_EU_HEAVY_SA, ITEM_EU_HEAVY_BA,
             ITEM_EU_HEAVY_LA, ITEM_EU_HEAVY_AA, ITEM_EU_HEAVY_FA}
        };
        return euArmor[t5 - 9][t6 - 1];
    }
    
    // European Accessories (t4=1, t5=12)
    if (t4 == 1 && t5 == 12 && t6 >= 1 && t6 <= 3) {
        static const ITEM_TYPE euAccessories[3] = {
            ITEM_EU_EARRING, ITEM_EU_NECKLACE, ITEM_EU_RING
        };
        return euAccessories[t6 - 1];
    }
    
    // Avatar Items (t4=1, t5=13)
    if (t4 == 1 && t5 == 13 && t6 >= 1 && t6 <= 4) {
        static const ITEM_TYPE avatars[4] = {
            ITEM_AVATAR_HAT, ITEM_AVATAR_ARMOR,
            ITEM_AVATAR_ATTACH, ITEM_AVATAR_FLAG
        };
        return avatars[t6 - 1];
    }
    
    // Avatar Nasrun (t4=1, t5=14)
    if (t4 == 1 && t5 == 14 && t6 == 1) {
        return ITEM_AVATAR_NASRUN;
    }
    
    // COS/Pet Items (t4=2)
    if (t4 == 2) {
        if (t5 == 1) {
            return (t6 == 1) ? ITEM_COS_PET :
                   (t6 == 2) ? ITEM_COS_GRAB_PET : ITEM_NOT_REGISTERED;
        }
        if (t5 == 2 && t6 == 0) {
            return ITEM_MONSTER_MASK;
        }
        if (t5 == 3 && t6 == 1) {
            return ITEM_MAGIC_CUBE_ELIXIR;
        }
    }
    
    // Consumables and Scrolls (t4=3)
    if (t4 == 3) {
        // Potions and Recovery (t5=1)
        if (t5 == 1) {
            switch (t6) {
                case 1: return ITEM_HP_POT;
                case 2: return ITEM_MP_POT;
                case 3: return ITEM_ALL_POT;
                case 4: return ITEM_COS_HP_POT;
                case 6: return ITEM_COS_REVIVAL;
                case 8: return ITEM_BERSEK_SCROLL;
                case 9: return ITEM_HGP_POT;
                case 10: return ITEM_FORTRESS_REPAIR_KIT;
                default: break;
            }
        }
        // Cure Items (t5=2)
        else if (t5 == 2) {
            switch (t6) {
                case 1: return ITEM_PURIFICATION_PILL;
                case 6: return ITEM_CURE_ALL;
                case 7: return ITEM_COS_CURE_ALL;
                default: break;
            }
        }
        // Scrolls (t5=3)
        else if (t5 == 3) {
            switch (t6) {
                case 1: return ITEM_RETURN_SCROLL;
                case 2: return ITEM_COS_SCROLL;
                case 3: return ITEM_REVERSE_RETURN_SCROLL;
                case 4: return ITEM_STALL_AVATAR_SCROLL;
                case 5: return ITEM_GLOBAL_CHAT;
                case 6: return ITEM_FORTRESS_MOB_SCROLL;
                case 7: return ITEM_FORTRESS_GUARD_SCROLL;
                case 8: return ITEM_FORTRESS_STRUCT_SCROLL;
                case 9: return ITEM_FORTRESS_FLAG_SCROLL;
                case 10: return ITEM_SP_EXP_SCROLL;
                case 11: return ITEM_FORTRESS_SCROLL;
                default: break;
            }
        }
        // Ammunition (t5=4)
        else if (t5 == 4) {
            return (t6 == 1) ? ITEM_ARROW :
                   (t6 == 2) ? ITEM_BOLT : ITEM_NOT_REGISTERED;
        }
        // Currency (t5=5)
        else if (t5 == 5) {
            return (t6 == 0) ? ITEM_GOLD :
                   (t6 == 1) ? ITEM_SD_TOKEN : ITEM_NOT_REGISTERED;
        }
        // Event Items (t5=6)
        else if (t5 == 6) {
            return (t6 == 1) ? ITEM_FIREWORKS :
                   (t6 == 2) ? ITEM_FORTRESS_SHOCK_BOMB : ITEM_NOT_REGISTERED;
        }
        // Camp Fire (t5=7)
        else if (t5 == 7 && t6 == 1) {
            return ITEM_CAMP_FIRE;
        }
        // Trade Items (t5=8)
        else if (t5 == 8) {
            return (t6 == 0) ? ITEM_ETC_SCROLL :
                   (t6 == 1) ? ITEM_TRADE_ITEM :
                   (t6 == 2) ? ITEM_TRADE_SPECIAL : ITEM_NOT_REGISTERED;
        }
        // Quest Items (t5=9)
        else if (t5 == 9 && t6 == 0) {
            return ITEM_QUEST;
        }
        // Alchemy Elixirs (t5=10)
        else if (t5 == 10) {
            switch (t6) {
                case 1: return ITEM_ALCHEMY_ELIXIR;
                case 2: return ITEM_ALCHEMY_LUCKY_POWDER;
                case 4: return ITEM_ALCHEMY_ADVANCED_ELIXIR;
                default: break;
            }
        }
        // Alchemy Stones/Materials (t5=11)
        else if (t5 == 11) {
            switch (t6) {
                case 1: return ITEM_ALCHEMY_MAGIC_STONE;
                case 2: return ITEM_ALCHEMY_ATTR_STONE;
                case 3: return ITEM_ALCHEMY_TABLET;
                case 4: return ITEM_ALCHEMY_MATERIAL;
                case 5: return ITEM_ALCHEMY_ELEMENT;
                case 6: return ITEM_ALCHEMY_RONDO;
                case 7: return ITEM_ALCHEMY_STATUS_STONE;
                default: break;
            }
        }
        // Guild Items (t5=12)
        else if (t5 == 12) {
            switch (t6) {
                case 1: return ITEM_GUILD_SOLDIER_SCROLL;
                case 2: return ITEM_GUILD_EMBLEM_SCROLL;
                case 3: return ITEM_GUILD_RECALL_SCROLL;
                default: break;
            }
        }
        // Special Scrolls (t5=13)
        else if (t5 == 13) {
            switch (t6) {
                case 0: return ITEM_SKILL_RESTORE_POT;
                case 1: return ITEM_BUFF;
                case 4: return ITEM_XP_SP_TICKET;
                case 5: return ITEM_SP_TICKET;
                case 6: return ITEM_RESURRECT_SCROLL;
                case 7: return ITEM_REPAIR_SCROLL;
                case 8: return ITEM_TRANSGENDER_SCROLL;
                case 9: return ITEM_SKIN_SCROLL;
                case 10: return ITEM_WAREHOUSE_SCROLL;
                case 11: return ITEM_ENCHANT_SCROLL;
                case 12: return ITEM_COS_EXT_SCROLL;
                case 13: return ITEM_STAT_SCROLL;
                case 14: return ITEM_XP_SCROLL;
                case 15: return ITEM_PET_SCROLL;
                case 16: return ITEM_DEVIL_EXT_SCROLL;
                case 17: return ITEM_STORAGE_SPACE_EXPANSION;
                default: break;
            }
        }
        // Lottery Cards (t5=14)
        else if (t5 == 14) {
            return (t6 == 1) ? ITEM_LOTTERY_CARD :
                   (t6 == 2) ? ITEM_LOTTERY_CARD_RESULT : ITEM_NOT_REGISTERED;
        }
        // Pandora Boxes (t5=15)
        else if (t5 == 15) {
            return (t6 == 1) ? ITEM_PANDORA_BOX :
                   (t6 == 2) ? ITEM_PANDORA_PARTY_BOX : ITEM_NOT_REGISTERED;
        }
    }
    
    return ITEM_NOT_REGISTERED;
}
