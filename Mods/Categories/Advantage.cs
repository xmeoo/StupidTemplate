using BepInEx;
using GorillaLocomotion;
using UnityEngine;
using Valve.VR;

namespace StupidTemplate.Mods.Categories
{
    internal class Advantage
    {
        public static Vector3 longArmSize = new Vector3(1.05f, 1.05f, 1.05f);
        public static void LongArms()
        {
            GTPlayer.Instance.transform.localScale = longArmSize;
        }
        public static void ResetArms()
        {
            GTPlayer.Instance.transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
}