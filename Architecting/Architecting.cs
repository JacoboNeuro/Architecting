using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Utils;
using System.Reflection;


namespace Architecting
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    public class Architecting : BaseUnityPlugin
    {
        private const string PluginName = "Architecting";
        public const string PluginVersion = "0.2.0";
        private const string PluginGUID = "Jacobo.Architecting";

 
        internal const string cMaxSupport = "Maximum Stability Multiplier";
        internal const string cHorRange = "Horizontal Range Multiplier";
        internal const string cVerRange = "Vertical Range Multiplier";
        internal const string cMaxHealth = "Health Multiplier";
        internal const string cWaterImmune = "Skill Level required to unlock water immunity";
        internal const string cLavaResist = "Skill Level required to unlock lava and cinder resistance";
        internal const string cLavaImmune = "Skill Level required to unlock lava and cinder immunity";
        internal const string cDamageResist = "Damage Resistance Multiplier";

        internal const string cWood = "Wood";
        private static ConfigEntry<float> WoodHealthMultiplier;
        private static ConfigEntry<float> WoodMaxSupportMultiplier;
        private static ConfigEntry<float> WoodHorLossMultiplier;
        private static ConfigEntry<float> WoodVerLossMultiplier;
        private static ConfigEntry<int> WoodWaterImmune;
        private static ConfigEntry<int> WoodLavaResist;
        private static ConfigEntry<int> WoodLavaImmune;
        private static ConfigEntry<float> WoodDamageResistMultiplier;

        internal const string cStone = "Stone";
        private static ConfigEntry<float> StoneHealthMultiplier;
        private static ConfigEntry<float> StoneMaxSupportMultiplier;
        private static ConfigEntry<float> StoneHorLossMultiplier;
        private static ConfigEntry<float> StoneVerLossMultiplier;
        private static ConfigEntry<int> StoneLavaResist;
        private static ConfigEntry<int> StoneLavaImmune;
        private static ConfigEntry<float> StoneDamageResistMultiplier;

        internal const string cIron = "Metal";
        private static ConfigEntry<float> IronHealthMultiplier;
        private static ConfigEntry<float> IronMaxSupportMultiplier;
        private static ConfigEntry<float> IronHorLossMultiplier;
        private static ConfigEntry<float> IronVerLossMultiplier;
        private static ConfigEntry<int> IronWaterImmune;
        private static ConfigEntry<int> IronLavaResist;
        private static ConfigEntry<int> IronLavaImmune;
        private static ConfigEntry<float> IronDamageResistMultiplier;

        internal const string cHardWood = "Hardwood/Dvergr Wood";
        private static ConfigEntry<float> HardWoodHealthMultiplier;
        private static ConfigEntry<float> HardWoodMaxSupportMultiplier;
        private static ConfigEntry<float> HardWoodHorLossMultiplier;
        private static ConfigEntry<float> HardWoodVerLossMultiplier;
        private static ConfigEntry<int> HardWoodWaterImmune;
        private static ConfigEntry<int> HardWoodLavaResist;
        private static ConfigEntry<int> HardWoodLavaImmune;
        private static ConfigEntry<float> HardWoodDamageResistMultiplier;


        internal const string cMarble = "Marble";
        private static ConfigEntry<float> MarbleHealthMultiplier;
        private static ConfigEntry<float> MarbleMaxSupportMultiplier;
        private static ConfigEntry<float> MarbleHorLossMultiplier;
        private static ConfigEntry<float> MarbleVerLossMultiplier;
        private static ConfigEntry<int> MarbleLavaResist;
        private static ConfigEntry<int> MarbleLavaImmune;
        private static ConfigEntry<float> MarbleDamageResistMultiplier;



        internal const string cAshstone = "Grausten";
        private static ConfigEntry<float> AshstoneHealthMultiplier;
        private static ConfigEntry<float> AshstoneMaxSupportMultiplier;
        private static ConfigEntry<float> AshstoneHorLossMultiplier;
        private static ConfigEntry<float> AshstoneVerLossMultiplier;
        private static ConfigEntry<int> AshstoneLavaResist;
        private static ConfigEntry<int> AshstoneLavaImmune;
        private static ConfigEntry<float> AshstoneDamageResistMultiplier;


        internal const string cAncient = "Ancient - Unused unless modded";
        private static ConfigEntry<float> AncientHealthMultiplier;
        private static ConfigEntry<float> AncientMaxSupportMultiplier;
        private static ConfigEntry<float> AncientHorLossMultiplier;
        private static ConfigEntry<float> AncientVerLossMultiplier;
        private static ConfigEntry<int> AncientLavaResist;
        private static ConfigEntry<int> AncientLavaImmune;
        private static ConfigEntry<float> AncientDamageResistMultiplier;


        public void Awake()
        {
            CreateConfig();
            Config.Save();
            Assembly assembly = Assembly.GetExecutingAssembly();
            Harmony harmony = new(PluginGUID);
            harmony.PatchAll(assembly);
            Jotunn.Logger.LogInfo("Architecting config and patches ready");
        }
    
        public void CreateConfig()
        {
            ConfigurationManagerAttributes isAdminOnly = new ConfigurationManagerAttributes { IsAdminOnly = true };
            // Wood
            WoodHealthMultiplier = Config.Bind(cWood, cMaxHealth, 5f, new ConfigDescription("How many times placed wood pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            WoodMaxSupportMultiplier = Config.Bind(cWood, cMaxSupport, 3f, new ConfigDescription("How many times placed wood pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            WoodHorLossMultiplier = Config.Bind(cWood, cHorRange, 3f, new ConfigDescription("How many times the capacity to place subsequent wood pieces horizontally will be multiplied at level 100. Vanilla is 1, which amounts to about 10 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            WoodVerLossMultiplier = Config.Bind(cWood, cVerRange, 3f, new ConfigDescription("How many times the capacity to place subsequent wood pieces vertically will be multiplied at level 100. Vanilla is 1, which amounts to about 14 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            WoodWaterImmune = Config.Bind(cWood, cWaterImmune, 20, new ConfigDescription("The skill level at which placed wood pieces will become immune to water damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            WoodLavaResist = Config.Bind(cWood, cLavaResist, 50, new ConfigDescription("The skill level at which placed wood pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            WoodLavaImmune = Config.Bind(cWood, cLavaImmune, 70, new ConfigDescription("The skill level at which placed wood pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            WoodDamageResistMultiplier = Config.Bind(cWood, cDamageResist, 0.33f, new ConfigDescription("The factor by which damage to wood pieces will be reduced at level 100. The default is 0.33, this is 1/3 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));
            
            // Stone
            StoneHealthMultiplier = Config.Bind(cStone, cMaxHealth, 5f, new ConfigDescription("How many times placed wood pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            StoneMaxSupportMultiplier = Config.Bind(cStone, cMaxSupport, 2f, new ConfigDescription("How many times placed stone pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            StoneHorLossMultiplier = Config.Bind(cStone, cHorRange, 3f, new ConfigDescription("How many times the capacity to place subsequent stone pieces horizontally will be multiplied at level 100. Vanilla is 1, which amounts to about 1 metre.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            StoneVerLossMultiplier = Config.Bind(cStone, cVerRange, 4f, new ConfigDescription("How many times the capacity to place subsequent stone pieces vertically will be multiplied at level 100. Vanilla is 1, which amounts to about 14 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            StoneLavaResist = Config.Bind(cStone, cLavaResist, 40, new ConfigDescription("The skill level at which placed stone pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            StoneLavaImmune = Config.Bind(cStone, cLavaImmune, 60, new ConfigDescription("The skill level at which placed stone pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            StoneDamageResistMultiplier = Config.Bind(cWood, cDamageResist, 0.5f, new ConfigDescription("The factor by which damage to wood pieces will be reduced at level 100. The default is 0.5, this is 1/2 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));

            // Iron
            IronHealthMultiplier = Config.Bind(cIron, cMaxHealth, 5f, new ConfigDescription("How many times placed metal pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            IronMaxSupportMultiplier = Config.Bind(cIron, cMaxSupport, 2f, new ConfigDescription("How many times placed metal pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            IronHorLossMultiplier = Config.Bind(cIron, cHorRange, 2f, new ConfigDescription("How many times the capacity to place subsequent metal pieces horizontally will be multiplied at level 100. Vanilla is 1, which amounts to about 48 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            IronVerLossMultiplier = Config.Bind(cIron, cVerRange, 2f, new ConfigDescription("How many times the capacity to place subsequent metal pieces vertically will be multiplied at level 100. Vanilla is 1, which amounts to about 48 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            IronWaterImmune = Config.Bind(cIron, cWaterImmune, 20, new ConfigDescription("The skill level at which placed metal pieces will become immune to water damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            IronLavaResist = Config.Bind(cIron, cLavaResist, 40, new ConfigDescription("The skill level at which placed metal pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            IronLavaImmune = Config.Bind(cIron, cLavaImmune, 60, new ConfigDescription("The skill level at which placed metal pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            IronDamageResistMultiplier = Config.Bind(cIron, cDamageResist, 0.5f, new ConfigDescription("The factor by which damage to metal pieces will be reduced at level 100. The default is 0.5, this is 1/2 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));

            // Hardwood
            HardWoodHealthMultiplier = Config.Bind(cHardWood, cMaxHealth, 5f, new ConfigDescription("How many times placed hardwood/dvergr wood pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            HardWoodMaxSupportMultiplier = Config.Bind(cHardWood, cMaxSupport, 3f, new ConfigDescription("How many times placed hardwood/dvergr wood pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            HardWoodHorLossMultiplier = Config.Bind(cHardWood, cHorRange, 3f, new ConfigDescription("How many times the capacity to place subsequent hardwood/dvergr wood pieces horizontally will be multiplied by at level 100. Vanilla is 1, which amounts to about 10 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            HardWoodVerLossMultiplier = Config.Bind(cHardWood, cVerRange, 3f, new ConfigDescription("How many times the capacity to place subsequent hardwood/dvergr wood pieces vertically will be multiplied by at level 100. Vanilla is 1, which amounts to about 14 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            HardWoodWaterImmune = Config.Bind(cHardWood, cWaterImmune, 20, new ConfigDescription("The skill level at which placed hardwood/dvergr wood pieces will become immune to water damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            HardWoodLavaResist = Config.Bind(cHardWood, cLavaResist, 50, new ConfigDescription("The skill level at which placed hardwood/dvergr wood pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            HardWoodLavaImmune = Config.Bind(cHardWood, cLavaImmune, 70, new ConfigDescription("The skill level at which placed hardwood/dvergr wood pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            HardWoodDamageResistMultiplier = Config.Bind(cHardWood, cDamageResist, 0.33f, new ConfigDescription("The factor by which damage to hardwood/dvergr wood pieces will be reduced at level 100. The default is 0.33, this is 1/3 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));

            // Marble
            MarbleHealthMultiplier = Config.Bind(cMarble, cMaxHealth, 5f, new ConfigDescription("How many times placed marble pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            MarbleMaxSupportMultiplier = Config.Bind(cMarble, cMaxSupport, 2f, new ConfigDescription("How many times placed marble pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            MarbleHorLossMultiplier = Config.Bind(cMarble, cHorRange, 3f, new ConfigDescription("How many times the capacity to place subsequent marble pieces horizontally will be multiplied at level 100. Vanilla is 1, which amounts to about 4 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            MarbleVerLossMultiplier = Config.Bind(cMarble, cVerRange, 4f, new ConfigDescription("How many times the capacity to place subsequent marble pieces vertically will be multiplied at level 100. Vanilla is 1, which amounts to about 18 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            MarbleLavaResist = Config.Bind(cMarble, cLavaResist, 30, new ConfigDescription("The skill level at which placed marble pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            MarbleLavaImmune = Config.Bind(cMarble, cLavaImmune, 50, new ConfigDescription("The skill level at which placed marble pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            MarbleDamageResistMultiplier = Config.Bind(cMarble, cDamageResist, 0.66f, new ConfigDescription("The factor by which damage to marble pieces will be reduced at level 100. The default is 0.66, this is 2/3 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));

            // Ashstone
            AshstoneHealthMultiplier = Config.Bind(cAshstone, cMaxHealth, 5f, new ConfigDescription("How many times placed grausten pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AshstoneMaxSupportMultiplier = Config.Bind(cAshstone, cMaxSupport, 2f, new ConfigDescription("How many times placed grausten pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AshstoneHorLossMultiplier = Config.Bind(cAshstone, cHorRange, 2f, new ConfigDescription("How many times the capacity to place subsequent grausten pieces horizontally will be multiplied at level 100. Vanilla is 1, which amounts to about 6 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AshstoneVerLossMultiplier = Config.Bind(cAshstone, cVerRange, 3f, new ConfigDescription("How many times the capacity to place subsequent grausten pieces vertically will be multiplied at level 100. Vanilla is 1, which amounts to about 24 metres.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AshstoneLavaResist = Config.Bind(cAshstone, cLavaResist, 20, new ConfigDescription("The skill level at which placed grausten pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            AshstoneLavaImmune = Config.Bind(cAshstone, cLavaImmune, 30, new ConfigDescription("The skill level at which placed grausten pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            AshstoneDamageResistMultiplier = Config.Bind(cAshstone, cDamageResist, 0.66f, new ConfigDescription("The factor by which damage to grausten pieces will be reduced at level 100. The default is 0.66, this is 2/3 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));


            // Ancient
            AncientHealthMultiplier = Config.Bind(cAncient, cMaxHealth, 5f, new ConfigDescription("How many times placed ancient pieces' maximum health will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AncientMaxSupportMultiplier = Config.Bind(cAncient, cMaxSupport, 2f, new ConfigDescription("How many times placed ancient pieces' maximum stability will be multiplied at level 100. Vanilla is 1.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AncientHorLossMultiplier = Config.Bind(cAncient, cHorRange, 2f, new ConfigDescription("How many times the capacity to place subsequent ancient pieces horizontally will be multiplied at level 100. These are not normally placeable.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AncientVerLossMultiplier = Config.Bind(cAncient, cVerRange, 3f, new ConfigDescription("How many times the capacity to place subsequent ancient pieces vertically will be multiplied at level 100. These are not normally placeable.", new AcceptableValueRange<float>(1f, 10f), isAdminOnly));
            AncientLavaResist = Config.Bind(cAshstone, cLavaResist, 20, new ConfigDescription("The skill level at which placed ancient pieces will become resistant to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            AncientLavaImmune = Config.Bind(cAshstone, cLavaImmune, 30, new ConfigDescription("The skill level at which placed ancient pieces will become immune to lava and cinder damage.", new AcceptableValueRange<int>(1, 100), isAdminOnly));
            AncientDamageResistMultiplier = Config.Bind(cAshstone, cDamageResist, 0.8f, new ConfigDescription("The factor by which damage to ancient pieces will be reduced at level 100. The default is 0.8, this is 4/5 less damage at level 100.", new AcceptableValueRange<float>(0f, 0.9f), isAdminOnly));

        }


        [HarmonyPatch(typeof(Piece), nameof(Piece.SetCreator))]
        public static class SetCreator_Patch
        {
             private static void Postfix(Piece __instance)
             {
                float skillFactor = Player.m_localPlayer.GetSkillFactor(Skills.SkillType.Crafting);
                __instance.m_nview.GetZDO().Set("creator_skill", skillFactor);
             }
        }

        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.GetMaterialProperties))]
        public static class GetMaterial_Patch
        {
            private static void Postfix(WearNTear __instance, ref float maxSupport, ref float horizontalLoss, ref float verticalLoss)
            {   //This bit gets angry unless we check that the creator is set this way. idk why yet.
                if (__instance.m_nview.GetZDO()?.GetLong(ZDOVars.s_creator) != null && __instance.m_nview.GetZDO()?.GetLong(ZDOVars.s_creator) != 0L)
                {

                    float skillFactor = __instance.m_nview.GetZDO().GetFloat("creator_skill");
                    switch (__instance.m_materialType)
                    {  
                  
                    case WearNTear.MaterialType.Wood:
                        maxSupport *= 1f + skillFactor * (WoodMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f +  skillFactor * (WoodHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (WoodVerLossMultiplier.Value - 1);
                            if (skillFactor >= WoodWaterImmune.Value * 0.01f)
                            { __instance.m_noRoofWear = false; }
                            if (skillFactor >= WoodLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                            if (skillFactor >= WoodLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.Stone:
                        maxSupport *= 1f + skillFactor * (StoneMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (StoneHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (StoneVerLossMultiplier.Value - 1);
                            if (skillFactor >= StoneLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                            if (skillFactor >= StoneLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.Iron:
                        maxSupport *= 1f + skillFactor * (IronMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (IronHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (IronVerLossMultiplier.Value - 1);
                        if (skillFactor >= IronWaterImmune.Value * 0.01f)
                            { __instance.m_noRoofWear = false; }
                        if (skillFactor >= IronLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= IronLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.HardWood:
                        maxSupport *= 1f + skillFactor * (HardWoodMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (HardWoodHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (HardWoodVerLossMultiplier.Value - 1);
                        if (skillFactor >= HardWoodWaterImmune.Value * 0.01f)
                            { __instance.m_noRoofWear = false; }
                        if (skillFactor >= HardWoodLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= HardWoodLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.Marble:
                        maxSupport *= 1f + skillFactor * (MarbleMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (MarbleHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (MarbleVerLossMultiplier.Value - 1);
                        if (skillFactor >= MarbleLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= MarbleLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.Ashstone:
                        maxSupport *= 1f + skillFactor * (AshstoneMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (AshstoneHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (AshstoneVerLossMultiplier.Value - 1);
                        if (skillFactor >= AshstoneLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= AshstoneLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    case WearNTear.MaterialType.Ancient:
                        maxSupport *= 1f + skillFactor * (AncientMaxSupportMultiplier.Value - 1);
                        horizontalLoss /= 1f + skillFactor * (AncientHorLossMultiplier.Value - 1);
                        verticalLoss /= 1f + skillFactor * (AncientVerLossMultiplier.Value - 1);
                        if (skillFactor >= AncientLavaResist.Value * 0.01f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= AncientLavaImmune.Value * 0.01f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    default:
                        maxSupport *= 1f + skillFactor * 5f;
                        horizontalLoss *= 1f - skillFactor * 5f;
                        verticalLoss *= 1f - skillFactor * 5f;
                        if (skillFactor >= 0.5f)
                            { __instance.m_noRoofWear = false; }
                        if (skillFactor >= 0.5f)
                            { __instance.m_ashDamageResist = true; }
                        if (skillFactor >= 0.5f)
                            { __instance.m_ashDamageImmune = true; }
                        break;
                    }
                }
            }
        }
        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.Damage))]
        public static class ReduceDamage_Patch
        {
            private static void Prefix(WearNTear __instance, ref HitData hit)
            {   //This bit gets angry unless we check that the creator is set this way. idk why yet.
                if (__instance.m_nview.GetZDO()?.GetLong(ZDOVars.s_creator) != null && __instance.m_nview.GetZDO()?.GetLong(ZDOVars.s_creator) != 0L)
                {

                    float skillFactor = __instance.m_nview.GetZDO().GetFloat("creator_skill");
                    switch (__instance.m_materialType)
                    {
                        case WearNTear.MaterialType.Wood:
                            hit.m_damage.m_damage *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (WoodDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.Stone:
                            hit.m_damage.m_damage *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (StoneDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.Iron:
                            hit.m_damage.m_damage *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (IronDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.HardWood:
                            hit.m_damage.m_damage *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (HardWoodDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.Marble:
                            hit.m_damage.m_damage *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (MarbleDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.Ashstone:
                            hit.m_damage.m_damage *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (AshstoneDamageResistMultiplier.Value);
                            break;
                        case WearNTear.MaterialType.Ancient:
                            hit.m_damage.m_damage *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_slash *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_chop *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_fire *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_frost *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (AncientDamageResistMultiplier.Value);
                            break;
                        default:
                            hit.m_damage.m_damage *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_blunt *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_pierce *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_slash *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_chop *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_pickaxe *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_fire *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_frost *= 1f - skillFactor * (0.5f);
                            hit.m_damage.m_lightning *= 1f - skillFactor * (0.5f);
                            break;
                    }
                }
            }
        }
        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.Start))]
        public static class MaxHealth_Patch
        {
            private static void Prefix(WearNTear __instance)
            {
                float skillFactor = __instance.m_nview?.GetZDO()?.GetFloat("creator_skill") ?? 0f;
                switch (__instance.m_materialType)
                {
                    case WearNTear.MaterialType.Wood:
                        __instance.m_health *= 1f + skillFactor * (WoodHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.Stone:
                        __instance.m_health *= 1f + skillFactor * (StoneHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.Iron:
                        __instance.m_health *= 1f + skillFactor * (IronHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.HardWood:
                        __instance.m_health *= 1f + skillFactor * (HardWoodHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.Marble:
                        __instance.m_health *= 1f + skillFactor * (MarbleHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.Ashstone:
                        __instance.m_health *= 1f + skillFactor * (AshstoneHealthMultiplier.Value - 1);
                        break;
                    case WearNTear.MaterialType.Ancient:
                        __instance.m_health *= 1f + skillFactor * (AncientHealthMultiplier.Value - 1);
                        break;
                    default:
                        __instance.m_health *= 1f + skillFactor * 5f;
                        break;
                }
            }

        }
    }
}
        

    