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
 * This is WAR's acolyte! Also HOLY CRAP HOW DID I MAKE THIS HAPPEN????
 */
public class Berserker : Role
{
    public Berserker() : base(ClassInjector.DerivedConstructorPointer<Berserker>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Berserker(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            Gameplay gameplay = Gameplay.Instance;
            Characters instance = Characters.Instance;
            Il2CppSystem.Collections.Generic.List<Character> list1 = (Gameplay.CurrentCharacters);
            list1 = Characters.Instance.FilterRealCharacterType(list1, ECharacterType.Minion);
            list1 = Characters.Instance.FilterAliveCharacters(list1);
            foreach (Character character in list1)
            {
                character.KillByDemon(charRef);
                character.statuses.AddStatus(Kills.bersKill,charRef);
            }
            bool doesTriggerWar = UnityEngine.Random.RandomRangeInt(Main.amountOfUsagesBerserker, 11)>8;
            if (doesTriggerWar)
            {
                SharedMethods sharedmethods = new SharedMethods();
                onActed?.Invoke(new ActedInfo("I HAVE TRANSFORMED INTO <color=#880808>WAR, HORSEMAN OF THE APOCALYPSE</color>!\nCRY \"HAVOC\" AND LET SLIP THE DOGS OF WAR!"));
                AscensionsData advancedAscension = ProjectContext.Instance.gameData.advancedAscension;
                addDemon(advancedAscension, Main.warData, "Baa_Difficult", "War_1", Main.warScriptData, Main.amountOfUsagesBerserker + 15);
                foreach (CustomScriptData scriptData in advancedAscension.possibleScriptsData)
                {
                    if (scriptData.scriptInfo.startingOutsiders.Contains(sharedmethods.GetCharDataViaID("Berserker_POW"))){
                        scriptData.scriptInfo.startingOutsiders.Remove(sharedmethods.GetCharDataViaID("Berserker_POW"));
                    }
                }
                }
            else
            {
                Main.amountOfUsagesBerserker += 1;
                onActed?.Invoke(new ActedInfo("You are toying with a dangerous weapon here, Executioner..."));
            }
            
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

