using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using HarmonyLib;
using Il2CppSoftMasking.Samples;

namespace Demon_Bluff_Mods
{
    public static class Kills
    {
        //Villagers
        //Outcasts
        public static ECharacterStatus golemKill = (ECharacterStatus)90000001;
        public static ECharacterStatus veteranKill = (ECharacterStatus)90000002;
        //Minions
        //This is the Necronomicon
        public static ECharacterStatus mafiaKill = (ECharacterStatus)90000003;
        public static ECharacterStatus bookKill = (ECharacterStatus)90000004;

        public static ECharacterStatus powdermakerKill = (ECharacterStatus)90000005;
        public static ECharacterStatus balancerKill = (ECharacterStatus)90000006;
        public static ECharacterStatus slingerKill = (ECharacterStatus)90000007;
        
        public static ECharacterStatus bersKill = (ECharacterStatus)900000081;
        
        public static ECharacterStatus grenadierKill = (ECharacterStatus)90000012;
        //Demons
        public static ECharacterStatus famineKill = (ECharacterStatus)90000009;
        public static ECharacterStatus pestilenceKill = (ECharacterStatus)90000010;
        public static ECharacterStatus deathKill = (ECharacterStatus)90000011;
        public static ECharacterStatus warKill = (ECharacterStatus)90000008;
        //Neutrals
        public static ECharacterStatus psychoKill = (ECharacterStatus)90000013;
        public static ECharacterStatus doomKill = (ECharacterStatus)90000014;
        public static ECharacterStatus pirateKill = (ECharacterStatus)90000015;
        public static ECharacterStatus courtFoolKill = (ECharacterStatus)90000016;
        [HarmonyPatch(typeof(Character), nameof(Character.ShowDescription))]
        public static class ChangeKillByDemonText
        {
            public static void Postfix(Character __instance)
            {
                if (__instance.statuses.Contains(golemKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Obliterated by the <color=#FF9999>Golem</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(bersKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Destroyed by the <color=#FF9999>Berserker</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(mafiaKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Murdered by the <color=#C20051>Mafia</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(bookKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Killed by the <color=#6B275D>Coven</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(slingerKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Killed by the <color=#6B275D>Slinger</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(powdermakerKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Poisoned by the <color=#6B275D>Powder Maker</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(balancerKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Killed by the <color=#FF9999>Balancer</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(grenadierKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Killed by the <color=#FF9999>Grenadier</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(warKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Destroyed by <color=#FF9999>War</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(deathKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "They died to Armaggedon.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(pestilenceKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Succumbed to <color=#FF9999>Pestilence</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(famineKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Starved by <color=#FF9999>Famine</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(psychoKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Stabbed by the <color=#FF9999>Psychopath</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(doomKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Doomed by the <color=#FF9999>Doomsayer</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(pirateKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Plundered by the <color=#FF9999>Pirate</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
                if (__instance.statuses.Contains(courtFoolKill))
                {
                    HintInfo info = new HintInfo();
                    info.text = "Haunted by the <color=#FF9999>Court Fool</color>.\nCannot use abilities.\nTrue Role is not revealed.";
                    UIEvents.OnShowHint.Invoke(info, __instance.hintPivot);
                }
            }
        }
    }
}
