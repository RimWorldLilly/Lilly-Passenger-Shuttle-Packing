using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.PassengerShuttlePacking
{
    public sealed class PassengerShuttlePackingMod : Mod
    {
        public PassengerShuttlePackingMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("lilly.passengershuttlepacking");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
