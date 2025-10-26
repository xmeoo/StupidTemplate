using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using StupidTemplate.Notifications;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class Safety
    {
        public static float reportStrength = 0.6f;
        public static void AntiReport()
        {
            foreach (GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine in GorillaScoreboardTotalUpdater.allScoreboardLines)
            {
                foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
                {
                    float num = reportStrength;
                    Vector3 position = gorillaPlayerScoreboardLine.reportButton.gameObject.transform.position;
                    float num2 = Vector3.Distance(vrrig.rightHandTransform.position, position);
                    float num3 = Vector3.Distance(vrrig.leftHandTransform.position, position);
                    if (num2 <= num || num3 <= num)
                    {
                        if (!vrrig.isLocal && !vrrig.isMyPlayer)
                        {                            
                            NetworkSystem.Instance.ReturnToSinglePlayer();
                        }
                    }
                }
            }
        }
        private static Hashtable rpcFilterByViewId = new Hashtable();
        public static void StupidRPC() 
        {
            rpcFilterByViewId[0] = GorillaTagger.Instance.myVRRig.ViewID;
            RaiseEventOptions raiseEventOptions = new RaiseEventOptions
            {
                CachingOption = EventCaching.RemoveFromRoomCache,
                TargetActors = new int[]
                {
                    PhotonNetwork.LocalPlayer.ActorNumber
                }
            };

            PhotonNetwork.NetworkingClient.OpRaiseEvent(200, rpcFilterByViewId, raiseEventOptions, SendOptions.SendReliable);
        }
    }
}
