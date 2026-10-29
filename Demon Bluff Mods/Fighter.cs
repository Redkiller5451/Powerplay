using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demon_Bluff_Mods
{
    public class Fighter : Role
    {
        public CharacterData[] allDatas = Il2CppSystem.Array.Empty<CharacterData>();
        public Fighter() : base(ClassInjector.DerivedConstructorPointer<Fighter>())
        {
            ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
        }
        public Fighter(System.IntPtr ptr) : base(ptr)
        {

        }
        public override void Act(ETriggerPhase trigger, Character charRef)
        {

            if (trigger == ETriggerPhase.Day)
            {
                
                UnityEngine.Debug.Log(string.Format("Saboteur at {0} acting.", charRef.id));
                Character pickedCharacter = new Character();
                Il2CppSystem.Collections.Generic.List<Character> viableCharacters = new Il2CppSystem.Collections.Generic.List<Character>();
                viableCharacters = Characters.Instance.FilterCharacterType(Gameplay.CurrentCharacters, ECharacterType.Villager);
                viableCharacters = Characters.Instance.FilterAlignmentCharacters(viableCharacters, EAlignment.Good);
                viableCharacters = Characters.Instance.FilterCharacterMissingStatus(viableCharacters, ECharacterStatus.Corrupted);
                UnityEngine.Debug.Log(string.Format("Found {0} available Fighter targets", viableCharacters.Count));

                if (viableCharacters.Count == 0) return;

                Il2CppSystem.Collections.Generic.List<Character> myTargets = new Il2CppSystem.Collections.Generic.List<Character>();
                int savedDistance = 0;
                int curDistance = 0;
                bool distGreater = false;
                foreach (Character character in viableCharacters)
                {
                    curDistance = GetDistanceBetweenCharacters(charRef, character, Gameplay.CurrentCharacters.Count);
                    distGreater = (savedDistance < curDistance);
                    UnityEngine.Debug.Log(string.Format("Checking distance from Fighter to #{0}, result is {1}. Saved distance is {2}. Current distance greater? {3}", character.id, curDistance, savedDistance, distGreater.ToString()));
                    if (savedDistance < curDistance)
                    {
                        myTargets.Clear();
                        savedDistance = curDistance;
                        myTargets.Add(character);
                        UnityEngine.Debug.Log(string.Format("Current distance is greater. New saved distance is {0}.", savedDistance));
                    }
                }
                pickedCharacter = myTargets[UnityEngine.Random.RandomRangeInt(0, myTargets.Count)];
                UnityEngine.Debug.Log(string.Format("Attempting to kill #{0}.", pickedCharacter.id));
                if (charRef.statuses.Contains(ECharacterStatus.Corrupted))
                {
                    Il2CppSystem.Collections.Generic.List<Character> list = new Il2CppSystem.Collections.Generic.List<Character>();
                    list.Add(pickedCharacter);
                    onActed?.Invoke(new ActedInfo($"I lost against #{pickedCharacter.id}", list));
                    return;
                }
                if (pickedCharacter.GetCharacterType() == ECharacterType.Minion)
                {
                    Il2CppSystem.Collections.Generic.List<Character> list = new Il2CppSystem.Collections.Generic.List<Character>();
                    list.Add(pickedCharacter);
                    onActed?.Invoke(new ActedInfo($"I won against #{pickedCharacter.id}", list));
                    pickedCharacter.KillByDemon(charRef);

                }
                else
                {
                    Il2CppSystem.Collections.Generic.List<Character> list = new Il2CppSystem.Collections.Generic.List<Character>();
                    list.Add(pickedCharacter);
                    onActed?.Invoke(new ActedInfo($"I lost against #{pickedCharacter.id}", list));
                }

            }
        }
        public override ActedInfo GetInfo(Character charRef)
        {
            return new ActedInfo("");
        }
        public override ActedInfo GetBluffInfo(Character charRef)
        {
            return new ActedInfo("");
        }
        public override void BluffAct(ETriggerPhase trigger, Character charRef)
        {
            if (trigger == ETriggerPhase.Day)
            {

                UnityEngine.Debug.Log(string.Format("Saboteur at {0} acting.", charRef.id));
                Character pickedCharacter = new Character();
                Il2CppSystem.Collections.Generic.List<Character> viableCharacters = new Il2CppSystem.Collections.Generic.List<Character>();
                viableCharacters = Characters.Instance.FilterCharacterType(Gameplay.CurrentCharacters, ECharacterType.Villager);
                viableCharacters = Characters.Instance.FilterAlignmentCharacters(viableCharacters, EAlignment.Good);
                viableCharacters = Characters.Instance.FilterCharacterMissingStatus(viableCharacters, ECharacterStatus.Corrupted);
                UnityEngine.Debug.Log(string.Format("Found {0} available Fighter targets", viableCharacters.Count));

                if (viableCharacters.Count == 0) return;

                Il2CppSystem.Collections.Generic.List<Character> myTargets = new Il2CppSystem.Collections.Generic.List<Character>();
                int savedDistance = 0;
                int curDistance = 0;
                bool distGreater = false;
                foreach (Character character in viableCharacters)
                {
                    curDistance = GetDistanceBetweenCharacters(charRef, character, Gameplay.CurrentCharacters.Count);
                    distGreater = (savedDistance < curDistance);
                    UnityEngine.Debug.Log(string.Format("Checking distance from Fighter to #{0}, result is {1}. Saved distance is {2}. Current distance greater? {3}", character.id, curDistance, savedDistance, distGreater.ToString()));
                    if (savedDistance < curDistance)
                    {
                        myTargets.Clear();
                        savedDistance = curDistance;
                        myTargets.Add(character);
                        UnityEngine.Debug.Log(string.Format("Current distance is greater. New saved distance is {0}.", savedDistance));
                    }
                }
                pickedCharacter = myTargets[UnityEngine.Random.RandomRangeInt(0, myTargets.Count)];
                UnityEngine.Debug.Log(string.Format("Attempting to kill #{0}.", pickedCharacter.id));
                    Il2CppSystem.Collections.Generic.List<Character> list = new Il2CppSystem.Collections.Generic.List<Character>();
                    list.Add(pickedCharacter);
                    onActed?.Invoke(new ActedInfo($"I lost against #{pickedCharacter.id}", list));
                   
                }
            }
        public string ConjourInfo()
        {
            return "";
        }

        public override CharacterData GetBluffIfAble(Character charRef)
        {
            int diceRoll = Calculator.RollDice(10);
            CharacterData bluff = Characters.Instance.GetRandomUniqueBluff();

            //List<CharacterData> notInPlayCh = Gameplay.Instance.GetScriptCharacters();
            //notInPlayCh = Characters.Instance.FilterAlignmentCharacters(notInPlayCh, EAlignment.Good);
            //notInPlayCh = Characters.Instance.FilterBluffableCharacters(notInPlayCh);
            //return notInPlayCh[UnityEngine.Random.Range(0, notInPlayCh.Count - 1)];

            if (diceRoll < 5)
            {
                // 100% Double Claim
                bluff = Characters.Instance.GetRandomDuplicateBluff();
            }
            else
            {
                // Become a new character
                bluff = Characters.Instance.GetRandomUniqueBluff();
                Gameplay.Instance.AddScriptCharacterIfAble(bluff.type, bluff);
            }
            return bluff;
        }
        public int GetDistanceBetweenCharacters(Character char1, Character char2, int totalCharCount)
        {
            int tempDist = char1.id - char2.id;
            if (tempDist < 0)
            {
                tempDist = tempDist + totalCharCount;
            }
            int tempDist2 = char2.id - char1.id;
            if (tempDist2 < 0)
            {
                tempDist2 = tempDist2 + totalCharCount;
            }
            if (tempDist > tempDist2)
            {
                return tempDist2;
            }
            return tempDist;
        }
    }
}
