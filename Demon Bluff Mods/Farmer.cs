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
 * This is FAMINE's acolyte! Also HOLY CRAP HOW DID I MAKE THIS HAPPEN????
 */
public class Farmer : Role
{
    public Farmer() : base(ClassInjector.DerivedConstructorPointer<Farmer>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Farmer(System.IntPtr ptr) : base(ptr)
    {

    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            Gameplay gameplay = Gameplay.Instance;
            Characters instance = Characters.Instance;
            Health health = PlayerController.PlayerInfo.health;
            health.AddMaxHp(20);
            health.Heal(30);
            bool doesTriggerFamine = UnityEngine.Random.RandomRangeInt(Main.amountOfUsagesFarmer, 11) > 8;
            if (doesTriggerFamine)
            {
                SharedMethods sharedmethods = new SharedMethods();
                onActed?.Invoke(new ActedInfo("I HAVE TRANSFORMED INTO <color=#880808>FAMINE, HORSEMAN OF THE APOCALYPSE</color>!\nA FAMINE SHALL BEGIN!"));
                AscensionsData advancedAscension = ProjectContext.Instance.gameData.advancedAscension;
                addDemon(advancedAscension, Main.famine, "Baa_Difficult", "Famine_1", Main.famineScriptData, Main.amountOfUsagesFarmer + 15);
                foreach (CustomScriptData scriptData in advancedAscension.possibleScriptsData)
                {
                    if (scriptData.scriptInfo.startingOutsiders.Contains(sharedmethods.GetCharDataViaID("Farmer_POW")))
                    {
                        scriptData.scriptInfo.startingOutsiders.Remove(sharedmethods.GetCharDataViaID("Farmer_POW"));
                    }
                }
                Main.amountOfUsagesFarmer = 0;
            }
            else
            {
                Main.amountOfUsagesFarmer += 1;
                onActed?.Invoke(new ActedInfo("The rows of wheat are beginning to look thinner and thinner..."));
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
