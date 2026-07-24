using InControl;
using Platform;
using Valgraves.Common.Extensions;

namespace RepairVision
{
    
    public class RepairVisionActions : PlayerActionsBase
    {
        public PlayerAction ToggleRepairVision;
        
        private static RepairVisionActions _instance;

        public static RepairVisionActions Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new RepairVisionActions();
                }
                
                return _instance;
            }
        }

        public RepairVisionActions()
        {
            Name = "repairVisionActions";
            PlayerActionsLocal actions = PlatformManager.NativePlatform.Input.PrimaryPlayer;
            UserData = new PlayerActionData.ActionSetUserData(actions);
            actions.AddBindingConflictWithActionSet(this);
            ListenOptions.IncludeModifiersAsFirstClassKeys = false;
        }

        public override void CreateActions()
        {
            ToggleRepairVision = CreatePlayerAction("Toggle Repair Vision");
            ToggleRepairVision.UserData = new PlayerActionData.ActionUserData("repairVisionToggle", "repairVisionToggleTooltip", PlayerActionData.GroupUI, PlayerActionData.EAppliesToInputType.KbdMouseOnly, true);
            ToggleRepairVision.AddDefaultBinding(new KeyCombo(Key.Control, Key.V));
            //ToggleRepairVision.LoadKeyBinding(RepairVision.Config.ToggleRepairVisionKeyBind.Split("+"));
        }

        public override void CreateDefaultKeyboardBindings()
        {
        }

        public override void CreateDefaultJoystickBindings()
        {
        }
    }
}