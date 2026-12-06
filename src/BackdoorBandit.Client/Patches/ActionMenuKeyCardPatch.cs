using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SPT.Reflection.Patching;
using EFT;
using EFT.Interactive;
using DoorBreach.Fika;
using EFT.UI;

namespace DoorBreach.Patches
{
    internal class ActionMenuKeyCardPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() => typeof(InteractionContextHelper).GetMethod(nameof(InteractionContextHelper.GetAvailableActions));


        // Check if an action is already added. Hopefully door's action takes precedence
        public static bool IsActionAdded(List<InteractionAction> actions, string actionName)
        {
            return actions.Any(action => action.Name.ToLower() == actionName.ToLower());
        }

        [PatchPostfix]
        public static void Postfix(ref AvailableInteractionState __result, GamePlayerOwner owner, Door door)
        {
            if (__result == null ||
                __result.Actions == null ||
                IsActionAdded(__result.Actions, "Plant Explosive"))
                return;

            // Add new action after existing actions
            __result.Actions.Add(new InteractionAction
            {
                Name = "Plant Explosive",
                Action = () =>
                {
                    ExplosiveBreachComponent.StartExplosiveBreach(door, owner.Player);
                    ExplosiveBreachComponent.RemoveItemFromPlayerInventory(owner.Player);

                    FikaBridge.SendPlantC4PacketPacket(owner.Player, door.Id, DoorBreachPlugin.explosiveTimerInSec);
                },
                Disabled = !door.IsBreachAngle(owner.Player.Position) || 
                           !ExplosiveBreachComponent.IsValidDoorState(door) ||
                           !ExplosiveBreachComponent.HasC4Explosives(owner.Player)
            });
        }
    }
}
