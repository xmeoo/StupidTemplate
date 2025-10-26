using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class Rig
    {
        static GameObject lOrb;
        static GameObject rOrb;

        // Store original positions for spaz effects
        private static Vector3 originalLeftHandPos;
        private static Vector3 originalRightHandPos;
        private static bool spazInitialized = false;

        public static void Ghost()
        {
            if (ControllerInputPoller.instance.rightControllerSecondaryButton)
            {
                GorillaTagger.Instance.offlineVRRig.enabled = false;
                DrawHandOrbs();
            }
            else
            {
                GorillaTagger.Instance.offlineVRRig.enabled = true;
                DestroyHandOrbs();
            }
        }

        public static void Inviz()
        {
            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1f)
            {
                GorillaTagger.Instance.offlineVRRig.headBodyOffset.y = -100f;
                DrawHandOrbs();
            }
            else
            {
                GorillaTagger.Instance.offlineVRRig.headBodyOffset.y = 0f;
                DestroyHandOrbs();
            }
        }

        public static void SpinHeadY()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y += 10f;
        }

        public static void SpinHeadX()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x += 10f;
        }

        public static void SpinHeadZ()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z += 10f;
        }

        public static void BackwardsHead()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x = 180f;
        }

        public static void SidewaysHead()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = 90f;
        }

        public static void UpsideDownHead()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y = 180f;
        }

        // SPAZ MODS
        public static void SpazRig()
        {
            // Spaz entire rig with random offsets
            GorillaTagger.Instance.offlineVRRig.transform.position += new Vector3(
                UnityEngine.Random.Range(-0.05f, 0.05f),
                UnityEngine.Random.Range(-0.05f, 0.05f),
                UnityEngine.Random.Range(-0.05f, 0.05f)
            );

            GorillaTagger.Instance.offlineVRRig.transform.rotation *= Quaternion.Euler(
                UnityEngine.Random.Range(-5f, 5f),
                UnityEngine.Random.Range(-5f, 5f),
                UnityEngine.Random.Range(-5f, 5f)
            );
        }

        public static void SpazHead()
        {
            // Rapidly randomize head rotation
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x = UnityEngine.Random.Range(-30f, 30f);
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y = UnityEngine.Random.Range(-30f, 30f);
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = UnityEngine.Random.Range(-30f, 30f);
        }

        public static void SpazHeadX()
        {
            // Spaz head on X axis only
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x = UnityEngine.Random.Range(-45f, 45f);
        }

        public static void SpazHeadY()
        {
            // Spaz head on Y axis only
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y = UnityEngine.Random.Range(-45f, 45f);
        }

        public static void SpazHeadZ()
        {
            // Spaz head on Z axis only
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = UnityEngine.Random.Range(-45f, 45f);
        }

        public static void SpazHands()
        {
            // Spaz both hands with random position offsets
            if (!spazInitialized)
            {
                originalLeftHandPos = GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset;
                originalRightHandPos = GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset;
                spazInitialized = true;
            }

            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset = originalLeftHandPos + new Vector3(
                UnityEngine.Random.Range(-0.2f, 0.2f),
                UnityEngine.Random.Range(-0.2f, 0.2f),
                UnityEngine.Random.Range(-0.2f, 0.2f)
            );

            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset = originalRightHandPos + new Vector3(
                UnityEngine.Random.Range(-0.2f, 0.2f),
                UnityEngine.Random.Range(-0.2f, 0.2f),
                UnityEngine.Random.Range(-0.2f, 0.2f)
            );

            // Add rotation spaz
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = new Vector3(
                UnityEngine.Random.Range(-30f, 30f),
                UnityEngine.Random.Range(-30f, 30f),
                UnityEngine.Random.Range(-30f, 30f)
            );

            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = new Vector3(
                UnityEngine.Random.Range(-30f, 30f),
                UnityEngine.Random.Range(-30f, 30f),
                UnityEngine.Random.Range(-30f, 30f)
            );
        }

        public static void SpazLeftHand()
        {
            // Spaz left hand only
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset += new Vector3(
                UnityEngine.Random.Range(-0.15f, 0.15f),
                UnityEngine.Random.Range(-0.15f, 0.15f),
                UnityEngine.Random.Range(-0.15f, 0.15f)
            );

            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = new Vector3(
                UnityEngine.Random.Range(-40f, 40f),
                UnityEngine.Random.Range(-40f, 40f),
                UnityEngine.Random.Range(-40f, 40f)
            );
        }

        public static void SpazRightHand()
        {
            // Spaz right hand only
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset += new Vector3(
                UnityEngine.Random.Range(-0.15f, 0.15f),
                UnityEngine.Random.Range(-0.15f, 0.15f),
                UnityEngine.Random.Range(-0.15f, 0.15f)
            );

            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = new Vector3(
                UnityEngine.Random.Range(-40f, 40f),
                UnityEngine.Random.Range(-40f, 40f),
                UnityEngine.Random.Range(-40f, 40f)
            );
        }

        public static void SpazBody()
        {
            // Spaz the body offset
            GorillaTagger.Instance.offlineVRRig.headBodyOffset = new Vector3(
                UnityEngine.Random.Range(-0.3f, 0.3f),
                UnityEngine.Random.Range(-0.3f, 0.3f),
                UnityEngine.Random.Range(-0.3f, 0.3f)
            );
        }

        public static void IntenseSpaz()
        {
            // MAXIMUM CHAOS - spaz everything at once
            SpazHead();
            SpazHands();
            SpazBody();

            // Extra chaos on the entire rig
            GorillaTagger.Instance.offlineVRRig.transform.position += new Vector3(
                UnityEngine.Random.Range(-0.1f, 0.1f),
                UnityEngine.Random.Range(-0.1f, 0.1f),
                UnityEngine.Random.Range(-0.1f, 0.1f)
            );
        }

        // DISABLE METHODS
        public static void DisableSpazRig()
        {
            // Rig resets automatically when toggle is off
        }

        public static void DisableSpazHead()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset = Vector3.zero;
        }

        public static void DisableSpazHeadX()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x = 0f;
        }

        public static void DisableSpazHeadY()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y = 0f;
        }

        public static void DisableSpazHeadZ()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = 0f;
        }

        public static void DisableSpazHands()
        {
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = Vector3.zero;
            spazInitialized = false;
        }

        public static void DisableSpazLeftHand()
        {
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = Vector3.zero;
        }

        public static void DisableSpazRightHand()
        {
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = Vector3.zero;
        }

        public static void DisableSpazBody()
        {
            GorillaTagger.Instance.offlineVRRig.headBodyOffset = Vector3.zero;
        }

        public static void DisableIntenseSpaz()
        {
            // Reset everything
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.headBodyOffset = Vector3.zero;
            spazInitialized = false;
        }

        public static void DisableSpinHeadY()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.y = 0f;
        }

        public static void DisableSpinHeadX()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.x = 0f;
        }

        public static void DisableSpinHeadZ()
        {
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = 0f;
        }

        public static void ResetRig()
        {
            // Reset all offsets to normal
            GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingPositionOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.leftHand.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.rightHand.trackingRotationOffset = Vector3.zero;
            GorillaTagger.Instance.offlineVRRig.headBodyOffset = Vector3.zero;
            spazInitialized = false;
        }

        public static void DrawHandOrbs()
        {
            if (lOrb == null)
            {
                lOrb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                UnityEngine.Object.Destroy(lOrb.GetComponent<SphereCollider>());
                lOrb.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                lOrb.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
                lOrb.GetComponent<Renderer>().material.color = Settings.menuColor;
                lOrb.transform.SetParent(GorillaTagger.Instance.leftHandTransform);
                lOrb.transform.position = GorillaTagger.Instance.leftHandTransform.transform.position;
                lOrb.transform.rotation = GorillaTagger.Instance.leftHandTransform.transform.rotation;
                lOrb.transform.localPosition = Vector3.zero;
            }

            if (rOrb == null)
            {
                rOrb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                UnityEngine.Object.Destroy(rOrb.GetComponent<SphereCollider>());
                rOrb.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                rOrb.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
                rOrb.GetComponent<Renderer>().material.color = Settings.menuColor;
                rOrb.transform.SetParent(GorillaTagger.Instance.rightHandTransform);
                rOrb.transform.position = GorillaTagger.Instance.rightHandTransform.transform.position;
                rOrb.transform.rotation = GorillaTagger.Instance.rightHandTransform.transform.rotation;
                rOrb.transform.localPosition = Vector3.zero;
            }
        }

        public static void DestroyHandOrbs()
        {
            if (lOrb != null)
            {
                UnityEngine.Object.Destroy(lOrb);
                lOrb = null;
            }
            if (rOrb != null)
            {
                UnityEngine.Object.Destroy(rOrb);
                rOrb = null;
            }
        }
    }
}