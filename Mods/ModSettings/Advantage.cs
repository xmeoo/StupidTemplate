using Photon.Voice;
using StupidTemplate.Menu;
using System;
using System.Collections.Generic;
using System.Text;

namespace StupidTemplate.Mods.ModSettings
{
    internal class Advantage
    {
        public static int longArmSizeIndex = 0;
        public static void NextLongArmSize()
        {
            longArmSizeIndex++;
            if (longArmSizeIndex > 6)
                longArmSizeIndex = 0;
            ApplyLongArmSize();
        }
        public static void PreviousLongArmSize()
        {
            longArmSizeIndex--;
            if (longArmSizeIndex < 0)
                longArmSizeIndex = 6;
            ApplyLongArmSize();
        }
        public static void ApplyLongArmSize()
        {
            switch (longArmSizeIndex)
            {
                case 0:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: Default";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1f, 1f, 1f);
                    break;
                case 1:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: Comp";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1.05f, 1.05f, 1.05f);
                    break;
                case 2:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: TTT";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1.1f, 1.1f, 1.1f);
                    break;
                case 3:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: Long";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1.15f, 1.15f, 1.15f);
                    break;
                case 4:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: Crazy";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1.2f, 1.2f, 1.2f);
                    break;
                case 5:
                    Main.GetIndex("Long Arms:").overlapText = "Long Arms: Wow ur short";
                    Categories.Advantage.longArmSize = new UnityEngine.Vector3(1.5f, 1.5f, 1.5f);
                    break;
            }
        }
    }
}
