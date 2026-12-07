using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace TakeoffMusicReplay
{
    [BepInPlugin(Id, "Takeoff Music Replay", "1.0.0")]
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
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var result = new List<CodeInstruction>(instructions);
                var original = AccessTools.Method(typeof(MusicManager), "CrossFadeMusic",
                    new[] { typeof(AudioClip), typeof(float), typeof(float), typeof(bool), typeof(bool), typeof(bool), typeof(float) });
                var replacement = AccessTools.Method(typeof(TakeoffPatch), nameof(PlayTakeoffMusic));
                var matches = 0;
                foreach (var instruction in result)
                {
                    if (!instruction.Calls(original)) continue;
                    // Preserve the original instruction's labels and exception boundaries.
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
                bool replacePlaying, float priority)
            {
                manager.CrossFadeMusic(clip, fadeOutTime, fadeInTime, repeat, true, replacePlaying, priority);
            }
        }
    }
}
