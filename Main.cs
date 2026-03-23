using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using System.Reflection;

[assembly: AssemblyTitle("NotTheWolves")]
[assembly: AssemblyCopyright("MonsieurMeh")]
[assembly: AssemblyVersion("1.0.0")]
[assembly: AssemblyFileVersion("1.0.0")]
[assembly: MelonInfo(typeof(NotTheWolves.Main), "NotTheWolves", "1.0.0", "MonsieurMeh", null)]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace NotTheWolves;

internal class Main : MelonMod { }