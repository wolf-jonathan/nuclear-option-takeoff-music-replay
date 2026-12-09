using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace TakeoffMusicReplay
{
    [BepInPlugin(Id, "Takeoff Music Replay", "1.0.1")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "jwolf.nuclearoption.takeoffmusicreplay";
        private Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(Id);
            try
            {
                harmony.PatchAll(typeof(Plugin).Assembly);
                Logger.LogInfo("Takeoff music replay enabled.");
            }
            catch (Exception exception)
            {
                harmony.UnpatchSelf();
                Logger.LogError("Could not patch takeoff music; game version may be incompatible. " + exception);
            }
        }

        private void OnDestroy() => harmony?.UnpatchSelf();

        [HarmonyPatch(typeof(Aircraft), "CheckRadarAlt")]
        private static class TakeoffPatch
        {
            // Weak keys tie eligibility to a specific aircraft life without retaining destroyed aircraft.
            private static readonly ConditionalWeakTable<Aircraft, object> usedLives =
                new ConditionalWeakTable<Aircraft, object>();

            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var result = new List<CodeInstruction>(instructions);
                var original = AccessTools.Method(typeof(MusicManager), "CrossFadeMusic",
                    new[] { typeof(AudioClip), typeof(float), typeof(float), typeof(bool), typeof(bool), typeof(bool), typeof(float) });
                var replacement = AccessTools.Method(typeof(TakeoffPatch), nameof(PlayTakeoffMusic));
                var matches = 0;
                for (var index = 0; index < result.Count; index++)
                {
                    var instruction = result[index];
                    if (!instruction.Calls(original)) continue;
                    // Pass this aircraft to the wrapper, preserving branch/exception entry points.
                    var loadAircraft = new CodeInstruction(OpCodes.Ldarg_0);
                    loadAircraft.labels.AddRange(instruction.labels);
                    loadAircraft.blocks.AddRange(instruction.blocks);
                    instruction.labels.Clear();
                    instruction.blocks.Clear();
                    result.Insert(index++, loadAircraft);
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = replacement;
                    matches++;
                }
                if (matches != 1)
                    throw new InvalidOperationException("Expected exactly one takeoff music call; found " + matches);
                return result;
            }

            private static void PlayTakeoffMusic(MusicManager manager, AudioClip clip,
                float fadeOutTime, float fadeInTime, bool repeat, bool allowReplay,
                bool replacePlaying, float priority, Aircraft aircraft)
            {
                if (clip == null || aircraft == null) return;
                if (usedLives.TryGetValue(aircraft, out _)) return;
                usedLives.Add(aircraft, new object());
                manager.CrossFadeMusic(clip, fadeOutTime, fadeInTime, repeat, true, replacePlaying, priority);
            }
        }
    }
}
