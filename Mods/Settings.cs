using static StupidTemplate.Menu.Main;

namespace StupidTemplate.Mods
{
    internal class SettingsMods
    {
        public static void EnterSettings()
        {
            buttonsType = 1;
        }

        public static void MenuSettings()
        {
            buttonsType = 2;
        }

        public static void MovementSettings()
        {
            buttonsType = 3;
        }

        public static void ProjectileSettings()
        {
            buttonsType = 4;
        }
        public static void Movement()
        {
            buttonsType = 5;
        }
        public static void VRRig()
        {
            buttonsType = 6;
        }
        public static void Visual()
        {
            buttonsType = 7;
        }
        public static void Safety()
        {
            buttonsType = 8;
        }
        public static void OP()
        {
            buttonsType = 9;
        }
        public static void Fun()
        {
            buttonsType = 10;
        }
        public static void Advantage()
        {
            buttonsType = 11;
        }
        public static void Room()
        {
            buttonsType = 12;
        }
        public static void AdvantageSettings()
        {
            buttonsType = 13;
        }
        public static void RightHand()
        {
            Settings.rightHanded = true;
        }

        public static void LeftHand()
        {
            Settings.rightHanded = false;
        }

        public static void EnableFPSCounter()
        {
            Settings.fpsCounter = true;
        }

        public static void DisableFPSCounter()
        {
            Settings.fpsCounter = false;
        }

        public static void EnableNotifications()
        {
            Settings.disableNotifications = false;
        }

        public static void DisableNotifications()
        {
            Settings.disableNotifications = true;
        }

        public static void EnableDisconnectButton()
        {
            Settings.disconnectButton = true;
        }

        public static void DisableDisconnectButton()
        {
            Settings.disconnectButton = false;
        }
    }
}
