using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using MelonLoader;
using System;
using System.ComponentModel.Design;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


namespace Demon_Bluff_Mods;
[RegisterTypeInIl2Cpp]
public class Kitsune : Demon
{
    Il2CppSystem.Collections.Generic.List<Character> alreadyFlawed = new();
    public Kitsune() : base(ClassInjector.DerivedConstructorPointer<Kitsune>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Kitsune(System.IntPtr ptr) : base(ptr)
    {

    }
    public override string Description
    {
        get
        {
            return "This is a cool role!";
        }
    }
    public override ActedInfo GetInfo(Character charRef)
    {
        ActedInfo actedInfo = new ActedInfo("I have declared a Tribunal!", null);
        return actedInfo;
    }
    public override ActedInfo GetBluffInfo(Character charRef)
    {
        ActedInfo actedInfo = new ActedInfo("I am corrupted", null);
        return actedInfo;
    }
    public override Il2CppSystem.Collections.Generic.List<SpecialRule> GetRules()
    {
        Il2CppSystem.Collections.Generic.List<SpecialRule> sr = new Il2CppSystem.Collections.Generic.List<SpecialRule>();
        sr.Add(new NightModeRule(2));
        return sr;
    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.AfterRoundStart)
        {
            MelonLogger.Msg("Kitsune triggered");
                FlawedSelf(charRef);
                Il2CppSystem.Collections.Generic.List<Character> list1 = (Gameplay.CurrentCharacters);
                list1 = Characters.Instance.FilterRealAlignmentCharacters(list1, EAlignment.Good);
                Character random = list1[UnityEngine.Random.Range(0, list1.Count)];
                FlawedPortrait(random);
                ChanceToCorrupt(random, charRef);
                random.statuses.AddStatus(ECharacterStatus.MessedUpByEvil, charRef);
                alreadyFlawed.Add(random);
            
        }

        //CODE STEALING: credit to TheCaldo
        if (trigger == ETriggerPhase.Night)
        {
            Il2CppSystem.Collections.Generic.List<Character> list1 = (Gameplay.CurrentCharacters);
            list1 = Characters.Instance.FilterRealAlignmentCharacters(list1, EAlignment.Good);
            list1 = Characters.Instance.FilterHiddenCharacters(list1);
            foreach (Character character in alreadyFlawed)
            {
                list1.Remove(character);
            }
            Character random = list1[UnityEngine.Random.Range(0, list1.Count)];
            FlawedPortrait(random);
            ChanceToCorrupt(random, charRef);
            random.statuses.AddStatus(ECharacterStatus.MessedUpByEvil, charRef);
            random.statuses.AddStatus(Flawed.Flaw, charRef);
            alreadyFlawed.Add(random);
        }
    }
    public void ChanceToCorrupt(Character __instance, Character charRef)
    {
        int rando = UnityEngine.Random.Range(0, 99);
        if(rando < 50)
        {
            __instance.statuses.AddStatus(ECharacterStatus.Corrupted, charRef);
        }
    }
    public void FlawedSelf(Character __instance)
    {
        GameObject content = GameObject.Find("Game/Gameplay/Content");
        NightPhase nightPhase = content.GetComponent<NightPhase>();
        CharacterData resetData = __instance.bluff;

        // CRITICAL FIX: Clone the object via Unity's Instantiate so you don't corrupt the global game data pool
        CharacterData cd = new();


        // Copy over the roles and states cleanly to the runtime clone
        // Mutate the clone's text properties securely
        cd.role = resetData.role;
        cd.name = wrongName(resetData.name);
        cd.characterName = cd.name;
        cd.description = resetData.description;
        cd.flavorText = resetData.flavorText;
        cd.hints = resetData.hints;
        cd.ifLies = resetData.ifLies;
        cd.notes = resetData.notes;
        cd.picking = resetData.picking;
        cd.startingAlignment = resetData.startingAlignment;
        cd.type = resetData.type;
        cd.abilityUsage = resetData.abilityUsage;
        cd.bluffable = resetData.bluffable;
        cd.characterId = resetData.characterId;
        cd.artBgColor = resetData.artBgColor;
        cd.cardBgColor = resetData.cardBgColor;
        cd.cardBorderColor = resetData.cardBorderColor;
        cd.color = resetData.color;
        nightPhase.nightCharactersOrder.Add(cd);
        cd.additionalFlavorTexts = new Il2CppStringArray(1);
        cd.additionalFlavorTexts[0] = cd.flavorText;
        cd.gender = resetData.gender;
        if (resetData.art_cute != null)
        {
            cd.art_cute = resetData.art_cute;
        }
        // Re-initialize the active entity with your safe runtime clone data
        __instance.GiveBluff(cd);
        __instance.RevealBluff();
        __instance.RefreshCharacter();

    }
    public void FlawedPortrait(Character __instance)
    {
        GameObject content = GameObject.Find("Game/Gameplay/Content");
        NightPhase nightPhase = content.GetComponent<NightPhase>();
        CharacterData resetData = __instance.dataRef;

        // CRITICAL FIX: Clone the object via Unity's Instantiate so you don't corrupt the global game data pool
        CharacterData cd = new();


        // Copy over the roles and states cleanly to the runtime clone
        // Mutate the clone's text properties securely
        cd.role = resetData.role;
        cd.name = wrongName(resetData.name);
        cd.characterName = cd.name;
        cd.description = resetData.description;
        cd.flavorText = resetData.flavorText;
        cd.hints = resetData.hints;
        cd.ifLies = resetData.ifLies;
        cd.notes = resetData.notes;
        cd.picking = resetData.picking;
        cd.startingAlignment = resetData.startingAlignment;
        cd.type = resetData.type;
        cd.abilityUsage = resetData.abilityUsage;
        cd.bluffable = resetData.bluffable;
        cd.characterId = resetData.characterId;
        cd.artBgColor = resetData.artBgColor;
        cd.cardBgColor = resetData.cardBgColor;
        cd.cardBorderColor = resetData.cardBorderColor;
        cd.color = resetData.color;
        nightPhase.nightCharactersOrder.Add(cd);
        cd.additionalFlavorTexts = new Il2CppStringArray(1);
        cd.additionalFlavorTexts[0] = cd.flavorText;
        cd.gender = resetData.gender;
        if (resetData.art_cute != null)
        {
            cd.art_cute = resetData.art_cute;
        }
        // Re-initialize the active entity with your safe runtime clone data
        __instance.GiveBluff(cd);
        __instance.RevealBluff();
        __instance.RefreshCharacter();

    }
    public static string wrongName(string desc)
    {
        char[] allChars = desc.ToCharArray();
        Il2CppSystem.Collections.Generic.List<string> words = new Il2CppSystem.Collections.Generic.List<string>();
        foreach (char c in allChars)
        {
            words.Add(c.ToString());
        }
        int firstRandoNum = UnityEngine.Random.Range(1, words.Count);
        int secondRandoNum = Calculator.RemoveNumberAndGetRandomNumberFromList(firstRandoNum, 1, words.Count);

        string temp = words[firstRandoNum];

        do
        {
            secondRandoNum = Calculator.RemoveNumberAndGetRandomNumberFromList(firstRandoNum, 1, words.Count);
        } while (temp == words[secondRandoNum]);
        words[firstRandoNum] = words[secondRandoNum];
        words[secondRandoNum] = temp;
        string newString = "";
        foreach (string word in words)
        {
            newString += word;
        }
        return newString;
    }
}