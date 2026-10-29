using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSoftMasking.Samples;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MelonLoader;
using System;
using UnityEngine;
using static MelonLoader.MelonLaunchOptions;
using static MelonLoader.Modules.MelonModule;

namespace Demon_Bluff_Mods;
[RegisterTypeInIl2Cpp]
public class Illusionist : CovenFollower
{
    int usageOfPhantasm = 1;
    bool resetPhantasm = false;

    public Illusionist() : base(ClassInjector.DerivedConstructorPointer<Illusionist>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
    }
    public Illusionist(System.IntPtr ptr) : base(ptr)
    {

    }
    public override string Description
    {
        get
        {
            return "This is a cool role!";
        }
    }
    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger == ETriggerPhase.Night && IsBookHolder(charRef))
        {
            KillHidden(charRef);
            if (usageOfPhantasm == 1 && UnityEngine.Random.RandomRangeInt(1, 10) > 0)
            {
                usageOfPhantasm--;
                Il2CppSystem.Collections.Generic.List<Character> viableCharacters = Characters.Instance.FilterHiddenCharacters(Gameplay.CurrentCharacters);
                int count = 0;
                foreach (Character character in viableCharacters)
                {
                    if (character != null)
                    {
                        if (character.GetRealAlignment() == EAlignment.Evil)
                        {
                            character.statuses.AddStatus(ECharacterStatus.AppearTruthfull, charRef);
                            character.statuses.AddStatus(Illusioned.illusioned, charRef);
                        }
                        else
                        {
                            character.statuses.AddStatus(ECharacterStatus.AppearLying, charRef);
                            character.statuses.AddStatus(Illusioned.illusioned, charRef);
                        }
                    }
                    count++;
                    if (count == 4)
                        break;
                }
            }
        }
    }
}