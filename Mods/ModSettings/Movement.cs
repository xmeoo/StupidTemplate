using StupidTemplate.Menu;
using System;
using System.Collections.Generic;
using System.Text;
using Valve.VR;

namespace StupidTemplate.Mods.ModSettings
{
    internal class Movement
    {
        public static int flySpeedIndex = 0;
        public static int boostSpeedIndex = 0;
        public static int flyTypeIndex = 0;

        public static void NextFlySpeed()
        {
            flySpeedIndex++;
            if (flySpeedIndex > 8) flySpeedIndex = 0;
            ApplySpeed();
        }
        public static void PreviousFlySpeed()
        {
            flySpeedIndex--;
            if (flySpeedIndex < 0) flySpeedIndex = 8;
            ApplySpeed();
        }
        public static void ApplySpeed()
        {
            switch (flySpeedIndex)
            {
                case 0:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Very Slow";
                    Categories.Movement.flySpeed = 6f;
                    break;
                case 1:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Slow";
                    Categories.Movement.flySpeed = 8f;
                    break;
                case 2:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Slightly Slow";
                    Categories.Movement.flySpeed = 10f;
                    break;
                case 3:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Normal";
                    Categories.Movement.flySpeed = 13f;
                    break;
                case 4:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Medium";
                    Categories.Movement.flySpeed = 17f;
                    break;
                case 5:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Fast";
                    Categories.Movement.flySpeed = 20f;
                    break;
                case 6:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Very Fast";
                    Categories.Movement.flySpeed = 24f;
                    break;
                case 7:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Insanely Fast";
                    Categories.Movement.flySpeed = 29f;
                    break;
                case 8:
                    Main.GetIndex("Fly Speed:").overlapText = "Fly Speed: Godly Fast";
                    Categories.Movement.flySpeed = 32f;
                    break;
            }
        }
        public static void NextBoostSpeed()
        {
            boostSpeedIndex++;
            if (boostSpeedIndex > 8) boostSpeedIndex = 0;
            ApplyBoostSpeed();
        }
        public static void PreviousBoostSpeed()
        {
            boostSpeedIndex--;
            if (boostSpeedIndex < 0) boostSpeedIndex = 8;
            ApplyBoostSpeed();
        }
        public static void ApplyBoostSpeed()
        {
            switch (boostSpeedIndex)
            {
                case 0:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Very Slow";
                    Categories.Movement.boostSpeed = 6f;
                    break;
                case 1:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Mosa";
                    Categories.Movement.boostSpeed = 8f;
                    break;
                case 2:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: TTT";
                    Categories.Movement.boostSpeed = 10f;
                    break;
                case 3:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Normal";
                    Categories.Movement.boostSpeed = 13f;
                    break;
                case 4:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Medium";
                    Categories.Movement.boostSpeed = 17f;
                    break;
                case 5:
                    Main.GetIndex("FBoostly Speed:").overlapText = "Boost Speed: Fast";
                    Categories.Movement.boostSpeed = 20f;
                    break;
                case 6:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Very Fast";
                    Categories.Movement.boostSpeed = 24f;
                    break;
                case 7:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Insanely Fast";
                    Categories.Movement.boostSpeed = 29f;
                    break;
                case 8:
                    Main.GetIndex("Boost Speed:").overlapText = "Boost Speed: Godly Fast";
                    Categories.Movement.boostSpeed = 32f;
                    break;
            }
        }
        public static void NextFlyType()
        {
            flyTypeIndex++;
            if (flyTypeIndex > 5) flyTypeIndex = 0;
            ApplyFlyType();
        }
        public static void PreviousFlyType()
        {
            flyTypeIndex--;
            if (flyTypeIndex < 0) flyTypeIndex = 5;
            ApplyFlyType();
        }
        public static void ApplyFlyType()
        {
            switch (flyTypeIndex)
            {
                case 0:
                    Main.GetIndex("Fly Type:").overlapText = "Fly Type: Normal";
                    break;
                case 1:
                    Main.GetIndex("Fly Type:").overlapText = "Fly Type: Trigger Fly";
                    break;
                case 2:
                    Main.GetIndex("Fly Type:").overlapText = "Fly Type: Noclip Fly";
                    break;
                case 3:
                    Main.GetIndex("Fly Type:").overlapText = "Fly Type: Body Fly";
                    break;
                case 4:
                    Main.GetIndex("Fly Type:").overlapText = "Fly Type: Hand Fly";
                    break;
            }
        }
    }
}
