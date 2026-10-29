using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using MelonLoader;
using System;
using System.ComponentModel.Design;
using UnityEngine;
using static MelonLoader.MelonLaunchOptions;
using static UnityEngine.GraphicsBuffer;

namespace Demon_Bluff_Mods;
[RegisterTypeInIl2Cpp]

/**
 * This is DEATH's acolyte! Also HOLY CRAP HOW DID I MAKE THIS HAPPEN????
 */
public class Scientist : Role
{
    public Scientist() : base(ClassInjector.DerivedConstructorPointer<Scientist>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Scientist(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            Gameplay gameplay = Gameplay.Instance;
            Characters instance = Characters.Instance;
            Health health = PlayerController.PlayerInfo.health;
            List<string> info = new List<string>();
            bool doesTriggerFamine = UnityEngine.Random.RandomRangeInt(Main.amountOfUsagesFarmer, 11) > 8;
            if (doesTriggerFamine)
            {
                SharedMethods sharedmethods = new SharedMethods();
                info.Add("A PLAGUE CONSUMES ME AS I HAVE TRANSFORMED INTO <color=#880808>PESTILENCE, HORSEMAN OF THE APOCALYPSE</color>!");
                AscensionsData advancedAscension = ProjectContext.Instance.gameData.advancedAscension;
                addDemon(advancedAscension, Main.pestilence, "Baa_Difficult", "Pest_1", Main.pestScriptData, Main.amountOfUsagesScientist + 15);
                foreach (CustomScriptData scriptData in advancedAscension.possibleScriptsData)
                {
                    if (scriptData.scriptInfo.startingOutsiders.Contains(sharedmethods.GetCharDataViaID("Scientist_POW")))
                    {
                        scriptData.scriptInfo.startingOutsiders.Remove(sharedmethods.GetCharDataViaID("Scientist_POW"));
                    }
                }
                Main.amountOfUsagesScientist = 0;
            }
            else
            {
                Main.amountOfUsagesScientist += 1;
                info.Add(("The spread of disease is intensifying"));
            }
            info.Add(Info(charRef));
            foreach(string s in info)
            {
                onActed?.Invoke(new ActedInfo(s));
            }

        }



    }
    private string Info(Character charRef)
    {
        Il2CppSystem.Collections.Generic.List<Character> list1 = (Gameplay.CurrentCharacters);
        List<string> infoString = new List<string>();
        string info = string.Empty;
        foreach (Character character in list1) {
            if (character.statuses.statuses.Contains(ECharacterStatus.AppearLying)
                || character.statuses.statuses.Contains(ECharacterStatus.Corrupted)
                || character.statuses.statuses.Contains((ECharacterStatus)881))
            {
                infoString.Add($"#{character.id}");
            }
        }
        if (infoString.Count == 0)
        {
            return "Noone is lying";
        }
        else
        {
            foreach (string s in infoString)
            {
                info += s;
                if (infoString[^1] != s)
                {
                    info += ",";
                }

            }
            return info;
        }
    }
    public void addDemon(AscensionsData advancedAscension, CharacterData? data, string oldScriptName, string newScriptName, CustomScriptData w_NewScript, int configAmount)
    {
        if (data == null)
        {
            return;
        }
        if (configAmount == 0)
        {
            return;
        }
        foreach (CustomScriptData scriptData in advancedAscension.possibleScriptsData)
        {
            if (scriptData.name == oldScriptName)
            {
                CustomScriptData newScriptData = GameObject.Instantiate(scriptData);
                newScriptData.name = newScriptName;
                ScriptInfo newScript = new ScriptInfo();
                ScriptInfo script = w_NewScript.scriptInfo;
                newScriptData.scriptInfo = newScript;
                newScript.startingTownsfolks = script.startingTownsfolks;
                newScript.startingOutsiders = script.startingOutsiders;
                newScript.startingMinions = script.startingMinions;
                newScript.startingDemons = script.startingDemons;
                newScript.characterCounts = w_NewScript.scriptInfo.characterCounts;
                //newScript.startingDemons = new Il2CppSystem.Collections.Generic.List<CharacterData>();
                //newScript.startingDemons.Add(data);
                var newPSD = advancedAscension.possibleScriptsData.Append(newScriptData);
                if (configAmount != 1)
                {
                    for (int i = 0; i < configAmount - 1; i++)
                    {
                        newPSD = newPSD.Append(newScriptData);
                    }
                }
                advancedAscension.possibleScriptsData = newPSD.ToArray();
                return;
            }
        }
    }
}
