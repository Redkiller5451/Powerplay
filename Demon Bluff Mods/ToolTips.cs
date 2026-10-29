using Demon_Bluff_Mods;
using Harmony;
using HarmonyLib;
using Il2Cpp;
using Il2CppSystem;
using Il2CppTMPro;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Demon_Bluff_Mods;
    public class ToolTipPatchClass
    {
        // new tooltips
       
            public string PatchTooltip(string value)
            {
                if (value != null)
                {
                Il2CppSystem.Collections.Generic.List<string> replaceCheckStrings = new();
                Il2CppSystem.Collections.Generic.List<string> replaceReplacements = new();
                Il2CppSystem.Collections.Generic.List<string> replaceReplacementLink = new();
                Il2CppSystem.Collections.Generic.List<string> replaceColour = new();
            replaceCheckStrings.Add("Intoxicated");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Intoxicating");
            replaceReplacements.Add("Key1ing");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Intoxicate");
            replaceReplacements.Add("Intoxicate");
            replaceReplacementLink.Add("Intoxicate");
            replaceColour.Add("56A3FC");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Intoxicated");
            replaceReplacementLink.Add("Intoxicate");
            replaceColour.Add("56A3FC");
            replaceCheckStrings.Add("Key1ing");
            replaceReplacements.Add("Intoxicating");
            replaceReplacementLink.Add("Intoxicate");
            replaceColour.Add("56A3FC");

            replaceCheckStrings.Add("Jinxed");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Jinx");
            replaceReplacements.Add("Jinx");
            replaceReplacementLink.Add("Jinx");
            replaceColour.Add("AA41BF");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Jinxed");
            replaceReplacementLink.Add("Jinx");
            replaceColour.Add("AA41BF");

            replaceCheckStrings.Add("Madness");
            replaceReplacements.Add("Key1ess");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Mad");
            replaceReplacements.Add("Mad");
            replaceReplacementLink.Add("Mad");
            replaceColour.Add("FF8000");
            replaceCheckStrings.Add("Key1ess");
            replaceReplacements.Add("Madness");
            replaceReplacementLink.Add("Mad");
            replaceColour.Add("FF8000");

            replaceCheckStrings.Add("Protected");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Protect");
            replaceReplacements.Add("Protect");
            replaceReplacementLink.Add("Protect");
            replaceColour.Add("69D172");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Protected");
            replaceReplacementLink.Add("Protect");
            replaceColour.Add("69D172");

            replaceCheckStrings.Add("Hexed");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Hex");
            replaceReplacements.Add("Hex");
            replaceReplacementLink.Add("Hex");
            replaceColour.Add("7E3A94");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Hexed");
            replaceReplacementLink.Add("Hex");
            replaceColour.Add("7E3A94");

            replaceCheckStrings.Add("Starved");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Starve");
            replaceReplacements.Add("Starve");
            replaceReplacementLink.Add("Starve");
            replaceColour.Add("C20A0A");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Starved");
            replaceReplacementLink.Add("Starve");
            replaceColour.Add("C20A0A");

            replaceCheckStrings.Add("Blocked");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Block");
            replaceReplacements.Add("Block");
            replaceReplacementLink.Add("Block");
            replaceColour.Add("33327A");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Blocked");
            replaceReplacementLink.Add("Block");
            replaceColour.Add("33327A");

            replaceCheckStrings.Add("Badly Poisoned");
            replaceReplacements.Add("Key1ed");
            replaceReplacementLink.Add("");
            replaceColour.Add("");
            replaceCheckStrings.Add("Badly Poison");
            replaceReplacements.Add("Badly Poison");
            replaceReplacementLink.Add("Badly Poison");
            replaceColour.Add("AA41BF");
            replaceCheckStrings.Add("Key1ed");
            replaceReplacements.Add("Badly Poisoned");
            replaceReplacementLink.Add("Badly Poison");
            replaceColour.Add("AA41BF");

            replaceCheckStrings.Add("Necronomicon");
            replaceReplacements.Add("Necronomicon");
            replaceReplacementLink.Add("Necronomicon");
            replaceColour.Add("DD02E0");

            replaceCheckStrings.Add("Visitor");
            replaceReplacements.Add("Visitor");
            replaceReplacementLink.Add("Visitor");
            replaceColour.Add("9AC45A");

            replaceCheckStrings.Add("Non-Visitor");
            replaceReplacements.Add("Non-Visitor");
            replaceReplacementLink.Add("Non-Visitor");
            replaceColour.Add("C46C5A");

            replaceCheckStrings.Add("Flawed");
            replaceReplacements.Add("Flawed");
            replaceReplacementLink.Add("Flawed");
            replaceColour.Add("9E9882");

            replaceCheckStrings.Add("Weather");
            replaceReplacements.Add("Weather");
            replaceReplacementLink.Add("Weather");
            replaceColour.Add("FF7AE0");

            replaceCheckStrings.Add("Neutral");
            replaceReplacements.Add("Neutral");
            replaceReplacementLink.Add("Neutral");
            replaceColour.Add("8FA7B3");

            replaceCheckStrings.Add("Mafia");
            replaceReplacements.Add("Mafia");
            replaceReplacementLink.Add("Mafia");
            replaceColour.Add("C20051");

            replaceCheckStrings.Add("Covenant");
            replaceReplacements.Add("Covenant");
            replaceReplacementLink.Add("Covenant");
            replaceColour.Add("6B275D");

            replaceCheckStrings.Add("Subtype");
            replaceReplacements.Add("Subtype");
            replaceReplacementLink.Add("Subtype");
            replaceColour.Add("99ff99");





            bool shouldReplaceColour = false;
            bool shouldReplaceLink = false;
            for (int i = 0; i < replaceCheckStrings.Count; i++)
            {
                //MelonLogger.Msg($"Replacing {replaceCheckStrings[i]} with {replaceReplacements[i]}");
                shouldReplaceLink = (replaceReplacementLink[i] != "");
                shouldReplaceColour = (replaceColour[i] != "");
                string replacementValue = "";
                if (shouldReplaceLink) replacementValue = $"<link=\"{replaceReplacementLink[i]}\">";
                if (shouldReplaceColour) replacementValue += $"<color=#{replaceColour[i]}>";
                replacementValue += $"{replaceReplacements[i]}";
                if (shouldReplaceColour) replacementValue += $"</color>";
                if (shouldReplaceLink) replacementValue += $"</link>";
                if (value.Contains(replaceCheckStrings[i]))
                {
                    value = value.Replace(
                            $"{replaceCheckStrings[i]}",
                            $"{replacementValue.ToString()}"
                        );
                }
            }

            return value;
                }
        return "WHOOPS";
            }
        }
        [HarmonyLib.HarmonyPatch(typeof(TextTooltipRecognizer), "GetTooltipInfo")]
        public static class TooltipPatch
        {
            static void Postfix(string linkID, ref TooltipInfo __result)
            {
                if (linkID == "Intoxicate")
                {
                    __result = new TooltipInfo(
                        "Intoxicated characters cannot use their On-Pick abilities.\n Characters without on-pick abilities are unaffected.",
                        "Intoxicated",
                        new Color32(86, 163, 252, 255)
                    );
                }
                if (linkID =="Jinx")
                {
                    __result = new TooltipInfo(
                        "Jinxed characters die when revealed.",
                        "Jinxed",
                        new Color32(170, 65, 191, 255)
                    );
                }
                if (linkID =="Mad")
                {
                    __result = new TooltipInfo(
                        "Mad characters register as an in-play card of a different type. \n For example, a mad Oracle may register as the Minion or the Industrialist, but not as the Mayor.",
                        "Mad",
                        new Color32(255, 128, 0, 255)
                    );
                }
                if (linkID =="Protect")
                {
                    __result = new TooltipInfo(
                        "Protected characters are unable to be executed. They are also unable to be killed by the Demon.",
                        "Protected",
                        new Color32(105, 209, 114, 255)
                    );
                }
                if (linkID == "Hex")
                {
                    __result = new TooltipInfo(
                        "When all alive good cards are hexed, you lose.",
                        "Hexed",
                        new Color32(126, 58, 148, 255)
                    );
                }
                if (linkID == "Starve")
                {
                    __result = new TooltipInfo(
                        "Starved cards die upon the death of Famine. They are always Good.",
                        "Starved",
                        new Color32(194, 10, 10, 255)
                    );
                }
                if (linkID == "Block")
                {
                    __result = new TooltipInfo(
                        "Block prevents interacting with a card.",
                        "Block",
                        new Color32(51, 50, 122, 255)
                    );
                }
                if (linkID == "Badly Poison")
                {
                    __result = new TooltipInfo(
                        "Badly Poisoned cards, when they are killed, will kill another Good card.",
                        "Badly Poisoned",
                        new Color32(170, 65, 191, 255)
                    );
                }
                if (linkID =="Necronomicon")
                {
                    __result = new TooltipInfo(
                        "The Necronomicon is wielded by a Covenant Follower.\n That Follower can kill every night.",
                        "Necronomicon",
                        new Color32(221, 2, 224, 255)
                    );
                }
                 if (linkID == "Flawed")
                {
                    __result = new TooltipInfo(
                     "Flawed disguises have something wrong with the card. For example: an incorrect name or card art.",
                    "Flawed",
                new Color32(158, 152, 130, 255)
                    );
                }
        if (linkID == "Visitor")
        {
            __result = new TooltipInfo(
             "Visitors are on-pick cards. They are affected by On-Visit abilities.",
            "Visitor",
        new Color32(154, 196, 90, 255)
            );
        }
        if (linkID == "Non-Visitor")
        {
            __result = new TooltipInfo(
             "Non-Visitors are unaffected by On-Visit abilities.",
            "Non-Visitor",
        new Color32(196, 108, 90,255)
            );
        }
        if (linkID =="Weather")
                {
                    __result = new TooltipInfo(
                        "Weather have global effects. They turn into a Minion afterwards.",
                        "Weather",
                        new Color32(255, 122, 224, 255)
                    );
                }
                if (linkID =="Neutral")
                {
                    __result = new TooltipInfo(
                        "Neutral characters have a 50% chance of becoming Good on Start and a 50% chance of becoming Evil on Start.",
                        "Neutral",
                        new Color32(143, 167, 179, 255)
                    );
                }
                if (linkID =="Mafia")
                {
                    __result = new TooltipInfo(
                        "Mafia Members register as Minions to the Oracle. They are also hidden from deckview. There can never be a Minion and Mafia together.",
                        "Mafia",
                        new Color32(194, 0, 81, 255)
                    );
                }
                if (linkID =="Covenant")
                {
                    __result = new TooltipInfo(
                        "Covenant Followers can wield the Necronomicon. They register as Minions. There can never be a Minion and Covenant together.",
                        "Covenant",
                        new Color32(107, 39, 93, 255)
                    );
                }
		if (linkID == "Subtype")
		{
			__result = new TooltipInfo(
				"A Subtype are specific kinds of cards within a Type. \nFor example: the Oracle is a Villager, and there subtype is Town Investigative.",
				"Subtype",
				new Color32(40, 87, 85, 255)
			);
		}

	}
}
       
