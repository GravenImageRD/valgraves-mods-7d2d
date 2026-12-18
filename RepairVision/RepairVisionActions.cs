using System.Collections.Generic;
using InControl;
using Platform;
using Valgraves.Common.Extensions;

namespace RepairVision
{
    
    public class RepairVisionActions : PlayerActionsBase
    {
        private static RepairVisionActions _instance;

        public PlayerAction ToggleRepairVision;
        public PlayerAction ToggleTerrainBlocks;
        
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
            ToggleRepairVision.AddDefaultBinding(new KeyCombo(Key.Alt, Key.V));
            ToggleRepairVision.LoadKeyBinding(RepairVision.Config.ToggleRepairVisionKeyBind.Split("+"));
            
            ToggleTerrainBlocks = CreatePlayerAction("Toggle Terrain Blocks");
            ToggleTerrainBlocks.UserData = new PlayerActionData.ActionUserData("repairVisionTerrainBlocksToggle", "repairVisionTerrainBlocksToggleTooltip", PlayerActionData.GroupUI, PlayerActionData.EAppliesToInputType.KbdMouseOnly, true);
            ToggleTerrainBlocks.AddDefaultBinding(new KeyCombo(Key.Alt, Key.B));
            if (string.IsNullOrWhiteSpace(RepairVision.Config.ToggleTerrainBlocksKeyBind))
            {
                Log.Warning("ToggleTerrainBlocksKeyBind was null or white space");
                ToggleTerrainBlocks.LoadKeyBinding(new List<string> { "Alt", "B" });
            }
            else
            {
                Log.Warning($"ToggleTerrainBlocksKeyBind is {RepairVision.Config.ToggleTerrainBlocksKeyBind}");
                ToggleTerrainBlocks.LoadKeyBinding(RepairVision.Config.ToggleTerrainBlocksKeyBind.Split("+"));
            }
        }

        public override void CreateDefaultKeyboardBindings()
        {
        }

        public override void CreateDefaultJoystickBindings()
        {
        }
    }
}