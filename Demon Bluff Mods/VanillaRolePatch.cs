using Demon_Bluff_Mods;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppTMPro;
using JetBrains.Annotations;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[HarmonyPatch]
public static class VanillaPatch
{

    [HarmonyPatch(typeof(ObjectivesUI), nameof(ObjectivesUI.UpdateObjectives))]
    [HarmonyPriority(Priority.Last)]
    public static class ChangeCounter
    {
        public static void Postfix(ObjectivesUI __instance)
        {
            bool Kitsune = false;
            bool Medusa = false;
            bool Mafia = false;
            foreach (Character c in Gameplay.CurrentCharacters)
            {
                if (c.dataRef.characterId == "Medusa_POW")
                {
                    Medusa = true;
                }
                if (c.dataRef.characterId == "Kitsune_POW")
                {
                    Kitsune = true;
                }
                if (c.dataRef.characterId == "Godfather2_POW" || c.dataRef.characterId == "Mafioso_POW")
                {
                    Mafia = true;
                }
            }
            if (!Kitsune && !Medusa && !Mafia) return;
            int minions = Gameplay.CurrentScript.minion;
            int demons = Gameplay.CurrentScript.demon;
            var deadCharacters = Gameplay.DeadCharacters;
            int EvilsKilled = 0;

            foreach (var deadCharacter in deadCharacters)
            {
                if (deadCharacter.alignment == EAlignment.Evil)
                {
                    EvilsKilled++;
                }
            }
            if (Medusa || Mafia)
            {
                __instance.evilsKilled.text = string.Format("<color=grey>Evils killed:</color> <color=red>?");
            }
            else
            {
                __instance.evilsKilled.text = string.Format("<color=grey>Evils killed:</color> <color=red>{0}", EvilsKilled);
            }


            string minionCountText = "Minions";
            if (minions == 1)
            {
                minionCountText = "Minion";
            }
            string demonCountText = "Demons";
            if (demons == 1)
            {
                demonCountText = "Demon";
            }
            __instance.objective.text = string.Format("Find and Execute all Evil Characters<br><color=grey><size=18>(<color=orange>{0}+ {2}</color> and <color=red>{1}+ {3} </color>)", minions, demons, minionCountText, demonCountText);
            if (Medusa)
            {
                __instance.objective.text = "Find and Execute all Evil Characters.";
                var texts = __instance.GetComponentsInChildren<TMP_Text>(true);

                foreach (var text in texts)
                {
                    if (text == null)
                        continue;

                    if (text.text != null && text.text.Contains("Score:"))
                    {
                        text.text = "<size=20><color=grey>Score: <color=green><size=24>?";
                    }
                }
            }
        }
    }
    public static void DisableRedText()
    {
        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject obj in objects)
        {
            if (obj != null && obj.name == "FloatingScore")
            {
                obj.SetActive(false);
            }
        }

    }
    public static void DisableHealthView()
    {
        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();
        if (CheckForKitsune() || CheckForMedusa() || CheckForMafia())
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null && obj.name == "FloatingScore")
                {
                    obj.SetActive(false);
                }
            }
        }
    }
    [HarmonyPatch(typeof(DisguiseIcon), nameof(DisguiseIcon.OnEnable))]
    public static class HideDisguiseIconPatch
    {
        public static void Postfix(DisguiseIcon __instance)
        {
            if (__instance != null && (CheckForKitsune() || CheckForMedusa() || CheckForMafia()))
            {
                __instance.gameObject.SetActive(false);
            }
        }
    }
    [HarmonyPatch(typeof(HealthView), "RefreshView")]
    public static class HealthViewPatch
    {
        [HarmonyPostfix]
        public static void Postfix(HealthView __instance)
        {
            if (__instance.text != null && (CheckForKitsune() || CheckForMedusa() || CheckForMafia()))
            {
                __instance.text.text = "?";

            }
        }
    }
    public static bool CheckForMedusa()
    {
        if (Gameplay.CurrentCharacters != null)
            foreach (Character c in Gameplay.CurrentCharacters)
            {
                if (c.dataRef.characterId == "Medusa_POW")
                {
                    return true;
                }
            }
        return false;
    }
    public static bool CheckForKitsune()
    {
        if (Gameplay.CurrentCharacters != null)
            foreach (Character c in Gameplay.CurrentCharacters)
            {
                if (c.dataRef.characterId == "Kitsune_POW")
                {
                    return true;
                }
            }
        return false;
    }
    public static bool CheckForMafia()
    {
        if (Gameplay.CurrentCharacters != null)
            foreach (Character c in Gameplay.CurrentCharacters)
            {
                if (c.dataRef.characterId == "Godfather2_POW" || c.dataRef.characterId == "Mafioso_POW")
                {
                    return true;
                }
            }
        return false;
    }
    public static bool CheckForPirate()
    {
        if (Gameplay.CurrentCharacters != null)
            foreach (Character c in Gameplay.CurrentCharacters)
            {
                if (c.dataRef.characterId == "Pirate_POW")
                {
                    return true;
                }
            }
        return false;
    }
}


   [HarmonyPatch(typeof(Character), nameof(Character.Act))]
public static class InfoViewPatch
{
    private static readonly Dictionary<Character, Il2CppSystem.Action<ActedInfo, ETriggerPhase>>
    _hooks = new();

    [HarmonyPostfix]
    public static void Postfix(Character __instance, ETriggerPhase trigger)
    {
        if (_hooks.ContainsKey(__instance))
            return;
        if (__instance == null)
            return;
        //This used ChatGPT unfortunately. I didnt know how to access ActedInfo from here.

           var original = __instance.onAboutToAct;

            System.Action<ActedInfo, ETriggerPhase> callback = (info, phase) =>
            {
                List<string> numberString = new List<string>();
                List<Character> characterAssociated = new List<Character>();
                foreach (Character c in Gameplay.CurrentCharacters)
                {
                   // MelonLogger.Msg("Checking for Mirrorman");
                    if(c.role is Mirrorman)
                    {
                       // MelonLogger.Msg("Found a Mirrorman");
                        numberString.Add($"#{c.id}");
                        characterAssociated.Add(c);
                    }
                }
                ActedInfo aboutToActInfo = info;
                if (aboutToActInfo != null)
                {
                   // MelonLogger.Msg("Replacing for the Mirrorman");
                    info = changeNumber(info,numberString,characterAssociated,__instance);
                }
                original?.Invoke(info, phase);
            };

            var converted = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<ActedInfo, ETriggerPhase>
   >(callback);

            _hooks[__instance] = converted;
            __instance.onAboutToAct = converted;
    }
    public static ActedInfo changeNumber(ActedInfo info, List<string> numberString, List<Character> characterAssociated, Character charRef)
    {
        if(numberString.Count() == 0)
        {
            return info;
        }
        foreach (string s in numberString)
        {
            if (info.desc.Contains(s)){
                info.desc = info.desc.Replace(s, $"#{charRef.id}");
            }
            if (info.characters != null)
            {
                if (info.characters.Count > 0)
                {
                    foreach (Character c in characterAssociated)
                    {
                        if (info.characters.Contains(c))
                        {
                            int charIndex = info.characters.IndexOf(c);
                            info.characters.RemoveAt(charIndex);
                            info.characters.Insert(charIndex, charRef);
                        }
                    }
                }
            }
        }
        return info;
    }
}
[HarmonyPatch(typeof(Gameplay), "OnCharacterReveal")]
public static class w_AnyRevealPatch
{
    public static ETriggerPhase AnyReveal = (ETriggerPhase)1121218523;
    public static ETriggerPhase SelfReveal = (ETriggerPhase)1951261853; // Used for Pick characters
    [HarmonyPrefix]
    public static bool CharacterRevealPrefix(Character obj)
    {
        // MelonLogger.Msg("Revealing character...");
        obj.Act(SelfReveal);
        foreach (Character character in Gameplay.CurrentCharacters)
        {
            //MelonLogger.Msg("Calling on the Ritualist");
            character.Act(AnyReveal);
        }
        return true;
    }

}
//THIS PATCH IS STUPID STUPID STUPID WHY DOES SOURCEREF ONLY SERVE TO LOG CRAP
[HarmonyPatch(typeof(Gameplay), nameof(Gameplay.LoadCharacters))]
    public static class forcingMyHand
    {
        [HarmonyPrefix]
     public static void resetStatusChecker(Gameplay __instance)
        {
            MelonLogger.Msg("Begging it works");
            Demon_Bluff_Mods.Main.StupidPairingSolution.characterAndStatusesPairs.Clear();
        }

    }



[HarmonyPatch(typeof(CharacterStatuses), "AddStatus")]
public static class addStatusPatch
{
    [HarmonyPrefix]
    public static void addedStatus(CharacterStatuses __instance,ECharacterStatus newStatus, Character sourceRef, Character targetRef = null, bool messedByEvil = false)
    {
        if (sourceRef != null)
        {
            Demon_Bluff_Mods.Main.StupidPairingSolution.AddToPairs(__instance.refChar, newStatus, sourceRef);
        }
        else
        {
            Demon_Bluff_Mods.Main.StupidPairingSolution.AddToPairs(__instance.refChar, newStatus, __instance.refChar);
        }
    }

}



