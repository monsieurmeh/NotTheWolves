using Il2Cpp;
using System;
using System.Collections.Generic;
using MelonLoader;
using HarmonyLib;

namespace NotTheWolves
{
    internal class Patches
    {
        internal static bool IsWolf(BaseAi ai) => ai.m_AiSubType == AiSubType.Wolf;


        internal static bool IsWolfCarcass(BodyHarvest bh)
        {
            BaseAi? ai = bh.gameObject.GetComponent<BaseAi>();
            if (ai != null)
                return IsWolf(ai) && ai.GetAiMode() == AiMode.Dead;

            string name = bh.gameObject.name.ToLowerInvariant();
            return name.Contains("wolf");
        }


        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.Start))]
        internal static class BaseAi_Start
        {
            internal static void Postfix(BaseAi __instance)
            {
                if (IsWolf(__instance))
                {
                    __instance.m_Invulnerable = true;
                }
            }
        }


        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.ApplyDamage), new Type[] { typeof(float), typeof(float), typeof(DamageSource), typeof(string) })]
        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.ApplyDamage), new Type[] { typeof(float), typeof(DamageSource), typeof(string) })]
        internal static class BaseAi_ApplyDamage
        {
            internal static bool Prefix(BaseAi __instance)
            {
                if (IsWolf(__instance))
                {
                    __instance.SetAiMode(AiMode.Flee);
                    return false;
                }
                return true;
            }
        }


        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.SetAiMode))]
        internal static class BaseAi_SetAiMode
        {
            internal static void Prefix(BaseAi __instance, ref AiMode mode)
            {
                if (mode == AiMode.Dead && IsWolf(__instance))
                {
                    mode = AiMode.Flee;
                }
            }
        }


        [HarmonyPatch(typeof(BaseAi), nameof(BaseAi.IsBleedingOut))]
        internal static class BaseAi_IsBleedingOut
        {
            internal static bool Prefix(BaseAi __instance, ref bool __result)
            {
                if (IsWolf(__instance))
                {
                    __instance.m_BleedingOut = false;
                    __result = false;
                    return false;
                }
                return true;
            }
        }


        [HarmonyPatch(typeof(BodyHarvest), nameof(BodyHarvest.Awake))]
        internal static class BodyHarvest_Awake
        {
            internal static void Postfix(BodyHarvest __instance)
            {
                string goName = __instance.gameObject.name;
                BaseAi? ai = __instance.gameObject.GetComponent<BaseAi>();

                if (IsWolfCarcass(__instance))
                {
                    UnityEngine.Object.Destroy(__instance.gameObject);
                }
            }
        }

        [HarmonyPatch(typeof(BodyHarvest), nameof(BodyHarvest.Deserialize))]
        internal static class BodyHarvest_Deserialize
        {
            internal static void Postfix(BodyHarvest __instance)
            {
                if (IsWolfCarcass(__instance))
                {
                    UnityEngine.Object.Destroy(__instance.gameObject);
                }
            }
        }
    }
}
