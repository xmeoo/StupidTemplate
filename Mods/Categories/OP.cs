using GorillaLocomotion;
using StupidTemplate.Notifications;
using StupidTemplate.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class OP
    {
        public static void GetIDGun()
        {
            Gunlib.Create(delegate
            {
                string userid = Gunlib.LockedPlayer.Creator.UserId;
                NotifiLib.SendNotification("UserID: " + userid);
            }, true);
        }
        public static void GetNameGun()
        {
            Gunlib.Create(delegate
            {
                string username = Gunlib.LockedPlayer.Creator.NickName;
                NotifiLib.SendNotification("Username: " + username);
            }, true);
        }
        public static void GetActorNumber()
        {
            Gunlib.Create(delegate
            {
                string actornumber = Gunlib.LockedPlayer.Creator.ActorNumber.ToString();
                NotifiLib.SendNotification("Actor Number: " + actornumber);
            }, true);
        }
        public static void FlingUpOnGrab()
        {
            if (StupidLib.B)
            { 
                GorillaTagger.Instance.offlineVRRig.transform.position = new Vector3(0f, 100f, 0f);
            }

        }
    }
}