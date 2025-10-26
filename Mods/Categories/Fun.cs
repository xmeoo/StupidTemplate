using GorillaLocomotion;
using GorillaTag.Sports;
using StupidTemplate.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class Fun
    {
        public static GameObject Bat = GameObject.Find("Cave Bat Holdable");
        public static GameObject Bug = GameObject.Find("Floating Bug Holdable");
        public static void BugGun()
        {
            Gunlib.Create(delegate
            {
                Fun.Bug.transform.position = Gunlib.sphereObject.transform.position;
            }, false);
        }
        public static void BatGun()
        {
            Gunlib.Create(delegate
            {
                Fun.Bat.transform.position = Gunlib.sphereObject.transform.position;
            }, false);
        }
        public static void BugHat()
        {
            Fun.Bug.transform.position = GTPlayer.Instance.headCollider.transform.position;
        }
        public static void BatHat()
        {
            Fun.Bat.transform.position = GTPlayer.Instance.headCollider.transform.position;
        }
        public static void BugHands()
        {
            Fun.Bug.transform.position = GTPlayer.Instance.leftControllerTransform.transform.position;
            Fun.Bug.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
        }
        public static void BatHands()
        {
            Fun.Bat.transform.position = GTPlayer.Instance.leftControllerTransform.transform.position;
            Fun.Bat.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
        }
    }
}