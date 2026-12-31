using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demon_Bluff_Mods
{
    [RegisterTypeInIl2Cpp]
    public class Trickster : Role
    {
        public Trickster() : base(ClassInjector.DerivedConstructorPointer<Trickster>())
        {
            ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
            action1 = new System.Action(CharacterPicked);
            action2 = new System.Action(StopPick);
            action3 = new System.Action(CharacterPickedDrunk);
        }
        public Trickster(System.IntPtr ptr) : base(ptr)
        {
            action1 = new System.Action(CharacterPicked);
            action2 = new System.Action(StopPick);
            action3 = new System.Action(CharacterPickedDrunk);
        }
        public override string Description
        {
            get
            {
                return "Killing";
            }
        }
        private Il2CppSystem.Action action1;
        private Il2CppSystem.Action action2;
        private Il2CppSystem.Action action3;
        public override void Act(ETriggerPhase trigger, Character charRef)
        {
            if (trigger != ETriggerPhase.Day) return;
            CharacterPicker.Instance.StartPickCharacters(1, charRef);
            CharacterPicker.OnCharactersPicked += action1;
            CharacterPicker.OnStopPick += action2;
        }
        private void StopPick()
        {
            CharacterPicker.OnCharactersPicked -= action1;
            CharacterPicker.OnCharactersPicked -= action3;
            CharacterPicker.OnStopPick -= action2;

        }

        private void CharacterPicked()
        {
            CharacterPicker.OnCharactersPicked -= action1;
            CharacterPicker.OnStopPick -= action2;
            List<Character> outsiders = new List<Character>();
            List<int> ids = new List<int>();
            foreach (Character c in CharacterPicker.PickedCharacters)
            {
                ids.Add(c.id);
                outsiders.Add(c);
            }
            List<ESubType> outtypes = new List<ESubType>()
            {
                ESubType.Outcast_Killing,
                ESubType.Town_Killing,
                ESubType.Minion_Killing,
                ESubType.Demon_Killing,
            };
            if (outtypes.Contains(SubTypes.GetESubType(outsiders[0].dataRef)))
            {
                outsiders[0].KillByDemon(charRef);
                charRef.KillByDemon(outsiders[0]);
                onActed?.Invoke(new ActedInfo(ConjureInfo(outsiders[0], true)));
            }
            else
            {
                onActed?.Invoke(new ActedInfo(ConjureInfo(outsiders[0], false)));
            }
        }

        public override void BluffAct(ETriggerPhase trigger, Character charRef)
        {
            if (trigger != ETriggerPhase.Day) return;
            CharacterPicker.Instance.StartPickCharacters(1, charRef);
            CharacterPicker.OnCharactersPicked += action3;
            CharacterPicker.OnStopPick += action2;
        }
        private void CharacterPickedDrunk()
        {
            CharacterPicker.OnCharactersPicked -= action3;
            CharacterPicker.OnStopPick -= action2;
            List<Character> outsiders = new List<Character>();
            List<int> ids = new List<int>();
            foreach (Character c in CharacterPicker.PickedCharacters)
            {
                ids.Add(c.id);
                outsiders.Add(c);
            }
            List<ESubType> outtypes = new List<ESubType>()
            {
                ESubType.Outcast_Killing,
                ESubType.Town_Killing,
                ESubType.Minion_Killing,
                ESubType.Demon_Killing,
            };
            if (!outtypes.Contains(SubTypes.GetESubType(outsiders[0].dataRef)))
            {
                outsiders[0].KillByDemon(charRef);
                charRef.KillByDemon(outsiders[0]);
                onActed?.Invoke(new ActedInfo(ConjureInfo(outsiders[0], true)));
            }
            else
            {
                onActed?.Invoke(new ActedInfo(ConjureInfo(outsiders[0], false)));
            }

        }
        public string ConjureInfo(Character charRef, bool didKill)
        {
            if (didKill)
            {
                return $"I gave my life to stop #{charRef.id}";
            }
            else
                return $"I couldn't kill #{charRef.id}";
        }
    }
}
