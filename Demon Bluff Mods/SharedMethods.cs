using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Demon_Bluff_Mods
{
    public class SharedMethods
    {
        public CharacterData GetCharDataViaID(string id)
        {
            CharacterData[] allDatas = Il2CppSystem.Array.Empty<CharacterData>();
            var loadedCharList = Resources.FindObjectsOfTypeAll(Il2CppType.Of<CharacterData>());
            if (loadedCharList != null)
            {
                allDatas = new CharacterData[loadedCharList.Length];
                for (int j = 0; j < loadedCharList.Length; j++)
                {
                    allDatas[j] = loadedCharList[j]!.Cast<CharacterData>();

                }
            }
            for (int j = 0; j < allDatas.Length; j++)
            {
                if (allDatas[j].characterId == id)
                {
                    return allDatas[j];
                }
            }
            return null;
        }
        public CharacterData GetBluffDemonIfAble(Character charRef)
        {
            CharacterData bluff = Characters.Instance.GetRandomUniqueVillagerBluff();
            Gameplay.Instance.AddScriptCharacterIfAble(bluff.type, bluff);

            return bluff;
        }
        public CharacterData GetBluffMinionIfAble(Character charRef)
        {
            int diceRoll = Calculator.RollDice(10);

            if (diceRoll < 5)
            {
                // 100% Double Claim
                return Characters.Instance.GetRandomDuplicateBluff();
            }
            else
            {
                // Become a new character
                CharacterData bluff = Characters.Instance.GetRandomUniqueBluff();
                Gameplay.Instance.AddScriptCharacterIfAble(bluff.type, bluff);

                return bluff;
            }
        }
        public Il2CppSystem.Collections.Generic.List<bool> IsAModInstalled()
        {
            //Code taken from Riddles. Developper code originally
            Il2CppSystem.Collections.Generic.List<bool> installedMods = new();
            // current list of mods: Riddles, Wingidon's Expansion Pack, Dupery Bluff
            // Requirements: Latest update after June 15th, 2026 & At least 1 modded character
            Il2CppSystem.Collections.Generic.List<CharacterData> characters = Gameplay.Instance.GetAllAscensionCharacters();
            bool riddles = false;
            bool wingidon = false;
            foreach (CharacterData character in characters)
            {
                {

                    if (character.characterId.EndsWith("_scm")) riddles = true;
                    else if (character.characterId.EndsWith("_WING")) wingidon = true;

                    if (riddles && wingidon)
                    {
                        break;
                    }
                }

            }
            installedMods.Add(wingidon);
            installedMods.Add(riddles);
            return installedMods;
        }
        public bool isNotStatus(ECharacterStatus status)
        {
            Il2CppSystem.Collections.Generic.List<ECharacterStatus> validStatuses = new Il2CppSystem.Collections.Generic.List<ECharacterStatus>();
            validStatuses.Add(ECharacterStatus.Corrupted); validStatuses.Add(ECharacterStatus.Silenced);
            validStatuses.Add(UO.UnknownObstacle); validStatuses.Add(Rbed.roleblocked);
            validStatuses.Add(Mad.mad2); validStatuses.Add(Dreamweaved.Dreamweave);
            validStatuses.Add(Poisoned.poisoned); validStatuses.Add(Jinxed.jinxed);
            validStatuses.Add(Obscured.Obscure); validStatuses.Add(Protected.protect);
            validStatuses.Add(Swapped.swapped); validStatuses.Add(Illusioned.illusioned);
            validStatuses.Add(Starved.starved); validStatuses.Add(Muddling.hiddenStatus);
            validStatuses.Add((ECharacterStatus)873); validStatuses.Add((ECharacterStatus)911);
            validStatuses.Add((ECharacterStatus)878); validStatuses.Add((ECharacterStatus)881);
            validStatuses.Add((ECharacterStatus)879); validStatuses.Add((ECharacterStatus)918919);
            validStatuses.Add((ECharacterStatus)968); validStatuses.Add((ECharacterStatus)1615919151);
            validStatuses.Add((ECharacterStatus)314); validStatuses.Add((ECharacterStatus)313);
            validStatuses.Add((ECharacterStatus)1615919000);

            return !validStatuses.Contains(status) ;
        }
        public Il2CppSystem.Collections.Generic.List<String> EvilStatusGivers()
        {
            Il2CppSystem.Collections.Generic.List<string> list = new Il2CppSystem.Collections.Generic.List<string>();
            list.Add("Poisoner_64796285"); list.Add("WING_Dupery_Idol");
            list.Add("WING_Dupery_Kingpin"); list.Add("WING_Dupery_Poisoner");
            list.Add("Snake Charmer_WING"); list.Add("Mendaverte_WING");
            list.Add("Saboteur_WING");list.Add("Infestation_scm"); 
            list.Add("Lleech_LRZH"); list.Add("Pooka_13445289");
            list.Add("TwinDemon_WING");list.Add("TwinDemonTwin_WING");
            list.Add("TwinDemonTriplet_WING");
            list.Add("Auditor_POW"); list.Add("Pestilence_POW");

            list.Add("Manipulator_POW"); list.Add("Fracture_scm");
            list.Add("Influencer_POW");  list.Add("Guardian_scm");
            list.Add("Slanderer_scm"); list.Add("Accuser_scm");
            list.Add("Baffler_scm"); list.Add("Influencer_POW");
            list.Add("Crazed_POW");list.Add("Fracture_scm"); 

            list.Add("Brewer_POW");
            
            list.Add("VoodooMaster_POW");list.Add("Wraith_LRZH");
            
            list.Add("Medusa_POW");list.Add("Kitsune_POW");
            list.Add("Starspawn_POW");
            
            list.Add("Bootlegger_POW"); list.Add("Dreamweaver_POW");
            
            return list;

        }
        public Il2CppSystem.Collections.Generic.List<String> EvilStatusGiversSpecific(string kindOfStatus)
        {
            Il2CppSystem.Collections.Generic.List<string> list = new Il2CppSystem.Collections.Generic.List<string>();
            if (kindOfStatus == "Corruption")
            {
                list.Add("Poisoner_64796285"); list.Add("WING_Dupery_Idol");
                list.Add("WING_Dupery_Kingpin"); list.Add("WING_Dupery_Poisoner");
                list.Add("Snake Charmer_WING"); list.Add("Mendaverte_WING");
                list.Add("Saboteur_WING"); list.Add("Infestation_scm");
                list.Add("Lleech_LRZH"); list.Add("Pooka_13445289");
                list.Add("TwinDemon_WING"); list.Add("TwinDemonTwin_WING");
                list.Add("TwinDemonTriplet_WING");
                list.Add("Auditor_POW"); list.Add("Pestilence_POW");
                list.Add("Brewer_POW");
            }
            else if (kindOfStatus == "Register")
            {
                list.Add("Manipulator_POW"); list.Add("Fracture_scm");
                list.Add("Influencer_POW"); list.Add("Guardian_scm");
                list.Add("Slanderer_scm"); list.Add("Accuser_scm");
                list.Add("Baffler_scm"); list.Add("Influencer_POW");
                list.Add("Crazed_POW"); list.Add("Fracture_scm");
                list.Add("Brewer_POW");
            }

            else if (kindOfStatus == "Block")
            {
                list.Add("VoodooMaster_POW"); list.Add("Wraith_LRZH");
                list.Add("Bootlegger_POW"); list.Add("Brewer_POW");
                list.Add("Starspawn_POW");
            }
            else
            {
                list.Add("Medusa_POW"); list.Add("Kitsune_POW");
                list.Add("Dreamweaver_POW");
            }
            return list;

        }
    }
}
