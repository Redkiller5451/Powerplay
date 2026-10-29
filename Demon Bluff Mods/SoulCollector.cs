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
public class SoulCollector : Role
{
    public SoulCollector() : base(ClassInjector.DerivedConstructorPointer<SoulCollector>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public SoulCollector(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            Gameplay gameplay = Gameplay.Instance;
            Characters instance = Characters.Instance;
            Health health = PlayerController.PlayerInfo.health;
            
            bool doesTriggerFamine = UnityEngine.Random.RandomRangeInt(Main.amountOfUsagesFarmer, 11) > 8;
            if (doesTriggerFamine)
            {
                SharedMethods sharedmethods = new SharedMethods();
                onActed?.Invoke(new ActedInfo("I HAVE TRANSFORMED INTO <color=#880808>DEATH, DESTROYER OF WORLDS AND HORSEMAN OF THE APOCALYPSE</color>!"));
                AscensionsData advancedAscension = ProjectContext.Instance.gameData.advancedAscension;
                addDemon(advancedAscension, Main.death, "Baa_Difficult", "Death_1", Main.deathScriptData, Main.amountOfUsagesSC + 15);
                foreach (CustomScriptData scriptData in advancedAscension.possibleScriptsData)
                {
                    if (scriptData.scriptInfo.startingOutsiders.Contains(sharedmethods.GetCharDataViaID("SoulCollector_POW")))
                    {
                        scriptData.scriptInfo.startingOutsiders.Remove(sharedmethods.GetCharDataViaID("SoulCollector_POW"));
                    }
                }
                Main.amountOfUsagesSC = 0;
            }
            else
            {
                Main.amountOfUsagesSC += 1;
                onActed?.Invoke(new ActedInfo("The souls are getting angrier Executioner..."));
            }
            ShowGameMessage("<color=green>The Village is Safe!!</color>\n\nThe Soul Collector reaped their souls!", charRef);

            GameObject winCon = GameObject.Find("Game/Gameplay/Content/WinConditions");
            WinConditions winConditions = winCon.GetComponent<WinConditions>();
            winConditions.Win();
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
    public static void ShowGameMessage(string message, Character ch)
    {
        HintInfo info = new HintInfo();
        info.text = message;
        UIEvents.OnShowHint.Invoke(info, ch.hintPivot);
    }
}