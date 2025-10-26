using BepInEx;
using GorillaGameModes;
using GorillaLocomotion;
using StupidTemplate.Utilities;
using UnityEngine;
using System.Collections;

namespace StupidTemplate.Mods.Categories
{
    internal class TagMods
    {
        private static MeshCollider[] cachedMeshColliders;
        private static bool collidersDisabled = false;
        private static bool collidersDisabledSelf = false;
        private static float lastRandomTagTime = 0f;
        private static float randomTagCooldown = 0.5f;
        private static bool isTagging = false;

        // Helper method to safely tag a player
        private static void SafeTag(VRRig target)
        {
            if (target == null || isTagging) return;

            isTagging = true;
            Vector3 originalPos = GorillaTagger.Instance.offlineVRRig.transform.position;

            try
            {
                GorillaTagger.Instance.offlineVRRig.enabled = false;
                GorillaTagger.Instance.offlineVRRig.transform.position = target.headConstraint.transform.position;

                // Small delay before reporting tag
                GorillaTagger.Instance.StartCoroutine(ReportTagDelayed(target, originalPos));
            }
            catch
            {
                // If anything fails, restore state
                GorillaTagger.Instance.offlineVRRig.transform.position = originalPos;
                GorillaTagger.Instance.offlineVRRig.enabled = true;
                isTagging = false;
            }
        }

        private static IEnumerator ReportTagDelayed(VRRig target, Vector3 originalPos)
        {
            yield return new WaitForSeconds(0.1f);

            GameMode.ReportTag(target.OwningNetPlayer);

            yield return new WaitForSeconds(0.1f);

            // Restore position and enable
            GorillaTagger.Instance.offlineVRRig.transform.position = originalPos;
            GorillaTagger.Instance.offlineVRRig.enabled = true;
            isTagging = false;
        }

        public static void TagAll()
        {
            // Always ensure VRRig is enabled when not actively tagging
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1 || UnityInput.Current.GetKey(KeyCode.F))
            {
                foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
                {
                    if (vrrig != GorillaTagger.Instance.offlineVRRig && vrrig != null)
                    {
                        if (!vrrig.mainSkin.material.name.Contains("fected"))
                        {
                            SafeTag(vrrig);
                            break; // Only tag one at a time
                        }
                    }
                }
            }
            Safety.StupidRPC();
        }

        public static void TagSelf()
        {
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1 || UnityInput.Current.GetKey(KeyCode.R))
            {
                foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
                {
                    if (vrrig != GorillaTagger.Instance.offlineVRRig && vrrig != null)
                    {
                        if (vrrig.mainSkin.material.name.Contains("fected"))
                        {
                            SafeTag(vrrig);
                            break;
                        }
                    }
                }
            }
            Safety.StupidRPC();
        }

        public static void TagGun()
        {
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            Gunlib.Create(delegate
            {
                if (Gunlib.LockedPlayer != null && Gunlib.LockedPlayer != GorillaTagger.Instance.offlineVRRig)
                {
                    if (!Gunlib.LockedPlayer.mainSkin.material.name.Contains("fected"))
                    {
                        SafeTag(Gunlib.LockedPlayer);
                    }
                }
                Safety.StupidRPC();
            }, true);
        }

        public static void TagAura(float radius = 3f)
        {
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            Vector3 playerPosition = GorillaTagger.Instance.offlineVRRig.transform.position;

            foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
            {
                if (vrrig != GorillaTagger.Instance.offlineVRRig && vrrig != null)
                {
                    float distance = Vector3.Distance(playerPosition, vrrig.transform.position);

                    if (distance <= radius && !vrrig.mainSkin.material.name.Contains("fected"))
                    {
                        SafeTag(vrrig);
                        break;
                    }
                }
            }
            Safety.StupidRPC();
        }

        public static void TagRandom()
        {
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1 || UnityInput.Current.GetKey(KeyCode.T))
            {
                if (Time.time - lastRandomTagTime < randomTagCooldown)
                {
                    return;
                }

                var untaggedPlayers = new System.Collections.Generic.List<VRRig>();

                foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
                {
                    if (vrrig != GorillaTagger.Instance.offlineVRRig && vrrig != null && !vrrig.mainSkin.material.name.Contains("fected"))
                    {
                        untaggedPlayers.Add(vrrig);
                    }
                }

                if (untaggedPlayers.Count > 0)
                {
                    VRRig randomRig = untaggedPlayers[Random.Range(0, untaggedPlayers.Count)];
                    SafeTag(randomRig);
                    lastRandomTagTime = Time.time;
                }
            }
            Safety.StupidRPC();
        }

        public static void TagTouch(float touchDistance = 0.5f)
        {
            if (!isTagging)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
            }

            Vector3 playerPosition = GorillaTagger.Instance.offlineVRRig.transform.position;

            foreach (VRRig vrrig in GorillaParent.instance.vrrigs)
            {
                if (vrrig != GorillaTagger.Instance.offlineVRRig && vrrig != null)
                {
                    float distance = Vector3.Distance(playerPosition, vrrig.transform.position);

                    if (distance <= touchDistance && !vrrig.mainSkin.material.name.Contains("fected"))
                    {
                        SafeTag(vrrig);
                        break;
                    }
                }
            }
            Safety.StupidRPC();
        }
    }
}