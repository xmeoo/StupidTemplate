using StupidTemplate.Classes;
using StupidTemplate.Mods;
using StupidTemplate.Mods.Categories;
using StupidTemplate.Notifications;

namespace StupidTemplate.Menu
{
    internal class Buttons
    {
        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { // Main Mods
                new ButtonInfo { buttonText = "Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Opens the main settings page for the menu."},
                new ButtonInfo { buttonText = "Movement", method =() => SettingsMods.Movement(), isTogglable = false, toolTip = "Opens the main movement page for the menu."},
                new ButtonInfo { buttonText = "VRRig", method =() => SettingsMods.VRRig(), isTogglable = false, toolTip = "Opens the main vrrig page for the menu."},
                new ButtonInfo { buttonText = "Visual", method =() => SettingsMods.Visual(), isTogglable = false, toolTip = "Opens the main visual page for the menu."},
                new ButtonInfo { buttonText = "Safety", method =() => SettingsMods.Safety(), isTogglable = false, toolTip = "Opens the main safety page for the menu."},
                new ButtonInfo { buttonText = "OP", method =() => SettingsMods.OP(), isTogglable = false, toolTip = "Opens the main op page for the menu."},
                new ButtonInfo { buttonText = "Fun", method =() => SettingsMods.Fun(), isTogglable = false, toolTip = "Opens the main fun page for the menu."},
                new ButtonInfo { buttonText = "Advantage", method =() => SettingsMods.Advantage(), isTogglable = false, toolTip = "Opens the main advantage page for the menu."},
                new ButtonInfo { buttonText = "Room", method =() => SettingsMods.Room(), isTogglable = false, toolTip = "Opens the main room page for the menu."},
            },

            new ButtonInfo[] { // Settings
                new ButtonInfo { buttonText = "Return to Main", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu."},
                new ButtonInfo { buttonText = "Menu Settings", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
                new ButtonInfo { buttonText = "Movement Settings", method =() => SettingsMods.MovementSettings(), isTogglable = false, toolTip = "Opens the movement settings for the menu."},
                new ButtonInfo { buttonText = "Projectile Settings", method =() => SettingsMods.ProjectileSettings(), isTogglable = false, toolTip = "Opens the projectile settings for the menu."},
                new ButtonInfo { buttonText = "Advantage Settings", method =() => SettingsMods.AdvantageSettings(), isTogglable = false, toolTip = "Opens the advantage settings for the menu."},
            },

            new ButtonInfo[] { // Menu Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Right Hand", enableMethod =() => SettingsMods.RightHand(), disableMethod =() => SettingsMods.LeftHand(), toolTip = "Puts the menu on your right hand."},
                new ButtonInfo { buttonText = "Clear All Notifications", method =() => NotifiLib.ClearAllNotifications(), isTogglable = false, toolTip = "Clears all current notifications."},
                new ButtonInfo { buttonText = "Notifications", enableMethod =() => SettingsMods.EnableNotifications(), disableMethod =() => SettingsMods.DisableNotifications(), enabled = !Settings.disableNotifications, toolTip = "Toggles the notifications."},
                new ButtonInfo { buttonText = "FPS Counter", enableMethod =() => SettingsMods.EnableFPSCounter(), disableMethod =() => SettingsMods.DisableFPSCounter(), enabled = Settings.fpsCounter, toolTip = "Toggles the FPS counter."},
                new ButtonInfo { buttonText = "Disconnect Button", enableMethod =() => SettingsMods.EnableDisconnectButton(), disableMethod =() => SettingsMods.DisableDisconnectButton(), enabled = Settings.disconnectButton, toolTip = "Toggles the disconnect button."},
                new ButtonInfo { buttonText = "Menu Theme:", overlapText = "Menu Theme: Dusty Blue", incremental = true, enableMethod = () => Settings.NextMenuTheme(), disableMethod = () => Settings.PreviousMenuTheme(), toolTip = "Changes the menu theme." },
                new ButtonInfo { buttonText = "Change Font:", overlapText = "Change Font: Gill Sans", incremental = true, enableMethod = () => Settings.NextFont(), disableMethod = () => Settings.PreviousFont(), toolTip = "Changes the menu font." },
                new ButtonInfo { buttonText = "Toggle Menu Rounding", method =() => Main.ToggleMenuRounding(), isTogglable = false, toolTip = "Toggles the menu rounding."},
                new ButtonInfo { buttonText = "Page Position:", overlapText = "Page Position: Sides", incremental = true, enableMethod = () => Settings.NextPagePosition(), disableMethod = () => Settings.PreviousPagePosition(), toolTip = "Changes the page postitions." },
                new ButtonInfo { buttonText = "Toggle Menu Outline", method =() => Main.ToggleOutline(), isTogglable = false, toolTip = "Toggles the menu outline."},
                new ButtonInfo { buttonText = "Click Sound:", overlapText = "Click Sound: Default", incremental = true, enableMethod = () => Settings.NextCustomSound(), disableMethod = () => Settings.PreviousCustomSound(), toolTip = "Changes the button press sound." },
                new ButtonInfo { buttonText = "Menu Effect:", overlapText = "Menu Effect: None", incremental = true, enableMethod = () => Main.NextMenuEffect(), disableMethod = () => Main.PreviousMenuEffect(), toolTip = "Changes the menu effect." },
            },

            new ButtonInfo[] { // Movement Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Fly Speed:", overlapText = "Fly Speed: Very Slow", incremental = true, enableMethod = () => Mods.ModSettings.Movement.NextFlySpeed(), disableMethod = () => Mods.ModSettings.Movement.PreviousFlySpeed(), toolTip = "Changes the fly speed" },
                new ButtonInfo { buttonText = "Boost Speed:", overlapText = "Boost Speed: Mosa", incremental = true, enableMethod = () => Mods.ModSettings.Movement.NextBoostSpeed(), disableMethod = () => Mods.ModSettings.Movement.PreviousBoostSpeed(), toolTip = "Changes the boost speed" },
                new ButtonInfo { buttonText = "Fly Type:", overlapText = "Fly Type: Normal", incremental = true, enableMethod = () => Mods.ModSettings.Movement.NextFlyType(), disableMethod = () => Mods.ModSettings.Movement.PreviousFlyType(), toolTip = "Changes the fly type" },
            },

            new ButtonInfo[] { // Projectile Settings
                new ButtonInfo { buttonText = "Return to Settings", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
            },

            new ButtonInfo[] { // Movement Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Movement Settings", method =() => SettingsMods.MovementSettings(), isTogglable = false, toolTip = "Opens the movement settings for the menu."},
                new ButtonInfo { buttonText = "Fly", method =() => Movement.FlyType(), isTogglable = true, toolTip = "Fly forward with B."},
                new ButtonInfo { buttonText = "Platforms", method =() => Movement.Platforms(), isTogglable = true, toolTip = "Spawns cubes under your hands."},
                new ButtonInfo { buttonText = "Platform Gun", method =() => Movement.PlatformGun(), isTogglable = true, toolTip = "Spawns cubes where the pointer is."},
                new ButtonInfo { buttonText = "Inviz Platforms", method =() => Movement.InvizPlatforms(), isTogglable = true, toolTip = "Spawns cubes under your hands that are invisible."},
                new ButtonInfo { buttonText = "Frozone", method =() => Movement.Frozone(), isTogglable = true, toolTip = "Spawns cubes under your hands that are slippery."},
                new ButtonInfo { buttonText = "Speedboost", method =() => Movement.Speedboost(), isTogglable = true, toolTip = "Gives you a slight speedboost."},
                new ButtonInfo { buttonText = "Noclip", method =() => Movement.Noclip(), isTogglable = true, toolTip = "Disables meshcolliders when holding RT."},
                new ButtonInfo { buttonText = "WASD Fly", method =() => Movement.WASDFly(), isTogglable = true, toolTip = "Fly forward with B."},
new ButtonInfo { buttonText = "Teleport", method = () => Movement.Teleport(), isTogglable = true, toolTip = "Teleport to where you're looking with B."},
    new ButtonInfo { buttonText = "Dash", method = () => Movement.Dash(), isTogglable = true, toolTip = "Quick forward dash with A."},
    new ButtonInfo { buttonText = "Low Gravity", method = () => Movement.LowGravity(), isTogglable = true, toolTip = "Reduces gravity effect."},
    new ButtonInfo { buttonText = "Reverse Gravity", method = () => Movement.ReverseGravity(), isTogglable = true, toolTip = "Gravity pulls you upward."},
    new ButtonInfo { buttonText = "Zero Gravity", method = () => Movement.ZeroGravity(), isTogglable = true, toolTip = "Float in place with no gravity."},
    new ButtonInfo { buttonText = "Grapple", method = () => Movement.Grapple(), isTogglable = true, toolTip = "Spider-Man style web swing with trigger."},
    new ButtonInfo { buttonText = "Magnet", method = () => Movement.Magnet(), isTogglable = true, toolTip = "Stick to nearby surfaces."},
    new ButtonInfo { buttonText = "Wall Walk", method = () => Movement.WallWalk(), isTogglable = true, toolTip = "Walk on walls."},
    new ButtonInfo { buttonText = "Bounce", method = () => Movement.Bounce(), isTogglable = true, toolTip = "Super bouncy jumps when touching ground."},
    new ButtonInfo { buttonText = "Checkpoint", method = () => Movement.CheckPoint(), disableMethod =() => Movement.DestroyCheckPoint(), isTogglable = true, toolTip = "Save your position with A."},
    new ButtonInfo { buttonText = "Iron Monke", method = () => Movement.IronMonke(), isTogglable = true, toolTip = "Heavy and slow movement."},
    new ButtonInfo { buttonText = "Slippery", method = () => Movement.Slippery(), isTogglable = true, toolTip = "Ice physics movement."},
    new ButtonInfo { buttonText = "Auto Run", method = () => Movement.AutoRun(), isTogglable = true, toolTip = "Constantly move forward."},
    new ButtonInfo { buttonText = "Rocket Jump", method = () => Movement.RocketJump(), isTogglable = true, toolTip = "Explosive upward jump with A."},
    new ButtonInfo { buttonText = "Helicopter", method = () => Movement.Helicopter(), isTogglable = true, toolTip = "Spin to fly with grip."},
    new ButtonInfo { buttonText = "Speed Lines", method = () => Movement.SpeedLines(), isTogglable = true, toolTip = "Fast directional movement with WASD."},
    new ButtonInfo { buttonText = "Blink", method = () => Movement.Blink(), isTogglable = true, toolTip = "Rapid short teleports with B."},
    new ButtonInfo { buttonText = "Air Swim", method = () => Movement.AirSwim(), isTogglable = true, toolTip = "Swim through the air with grip."},
    new ButtonInfo { buttonText = "Moon Jump", method = () => Movement.MoonJump(), isTogglable = true, toolTip = "High floaty jumps."},
            },

            new ButtonInfo[] { // VRRig Mods
new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
new ButtonInfo { buttonText = "Ghost", method =() => Rig.Ghost(), isTogglable = true, toolTip = "Disables your vrrig with B."},
new ButtonInfo { buttonText = "Inviz", method =() => Rig.Inviz(), isTogglable = true, toolTip = "Teleports your vrrig with RT."},
new ButtonInfo { buttonText = "Head Spin Y", method =() => Rig.SpinHeadY(), disableMethod =() => Rig.DisableSpinHeadY(), isTogglable = true, toolTip = "Spins head y."},
new ButtonInfo { buttonText = "Head Spin X", method =() => Rig.SpinHeadX(), disableMethod =() => Rig.DisableSpinHeadX(), isTogglable = true, toolTip = "Spins head x."},
new ButtonInfo { buttonText = "Head Spin Z", method =() => Rig.SpinHeadZ(), disableMethod =() => Rig.DisableSpinHeadZ(), isTogglable = true, toolTip = "Spins head z."},
new ButtonInfo { buttonText = "Upside Down Head", method =() => Rig.BackwardsHead(), isTogglable = false, toolTip = "Makes head backwards."},
new ButtonInfo { buttonText = "Sideways Head", method =() => Rig.SidewaysHead(), isTogglable = false, toolTip = "Makes head sideways."},
new ButtonInfo { buttonText = "Backwards Head", method =() => Rig.UpsideDownHead(), isTogglable = false, toolTip = "Makes head upside down."},
new ButtonInfo { buttonText = "Spaz Rig", method =() => Rig.SpazRig(), disableMethod =() => Rig.DisableSpazRig(), isTogglable = true, toolTip = "Makes entire rig spaz out."},
new ButtonInfo { buttonText = "Spaz Head", method =() => Rig.SpazHead(), disableMethod =() => Rig.DisableSpazHead(), isTogglable = true, toolTip = "Makes head spaz randomly."},
new ButtonInfo { buttonText = "Spaz Head X", method =() => Rig.SpazHeadX(), disableMethod =() => Rig.DisableSpazHeadX(), isTogglable = true, toolTip = "Makes head spaz on X axis."},
new ButtonInfo { buttonText = "Spaz Head Y", method =() => Rig.SpazHeadY(), disableMethod =() => Rig.DisableSpazHeadY(), isTogglable = true, toolTip = "Makes head spaz on Y axis."},
new ButtonInfo { buttonText = "Spaz Head Z", method =() => Rig.SpazHeadZ(), disableMethod =() => Rig.DisableSpazHeadZ(), isTogglable = true, toolTip = "Makes head spaz on Z axis."},
new ButtonInfo { buttonText = "Spaz Hands", method =() => Rig.SpazHands(), disableMethod =() => Rig.DisableSpazHands(), isTogglable = true, toolTip = "Makes both hands spaz out."},
new ButtonInfo { buttonText = "Spaz Left Hand", method =() => Rig.SpazLeftHand(), disableMethod =() => Rig.DisableSpazLeftHand(), isTogglable = true, toolTip = "Makes left hand spaz out."},
new ButtonInfo { buttonText = "Spaz Right Hand", method =() => Rig.SpazRightHand(), disableMethod =() => Rig.DisableSpazRightHand(), isTogglable = true, toolTip = "Makes right hand spaz out."},
new ButtonInfo { buttonText = "Spaz Body", method =() => Rig.SpazBody(), disableMethod =() => Rig.DisableSpazBody(), isTogglable = true, toolTip = "Makes body offset spaz out."},
new ButtonInfo { buttonText = "Intense Spaz", method =() => Rig.IntenseSpaz(), disableMethod =() => Rig.DisableIntenseSpaz(), isTogglable = true, toolTip = "MAXIMUM CHAOS - spaz everything!"},
new ButtonInfo { buttonText = "Reset Rig", method =() => Rig.ResetRig(), isTogglable = false, toolTip = "Resets all rig offsets to normal."},
            },

            new ButtonInfo[] { // Visual Mods
                new ButtonInfo { buttonText = "Home", method = () => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Beacons", method = () => Visual.Beacons(), disableMethod = () => Visual.DisableBeacons(), isTogglable = true, toolTip = "Shows tall vertical cylinders above all players."},
                new ButtonInfo { buttonText = "Boxes", method = () => Visual.Boxes(), disableMethod = () => Visual.DisableBoxes(), isTogglable = true, toolTip = "Draws 3D boxes around all players."},
                new ButtonInfo { buttonText = "Skeletons", method = () => Visual.Skeletons(), isTogglable = true, toolTip = "Shows player bone structure with lines."},
                new ButtonInfo { buttonText = "Chams", method = () => Visual.Chams(), isTogglable = true, toolTip = "Makes players see-through with their color."},
                new ButtonInfo { buttonText = "XRay Chams", method = () => Visual.XRayChams(), isTogglable = true, toolTip = "Makes players see-through in white."},
                new ButtonInfo { buttonText = "Rainbow Chams", method = () => Visual.RainbowChams(), isTogglable = true, toolTip = "Makes players see-through with rainbow effect."},
                new ButtonInfo { buttonText = "Snaplines", method = () => Visual.Snaplines(), isTogglable = true, toolTip = "Draws lines from your position to all players."},
                new ButtonInfo { buttonText = "Distance Tracers", method = () => Visual.DistanceTracers(), isTogglable = true, toolTip = "Draws color-coded tracers based on distance."},
                new ButtonInfo { buttonText = "Radar", method = () => Visual.Radar(), isTogglable = true, toolTip = "Shows a 2D radar around your head."},
                new ButtonInfo { buttonText = "Player ESP", method = () => Visual.PlayerESP(), isTogglable = true, toolTip = "Shows markers on player body parts."},
                new ButtonInfo { buttonText = "Player Names", method = () => Visual.PlayerNames(), isTogglable = true, toolTip = "Displays player names above their heads."},
                new ButtonInfo { buttonText = "Player Distances", method = () => Visual.PlayerDistances(), isTogglable = true, toolTip = "Shows distance to players in meters."},
                new ButtonInfo { buttonText = "Highlights", method = () => Visual.Highlights(), isTogglable = true, toolTip = "Highlights nearby players in yellow."},
                new ButtonInfo { buttonText = "Glow ESP", method = () => Visual.GlowESP(), isTogglable = true, toolTip = "Shows glowing spheres around players."},
                new ButtonInfo { buttonText = "Wallhack", method = () => Visual.Wallhack(), isTogglable = true, toolTip = "See players through walls."},
                new ButtonInfo { buttonText = "FOV Circle", method = () => Visual.FovCircle(), isTogglable = true, toolTip = "Shows your field of view as a circle."},
                new ButtonInfo { buttonText = "Arrows", method = () => Visual.Arrows(), isTogglable = true, toolTip = "Shows directional arrows pointing to players."},
                new ButtonInfo { buttonText = "Health Bars", method = () => Visual.HealthBars(), isTogglable = true, toolTip = "Displays health bars above players."},
                new ButtonInfo { buttonText = "Trails", method = () => Visual.Trails(), isTogglable = true, toolTip = "Shows trail effects behind players."},
                new ButtonInfo { buttonText = "Look Tracers", method = () => Visual.LookTracers(), isTogglable = true, toolTip = "Shows where players are looking."},
                new ButtonInfo { buttonText = "Spheres", method = () => Visual.Spheres(), isTogglable = true, toolTip = "Draws transparent spheres around players."},
                new ButtonInfo { buttonText = "Pulsing ESP", method = () => Visual.PulsingESP(), isTogglable = true, toolTip = "Shows pulsing spheres around players."},
                new ButtonInfo { buttonText = "Velocity Tracers", method = () => Visual.VelocityTracers(), isTogglable = true, toolTip = "Shows player movement direction."},
                new ButtonInfo { buttonText = "Target Lock", method = () => Visual.TargetLock(), isTogglable = true, toolTip = "Highlights and tracks the closest player."},
                new ButtonInfo { buttonText = "Infection Chams", method = () => Visual.InfectionChams(), disableMethod = () => Visual.ResetChams(), isTogglable = true, toolTip = "Highlights and tracks the closest player."},
                new ButtonInfo { buttonText = "Infection ESP", method = () => Visual.InfectionESP(), isTogglable = true, toolTip = "Highlights and tracks the closest player."},
            },

            new ButtonInfo[] { // Safety Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Anti Report", method =() => Safety.AntiReport(), isTogglable = true, toolTip = "Disconnects you when someone tries reporting you.", enabled = true},
                new ButtonInfo { buttonText = "Flush RPCS", method =() => Safety.StupidRPC(), isTogglable = false, toolTip = "Flushs all raised RPCS."},
            },

            new ButtonInfo[] { // OP Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Get ID Gun", method =() => OP.GetIDGun(), isTogglable = true, toolTip = "Gets the id of the locked player."},
                new ButtonInfo { buttonText = "Get Actor Number Gun", method =() => OP.GetActorNumber(), isTogglable = true, toolTip = "Gets the actor number of the locked player."},
                new ButtonInfo { buttonText = "Get Name Gun", method =() => OP.GetNameGun(), isTogglable = true, toolTip = "Gets the name of the locked player."},
                new ButtonInfo { buttonText = "Fling Up On Grab", method =() => OP.FlingUpOnGrab(), isTogglable = true, toolTip = "Flings the player up when you press [B]."},
            },

            new ButtonInfo[] { // Fun Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Bug Gun", method =() => Fun.BugGun(), isTogglable = true, toolTip = "Paste bug where you want [SS]."},
                new ButtonInfo { buttonText = "Bat Gun", method =() => Fun.BugGun(), isTogglable = true, toolTip = "Paste bat where you want [SS]."},
                new ButtonInfo { buttonText = "Bug Hat", method =() => Fun.BugHat(), isTogglable = true, toolTip = "Have bug as your hat [SS]."},
                new ButtonInfo { buttonText = "Bat Hat", method =() => Fun.BatHat(), isTogglable = true, toolTip = "Have bat as your hat [SS]."},
                new ButtonInfo { buttonText = "Bug Hands", method =() => Fun.BugHands(), isTogglable = true, toolTip = "Have bug as your hands [SS]."},
                new ButtonInfo { buttonText = "Bat Hands", method =() => Fun.BatHands(), isTogglable = true, toolTip = "Have bat as your hands [SS]."},
            },

            new ButtonInfo[] { // Advantage Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Advantage Settings", method =() => SettingsMods.AdvantageSettings(), isTogglable = false, toolTip = "Opens the advantage settings for the menu."},
                new ButtonInfo { buttonText = "Long Arms", method =() => Advantage.LongArms(), disableMethod =() => Advantage.ResetArms(), isTogglable = true, toolTip = "Gives you comp long arms."},
                new ButtonInfo { buttonText = "Tag All", method =() => TagMods.TagAll(), isTogglable = true, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Tag Self", method =() => TagMods.TagSelf(), isTogglable = true, toolTip = "Tags self."},
                new ButtonInfo { buttonText = "Tag Gun", method =() => TagMods.TagGun(), isTogglable = true, toolTip = "Tag gun."},
                new ButtonInfo { buttonText = "Tag Aura", method =() => TagMods.TagAura(), isTogglable = true, toolTip = "Tag aura."},
                new ButtonInfo { buttonText = "Tag On Touch", method =() => TagMods.TagTouch(), isTogglable = true, toolTip = "Tags the player when they touch you."},
                new ButtonInfo { buttonText = "Tag Random", method =() => TagMods.TagRandom(), isTogglable = true, toolTip = "Tags a random player."},
            }, 

            new ButtonInfo[] { // Room Mods
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Disconnect", method =() => Room.Disconnect(), isTogglable = false, toolTip = "Disconnects you from the lobby."},
            },

            new ButtonInfo[] { // Advantage Settings
                new ButtonInfo { buttonText = "Home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns home."},
                new ButtonInfo { buttonText = "Long Arms:", overlapText = "Long Arms: Comp", incremental = true, enableMethod = () => Mods.ModSettings.Advantage.NextLongArmSize(), disableMethod = () => Mods.ModSettings.Advantage.PreviousLongArmSize(), toolTip = "Changes the long arms size" },
            },
        };
    }
}