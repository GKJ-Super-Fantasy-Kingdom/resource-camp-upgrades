using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using SuperFantasyKingdom;
using SuperFantasyKingdom.Buildings;

namespace ResourceCampUpgrades
{
    [HarmonyPatch(typeof(BuildingResourceWorld), "ClickOnMarker", new Type[] { })]
    internal static class CampShipment
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            var constructor = AccessTools.Constructor(typeof(ResourceAmount), new[] { typeof(ResourceType), typeof(int) });
            var matches = code.Where(instruction => instruction.opcode == OpCodes.Newobj &&
                Equals(instruction.operand, constructor)).ToList();
            if (matches.Count != 1)
                throw new InvalidOperationException("The native camp shipment must construct exactly one cargo amount.");

            var cargo = matches[0];
            int index = code.IndexOf(cargo);
            // The original stack is [array, index, resource, native amount].
            // Pass the exact site as the last argument before the native wagon receives its cargo.
            cargo.opcode = OpCodes.Ldarg_0;
            cargo.operand = null;
            code.Insert(index + 1, CodeInstruction.Call(typeof(CampShipment), nameof(CreateCargo)));
            return code;
        }

        private static ResourceAmount CreateCargo(ResourceType resource, int amount, BuildingResourceWorld site)
        {
            if (Camps.IsCamp(site) && resource == site.GetResource())
                amount = Camps.State(site).Shipment(amount, site.GetStorage().GetStorageSpace(resource));

            return new ResourceAmount(resource, amount);
        }
    }
}
