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

namespace Khamaileon.Property
{
    /// <summary>
    /// Item authority flags
    /// </summary>
    public enum ItemAuthority
    {
        Storageable = 0x01,
        Tradeable = 0x02
    }

    /// <summary>
    /// Equipment slot positions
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
    /// Item type enumeration
    /// 
    /// CH = Chinese
    /// EU = European
    ///
    /// HA = Head Armor
    /// SA = Shoulder Armor
    /// BA = Breast Armor
    /// LA = Leg Armor
    /// AA = Hand Armor
    /// FA = Foot Armor
    ///
    /// TSWORD = Two Handed Sword
    /// TBLADE = Two Handed Blade
    /// TSTAFF = Two Handed Staff
    /// DARKSTAFF = Warlock Rod
    /// </summary>
    public enum ItemType
    {
        NotRegistered,
        ChSword = 2,
        ChBlade,
        ChSpear,
        ChTBlade,
        ChBow,
        EuSword,
        EuTSword,
        EuAxe,
        EuDarkStaff,
        EuTStaff,
        EuCrossbow,
        EuDagger,
        EuHarp,
        EuStaff,
        FortressWeapon,
        ChShield,
        EuShield,
        ChHeavyHA,
        ChHeavySA,
        ChHeavyBA,
        ChHeavyLA,
        ChHeavyAA,
        ChHeavyFA,
        ChLightHA,
        ChLightSA,
        ChLightBA,
        ChLightLA,
        ChLightAA,
        ChLightFA,
        ChClothesHA,
        ChClothesSA,
        ChClothesBA,
        ChClothesLA,
        ChClothesAA,
        ChClothesFA,
        EuHeavyHA,
        EuHeavySA,
        EuHeavyBA,
        EuHeavyLA,
        EuHeavyAA,
        EuHeavyFA,
        EuLightHA,
        EuLightSA,
        EuLightBA,
        EuLightLA,
        EuLightAA,
        EuLightFA,
        EuClothesHA,
        EuClothesSA,
        EuClothesBA,
        EuClothesLA,
        EuClothesAA,
        EuClothesFA,
        ChRing,
        ChEarring,
        ChNecklace,
        EuRing,
        EuEarring,
        EuNecklace,
        AvatarAttach,
        AvatarFlag,
        AvatarNasrun,
        AvatarArmor,
        AvatarHat,
        Gold,
        HPPot,
        MPPot,
        AllPot,
        CosHPPot,
        CosRevival,
        BersekScroll,
        HGPPot,
        SDToken,
        Fireworks,
        CampFire,
        EtcScroll,
        PurificationPill,
        CureAll,
        CosCureAll,
        ReturnScroll,
        CosScroll,
        ReverseReturnScroll,
        GlobalChat,
        StallAvatarScroll,
        FortressRepairKit,
        FortressShockBomb,
        FortressMobScroll,
        FortressGuardScroll,
        FortressStructScroll,
        FortressFlagScroll,
        FortressScroll,
        SPExpScroll,
        TradeItem,
        TradeSpecial,
        JobTrader,
        JobThief,
        JobHunter,
        PVPCape,
        Quest,
        AlchemyMaterial,
        AlchemyElement,
        AlchemyTablet,
        AlchemyRondo,
        AlchemyElixir,
        AlchemyLuckyPowder,
        AlchemyAdvancedElixir,
        SkillRestorePot,
        GuildSoldierScroll,
        GuildEmblemScroll,
        GuildRecallScroll,
        LotteryCard,
        LotteryCardResult,
        PandoraBox,
        PandoraPartyBox,
        Buff,
        XPSPTicket,
        SPTicket,
        ResurrectScroll,
        RepairScroll,
        TransgenderScroll,
        SkinScroll,
        WarehouseScroll,
        EnchantScroll,
        CosExtScroll,
        StatScroll,
        XPScroll,
        PetScroll,
        DevilExtScroll,
        StorageSpaceExpansion,
        MonsterMask,
        MagicCubeElixir,
        Arrow,
        Bolt,
        AlchemyStatusStone,
        AlchemyMagicStone,
        AlchemyAttrStone,
        CosPet,
        CosGrabPet
    }

    /// <summary>
    /// Item groups enumeration
    /// </summary>
    public enum ItemGroups
    {
        WkChWeaponSword = 1,
        WkChWeaponBlade,
        WkChWeaponSpear,
        WkChWeaponTBlade,
        WkChWeaponBow,
        WkChWeaponShield,
        WkChArmorHeavy,
        WkChArmorLight,
        WkChArmorClothes,
        WkChAccessoryNecklace,
        WkChAccessoryEarring,
        WkChAccessoryRing,
        WkEuWeaponSword,
        WkEuWeaponTSword,
        WkEuWeaponDualAxe,
        WkEuWeaponWRod,
        WkEuWeaponCRod,
        WkEuWeaponTStaff,
        WkEuWeaponCrossbow,
        WkEuWeaponDagger,
        WkEuWeaponHarp,
        WkEuWeaponShield,
        WkEuArmorHeavy,
        WkEuArmorLight,
        WkEuArmorRobe,
        WkEuAccessoryNecklace,
        WkEuAccessoryEarring,
        WkEuAccessoryRing,
        WkCostumeTriangle,
        WkCostumeAvatar,
        WkCostumeEtc,
        WkCostumeNasrun,
        WkAlchemyElixir,
        WkAlchemyElement,
        WkAlchemyMagicStone,
        WkAlchemyAttrStone,
        WkAlchemyTablet,
        WkAlchemyMaterial,
        WkCosCos,
        WkCosEtc,
        WkArticlesRecovery,
        WkArticlesCure,
        WkArticlesReturn,
        WkArticlesFortify,
        WkArticlesArrow,
        WkGuildItem,
        WkFortWarWeapon,
        WkFortWarItem,
        WkExchangeCoin,
        WkEventItem,
        WkEtcChange,
        WkEtcSpecial,
        WkEtcSkill,
        WkEtcChat,
        WkEtcRepair,
        WkEtcEtc
    }
}
