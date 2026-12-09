using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

var wrapper = typeof(TakeoffMusicReplay.Plugin).GetNestedType("TakeoffPatch", BindingFlags.NonPublic)
    .GetMethod("PlayTakeoffMusic", BindingFlags.Static | BindingFlags.NonPublic);
var manager = new MusicManager();
var theme = new UnityEngine.AudioClip();
var aircraft = new Aircraft();
void Takeoff(Aircraft life, UnityEngine.AudioClip clip)
{
    var args = new List<object> { manager, clip, 2f, 0f, false, false, true, 0f };
    if (wrapper.GetParameters().Length == 9) args.Add(life);
    wrapper.Invoke(null, args.ToArray());
}
void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
Takeoff(aircraft, theme);
Check(manager.Calls == 1, "First takeoff must play.");
Takeoff(aircraft, theme); // Landing bounce / second takeoff of the same life.
Check(manager.Calls == 1, "Landing bounce replayed music for the same life.");
Takeoff(new Aircraft(), theme); // Respawn, same frame type and clip.
Check(manager.Calls == 2, "Respawn must replay the same theme.");
var nextLife = new Aircraft();
Takeoff(nextLife, null); // Gear-up trigger supplies no clip.
Check(manager.Calls == 2, "Null clip must not play.");
Takeoff(nextLife, theme);
Check(manager.Calls == 3, "Null clip must not consume the life.");
Check(manager.AllowReplay && manager.ReplacePlaying && !manager.Repeat && manager.FadeOut == 2f,
    "Replay flag or original playback arguments changed.");
var patch = wrapper.DeclaringType;
var transpiler = patch.GetMethod("Transpiler", BindingFlags.NonPublic | BindingFlags.Static);
var original = typeof(MusicManager).GetMethod("CrossFadeMusic");
var call = new HarmonyLib.CodeInstruction(OpCodes.Callvirt) { operand = original };
var rewritten = new List<HarmonyLib.CodeInstruction>((IEnumerable<HarmonyLib.CodeInstruction>)
    transpiler.Invoke(null, new object[] { new[] { call } }));
Check(rewritten.Count == 2 && rewritten[0].opcode == OpCodes.Ldarg_0 &&
    rewritten[1].opcode == OpCodes.Call && Equals(rewritten[1].operand, wrapper),
    "Transpiler must pass the current aircraft to the playback wrapper.");
Console.WriteLine("PASS: first takeoff, landing bounce, same-theme respawn, null clip, playback arguments.");

public class Aircraft { }
public class MusicManager
{
    public int Calls;
    public bool AllowReplay, ReplacePlaying, Repeat;
    public float FadeOut;
    public void CrossFadeMusic(UnityEngine.AudioClip clip, float fadeOut, float fadeIn,
        bool repeat, bool allowReplay, bool replacePlaying, float priority)
    { Calls++; AllowReplay = allowReplay; ReplacePlaying = replacePlaying; Repeat = repeat; FadeOut = fadeOut; }
}
namespace UnityEngine { public class AudioClip { } }
namespace BepInEx
{
    public class BaseUnityPlugin { protected Log Logger = new Log(); }
    public class Log { public void LogInfo(object value) { } public void LogError(object value) { } }
    public class BepInPlugin : Attribute { public BepInPlugin(string id, string name, string version) { } }
}
namespace HarmonyLib
{
    public class Harmony { public Harmony(string id) { } public void PatchAll(Assembly a) { } public void UnpatchSelf() { } }
    public class HarmonyPatch : Attribute { public HarmonyPatch(Type type, string name) { } }
    public class CodeInstruction
    {
        public OpCode opcode; public object operand;
        public List<Label> labels = new List<Label>();
        public List<object> blocks = new List<object>();
        public CodeInstruction(OpCode code) { opcode = code; }
        public bool Calls(MethodInfo method) => Equals(operand, method);
    }
    public static class AccessTools
    {
        public static MethodInfo Method(Type type, string name, Type[] args = null) => args == null
            ? type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance)
            : type.GetMethod(name, args);
    }
}
