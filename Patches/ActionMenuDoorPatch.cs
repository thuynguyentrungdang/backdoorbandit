using System.Reflection;
using SPT.Reflection.Patching;
using EFT;
using EFT.Interactive;
using DoorBreach.Fika;
using EFT.UI;

namespace DoorBreach.Patches
{
    internal class ActionMenuDoorPatch : ModulePatch
    {

        protected override MethodBase GetTargetMethod() => typeof(InteractionContextHelper).GetMethod(nameof(InteractionContextHelper.GetAvailableActions));


        [PatchPostfix]
        public static void Postfix(ref AvailableInteractionState __result, GamePlayerOwner owner, Door door)
        {
            if (__result == null || 
                __result.Actions == null) 
                return;

            // Add new action to exisitng actions
            InteractionAction breachC4 = new InteractionAction
            {
                Name = "Plant Explosive",
                Action = () =>
                {
                    ExplosiveBreachComponent.StartExplosiveBreach(door, owner.Player);
                    ExplosiveBreachComponent.RemoveItemFromPlayerInventory(owner.Player);

                    FikaBridge.SendPlantC4PacketPacket(owner.Player, door.Id, DoorBreachPlugin.explosiveTimerInSec);
                },
                
                // TODO: IsBreachAngle null ref on prod setup 
                Disabled = !door.IsBreachAngle(owner.Player.Position) || 
                           !ExplosiveBreachComponent.IsValidDoorState(door) ||
                           !ExplosiveBreachComponent.HasC4Explosives(owner.Player)
            };

            __result.Actions.Add(breachC4);
        }
    }
}