using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demon_Bluff_Mods
{

    /**
     * ADD STATUS FORCED MY HAND
     */
    public class StupidPairingSolution
    {
        public List<CharacterAndStatusesPair> characterAndStatusesPairs = new List<CharacterAndStatusesPair>();
        public StupidPairingSolution()
        {
            characterAndStatusesPairs = new List<CharacterAndStatusesPair>();
        }

        public void AddToPairs(Character target, ECharacterStatus status, Character sourceRef)
        {
            if(sourceRef == null)
            {
                MelonLogger.Msg("Got Status: " + status.ToString() + " Target: " + target.id);
                characterAndStatusesPairs.Add(new CharacterAndStatusesPair(target, new SourceAndStatusPair(target, status)));

            }
            else
            {
                MelonLogger.Msg("Got Status: " + status.ToString() + " Target: " + target.id + " Source: " + sourceRef.id);
                characterAndStatusesPairs.Add(new CharacterAndStatusesPair(target, new SourceAndStatusPair(sourceRef, status)));
            }
                
        }
        public Character GetSourceRandom(Character target)
        {
            List<SourceAndStatusPair> characterAndStatusesPairsForChar = new List<SourceAndStatusPair>();
            SharedMethods s = new SharedMethods();
            foreach (CharacterAndStatusesPair pair1 in characterAndStatusesPairs)
            {
                if(pair1.SourceCharacter == target && !s.isNotStatus(pair1.SourceAndStatuses.CharacterStatus))
                {
                    characterAndStatusesPairsForChar.Add(pair1.SourceAndStatuses);
                }
            }
            return characterAndStatusesPairsForChar[UnityEngine.Random.RandomRangeInt(0, characterAndStatusesPairsForChar.Count)].SourceCharacter;
        }

    }

    public class CharacterAndStatusesPair
    {
        public Character SourceCharacter { get; set; }
        public SourceAndStatusPair SourceAndStatuses { get; set; }

        public CharacterAndStatusesPair(Character character, SourceAndStatusPair sources) { 
            SourceCharacter = character; SourceAndStatuses = sources; }
    }
    public class SourceAndStatusPair
    {
        public Character SourceCharacter { get; set; }
        public ECharacterStatus CharacterStatus { get; set; }

        public SourceAndStatusPair(Character sourceCharacter, ECharacterStatus characterStatus) { 
            this.SourceCharacter = sourceCharacter; this.CharacterStatus = characterStatus; }


    }
}
