using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Lilly.PassengerShuttlePacking
{
    [HarmonyPatch(typeof(Dialog_LoadTransporters), "DoBottomButtons")]
    internal static class DialogLoadTransportersPatch
    {
        private const float VanillaButtonWidth = 160f;
        private const float VanillaButtonHeight = 40f;
        private const float ButtonGap = 6f;
        private const float SidePadding = 8f;

        private static readonly FieldInfo TransportersField =
            AccessTools.Field(typeof(Dialog_LoadTransporters), "transporters");

        private static readonly FieldInfo TransferablesField =
            AccessTools.Field(typeof(Dialog_LoadTransporters), "transferables");

        private static readonly MethodInfo CountToTransferChangedMethod =
            AccessTools.Method(typeof(Dialog_LoadTransporters), "CountToTransferChanged");

        private static void Postfix(Dialog_LoadTransporters __instance, Rect rect)
        {
            if (!IsPassengerShuttleDialog(__instance))
            {
                return;
            }

            float resetRight = rect.width / 2f + VanillaButtonWidth / 2f;
            float acceptLeft = rect.width - VanillaButtonWidth;
            float availableWidth = acceptLeft - resetRight - SidePadding * 2f - ButtonGap;

            // Keep the vanilla Reset and Accept buttons unobstructed if another mod
            // changes the dialog width and leaves insufficient room for our controls.
            float buttonWidth = availableWidth / 2f;
            if (buttonWidth < 112f)
            {
                return;
            }

            float buttonY = rect.height - 72f;
            float firstX = resetRight + SidePadding;
            float secondX = firstX + buttonWidth + ButtonGap;

            Rect itemsButton = new Rect(firstX, buttonY, buttonWidth, VanillaButtonHeight);
            Rect pawnsButton = new Rect(secondX, buttonY, buttonWidth, VanillaButtonHeight);

            if (Widgets.ButtonText(itemsButton,
                    "LillyPassengerShuttlePacking_SelectAllItems".Translate(),
                    true, true, true, null))
            {
                SelectMaximum(__instance, pawnsOnly: false);
            }

            if (Widgets.ButtonText(pawnsButton,
                    "LillyPassengerShuttlePacking_SelectAllPawns".Translate(),
                    true, true, true, null))
            {
                SelectMaximum(__instance, pawnsOnly: true);
            }
        }

        private static bool IsPassengerShuttleDialog(Dialog_LoadTransporters dialog)
        {
            if (dialog == null || TransportersField == null)
            {
                return false;
            }

            var transporters = TransportersField.GetValue(dialog) as List<CompTransporter>;
            if (transporters == null || transporters.Count == 0)
            {
                return false;
            }

            CompTransporter firstTransporter = transporters[0];
            return firstTransporter?.parent != null &&
                   firstTransporter.parent.TryGetComp<CompShuttle>() != null;
        }

        private static void SelectMaximum(Dialog_LoadTransporters dialog, bool pawnsOnly)
        {
            if (TransferablesField == null || CountToTransferChangedMethod == null)
            {
                Log.ErrorOnce(
                    "[Lilly Passenger Shuttle Packing] Could not find the expected Dialog_LoadTransporters members.",
                    174219631);
                return;
            }

            var transferables = TransferablesField.GetValue(dialog) as List<TransferableOneWay>;
            if (transferables == null)
            {
                return;
            }

            for (int i = 0; i < transferables.Count; i++)
            {
                TransferableOneWay transferable = transferables[i];
                bool isPawn = transferable.ThingDef.category == ThingCategory.Pawn;
                if (isPawn == pawnsOnly)
                {
                    transferable.AdjustTo(transferable.GetMaximumToTransfer());
                }
            }

            SoundDefOf.Tick_Low.PlayOneShotOnCamera(null);
            CountToTransferChangedMethod.Invoke(dialog, null);
        }
    }
}
