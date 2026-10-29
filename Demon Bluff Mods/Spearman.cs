using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demon_Bluff_Mods;
[RegisterTypeInIl2Cpp]
public class Spearman : Role
{
    public Spearman() : base(ClassInjector.DerivedConstructorPointer<Spearman>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Spearman(System.IntPtr ptr) : base(ptr)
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
        Il2CppSystem.Collections.Generic.List<Character> list1 = GetNeighbors(charRef);
        list1 = Characters.Instance.FilterAliveCharacters(list1);
        list1 = Characters.Instance.FilterCharacterHasGameplayStatus(list1);
        if (list1.Count == 0 || Main.StupidPairingSolution.characterAndStatusesPairs.Count == 0)
        {
            return new ActedInfo("My neighbors have no statuses I can defend.");
        }
        else
        {
            Character randomChar = list1[UnityEngine.Random.Range(0, list1.Count)];
            Character afflicter = Main.StupidPairingSolution.GetSourceRandom(randomChar);
            afflicter.KillByDemon(charRef);
            return new ActedInfo($"I killed #{afflicter.id}");
        }
    }
   
    public override ActedInfo GetBluffInfo(Character charRef)
    {
        Il2CppSystem.Collections.Generic.List<Character> list1 = (Gameplay.CurrentCharacters);
        list1 = Characters.Instance.FilterAliveCharacters(list1);
        list1 = Characters.Instance.FilterAlignmentCharacters(list1,EAlignment.Good);
        Character randomChar = list1[UnityEngine.Random.Range(0, list1.Count)];
        randomChar.KillByDemon(charRef);
        return new ActedInfo($"I killed #{randomChar.id}");
    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            if (charRef.statuses.Contains(ECharacterStatus.Corrupted))
            {
                onActed?.Invoke(GetBluffInfo(charRef));
            }
            else
            {
                onActed?.Invoke(GetInfo(charRef));
            }

        }
    }
    public override void BluffAct(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Day)
        {
            this.onActed.Invoke(this.GetBluffInfo(charRef));

        }
    }
    public Il2CppSystem.Collections.Generic.List<Character> GetNeighbors(Character charRef)
    {
        Il2CppSystem.Collections.Generic.List<Character> myList = CharactersHelper.GetSortedListWithCharacterFirst(Gameplay.CurrentCharacters, charRef);
        Il2CppSystem.Collections.Generic.List<Character> disguisedCharacters = new Il2CppSystem.Collections.Generic.List<Character>();

        myList.RemoveAt(0);
        disguisedCharacters.Add(myList[0]);
        disguisedCharacters.Add(myList[myList.Count-1]);
        return disguisedCharacters;
    }

}