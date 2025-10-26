
using StupidTemplate;
using StupidTemplate.Menu;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace StupidTemplate.Utilities
{
    public class Gunlib
    {
        public static RaycastHit nray;
        public static VRRig LockedPlayer;
        public static GameObject sphereObject;
        public static LineRenderer lineRenderer;
        public static PrimitiveType sphere;
        public static float lineThickness = 0.02f;

        private static readonly Color DustyBlue = new Color32(32, 50, 77, 255);
        private static readonly Color LightBlue = new Color32(60, 127, 206, 255);

        // Orbs and Rings
        private static bool orbsEnabled = false;
        private static bool ringsEnabled = false;
        private static GameObject[] orbs = new GameObject[5];
        private static GameObject[] rings = new GameObject[3];
        private static float orbOffset = 0f;

        private static readonly int springSegments = 200;
        private static readonly float springRadius = 0.05f;
        private static readonly float springCoils = 8f;
        private static float animationOffset = 0f;
        private static readonly float animationSpeed = 5f;

        public enum LineType
        {
            Straight,       // 0
            Spring,         // 1
            Wave,           // 2
            Zigzag,         // 3
            DoubleHelix,    // 4
            Spiral,         // 5
            Lightning,      // 6
            Pulse,          // 7
            Twisted,        // 8
            Chain,          // 9
            Ribbon,         // 10
            Dotted,         // 11
            TripleWave,     // 12
            Square,         // 13
            Sine3D,         // 14
            Fractal,        // 15
            DNA,            // 16
            Vortex,         // 17
            Helix,          // 18
            Tornado,        // 19
            Weave,          // 20
            Infinity,       // 21
            Dragon,         // 22
            Plasma,         // 23
            Galaxy,         // 24
            Neural,         // 25
            Butterfly,      // 26
            Flower,         // 27
            Heart,          // 28
            Star,           // 29
            Mobius,         // 30
            Trefoil,        // 31
            Rose,           // 32
            Lissajous,      // 33
            Epitrochoid,    // 34
            Cardioid        // 35
        }

        public static LineType currentLineType = LineType.Straight;
        private static int currentLineTypeIndex = 0;

        public static void CycleLineType()
        {
            currentLineTypeIndex++;
            if (currentLineTypeIndex > 15)
                currentLineTypeIndex = 0;

            currentLineType = (LineType)currentLineTypeIndex;

            // Update the button text
            string lineTypeName = GetCurrentLineTypeName();
            Main.GetIndex("Change Line []").overlapText = $"Change Line [{lineTypeName}]";

            // Force recreate pointer with new segment count
            if (lineRenderer != null)
            {
                UnityEngine.Object.Destroy(lineRenderer.gameObject);
                lineRenderer = null;
            }
            if (sphereObject != null)
            {
                UnityEngine.Object.Destroy(sphereObject);
                sphereObject = null;
            }
        }

        public static string GetCurrentLineTypeName()
        {
            return currentLineType.ToString();
        }

        public static void ToggleOrbs()
        {
            orbsEnabled = !orbsEnabled;

            if (!orbsEnabled)
            {
                // Clean up orbs
                for (int i = 0; i < orbs.Length; i++)
                {
                    if (orbs[i] != null)
                    {
                        UnityEngine.Object.Destroy(orbs[i]);
                        orbs[i] = null;
                    }
                }
                orbOffset = 0f;
            }
        }

        public static void ToggleRings()
        {
            ringsEnabled = !ringsEnabled;

            if (!ringsEnabled)
            {
                // Clean up rings
                for (int i = 0; i < rings.Length; i++)
                {
                    if (rings[i] != null)
                    {
                        UnityEngine.Object.Destroy(rings[i]);
                        rings[i] = null;
                    }
                }
            }
        }

        public static void Create(Action action, bool lockOn)
        {
            bool isDeviceActive = XRSettings.isDeviceActive;
            if (isDeviceActive)
            {
                Gunlib.StartVrGun(action, lockOn);
            }
            else
            {
                Gunlib.StartPcGun(action, lockOn);
            }
        }

        public static void StartVrGun(Action action, bool lockOn)
        {
            bool gripHeld = ControllerInputPoller.instance.rightGrab;
            bool triggerHeld = ControllerInputPoller.instance.rightControllerIndexFloat > 0.5f;
            bool flag = !gripHeld;
            if (flag)
            {
                Gunlib.Cleanup();
            }
            else
            {
                Physics.Raycast(GorillaTagger.Instance.rightHandTransform.position, -GorillaTagger.Instance.rightHandTransform.up, out Gunlib.nray, float.MaxValue);
                Gunlib.HandleGunLogic(action, lockOn, triggerHeld);
            }
        }

        public static void StartPcGun(Action action, bool lockOn)
        {
            bool rightMousePressed = Mouse.current.rightButton.isPressed;
            if (rightMousePressed)
            {
                GameObject gameObject = GameObject.Find("Shoulder Camera");
                Camera cam = (gameObject != null) ? gameObject.GetComponent<Camera>() : null;
                bool flag = cam == null;
                if (flag)
                {
                    cam = GorillaTagger.Instance.mainCamera.GetComponent<Camera>();
                }
                Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
                bool leftMousePressed = Mouse.current.leftButton.isPressed;
                Physics.Raycast(ray.origin, ray.direction, out Gunlib.nray, 100f);
                Gunlib.HandleGunLogic(action, lockOn, leftMousePressed);
            }
            else
            {
                Gunlib.Cleanup();
            }
        }

        private static void HandleGunLogic(Action action, bool lockOn, bool triggerHeld)
        {
            bool flag = Gunlib.sphereObject == null;
            if (flag)
            {
                Gunlib.CreatePointer();
            }

            // Update animation offset for rotating spring effect
            animationOffset += Time.deltaTime * animationSpeed;
            if (animationOffset > Mathf.PI * 2f)
            {
                animationOffset -= Mathf.PI * 2f;
            }

            Vector3 handPos = GorillaTagger.Instance.rightHandTransform.position;
            Vector3 targetPos = handPos;
            bool flag2 = lockOn && Gunlib.LockedPlayer != null;
            if (flag2)
            {
                targetPos = Gunlib.LockedPlayer.transform.position;
            }
            else
            {
                bool flag3 = Gunlib.nray.collider != null;
                if (flag3)
                {
                    targetPos = Gunlib.nray.point;
                }
            }
            Gunlib.sphereObject.transform.position = targetPos;

            // Update line based on current type
            UpdateLine(handPos, targetPos);

            // Update orbs if enabled
            if (orbsEnabled)
            {
                UpdateOrbs(handPos, targetPos);
            }

            // Update rings if enabled
            if (ringsEnabled)
            {
                UpdateRings(targetPos);
            }

            Color currentColor = triggerHeld ? Settings.menuColor : Settings.OutlineColor;
            Material lineMat = Gunlib.lineRenderer.material;
            lineMat.SetColor("_BaseColor", currentColor);
            lineMat.SetColor("_EmissionColor", currentColor);
            Material sphereMat = Gunlib.sphereObject.GetComponent<Renderer>().material;
            sphereMat.SetColor("_BaseColor", currentColor);
            sphereMat.SetColor("_EmissionColor", currentColor);
            if (triggerHeld)
            {
                bool flag4 = lockOn && Gunlib.LockedPlayer == null;
                if (flag4)
                {
                    Collider collider = Gunlib.nray.collider;
                    Gunlib.LockedPlayer = ((collider != null) ? collider.GetComponentInParent<VRRig>() : null);
                }
                action.Invoke();
            }
            else
            {
                bool flag5 = Gunlib.LockedPlayer != null;
                if (flag5)
                {
                    Gunlib.LockedPlayer = null;
                }
            }
        }

        private static void UpdateLine(Vector3 start, Vector3 end)
        {
            switch (currentLineType)
            {
                case LineType.Straight:
                    UpdateStraightLine(start, end);
                    break;
                case LineType.Spring:
                    UpdateSpringLine(start, end);
                    break;
                case LineType.Wave:
                    UpdateWaveLine(start, end);
                    break;
                case LineType.Zigzag:
                    UpdateZigzagLine(start, end);
                    break;
                case LineType.DoubleHelix:
                    UpdateDoubleHelixLine(start, end);
                    break;
                case LineType.Spiral:
                    UpdateSpiralLine(start, end);
                    break;
                case LineType.Lightning:
                    UpdateLightningLine(start, end);
                    break;
                case LineType.Pulse:
                    UpdatePulseLine(start, end);
                    break;
                case LineType.Twisted:
                    UpdateTwistedLine(start, end);
                    break;
                case LineType.Chain:
                    UpdateChainLine(start, end);
                    break;
                case LineType.Ribbon:
                    UpdateRibbonLine(start, end);
                    break;
                case LineType.Dotted:
                    UpdateDottedLine(start, end);
                    break;
                case LineType.TripleWave:
                    UpdateTripleWaveLine(start, end);
                    break;
                case LineType.Square:
                    UpdateSquareLine(start, end);
                    break;
                case LineType.Sine3D:
                    UpdateSine3DLine(start, end);
                    break;
                case LineType.Fractal:
                    UpdateFractalLine(start, end);
                    break;
                case LineType.DNA:
                    UpdateDNALine(start, end);
                    break;
                case LineType.Vortex:
                    UpdateVortexLine(start, end);
                    break;
                case LineType.Helix:
                    UpdateHelixLine(start, end);
                    break;
                case LineType.Tornado:
                    UpdateTornadoLine(start, end);
                    break;
                case LineType.Weave:
                    UpdateWeaveLine(start, end);
                    break;
                case LineType.Infinity:
                    UpdateInfinityLine(start, end);
                    break;
                case LineType.Dragon:
                    UpdateDragonLine(start, end);
                    break;
                case LineType.Plasma:
                    UpdatePlasmaLine(start, end);
                    break;
                case LineType.Galaxy:
                    UpdateGalaxyLine(start, end);
                    break;
                case LineType.Neural:
                    UpdateNeuralLine(start, end);
                    break;
                case LineType.Butterfly:
                    UpdateButterflyLine(start, end);
                    break;
                case LineType.Flower:
                    UpdateFlowerLine(start, end);
                    break;
                case LineType.Heart:
                    UpdateHeartLine(start, end);
                    break;
                case LineType.Star:
                    UpdateStarLine(start, end);
                    break;
                case LineType.Mobius:
                    UpdateMobiusLine(start, end);
                    break;
                case LineType.Trefoil:
                    UpdateTrefoilLine(start, end);
                    break;
                case LineType.Rose:
                    UpdateRoseLine(start, end);
                    break;
                case LineType.Lissajous:
                    UpdateLissajousLine(start, end);
                    break;
                case LineType.Epitrochoid:
                    UpdateEpitrochoidLine(start, end);
                    break;
                case LineType.Cardioid:
                    UpdateCardioidLine(start, end);
                    break;

            }
        }

        private static void UpdateStraightLine(Vector3 start, Vector3 end)
        {
            Gunlib.lineRenderer.SetPosition(0, start);
            Gunlib.lineRenderer.SetPosition(1, end);
        }

        private static void UpdateSpringLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * springRadius;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateWaveLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float wave = Mathf.Sin((t * springCoils * Mathf.PI * 2f) + animationOffset) * springRadius * 2f;

                Vector3 offset = right * wave;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateZigzagLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float zigzag = (Mathf.Floor((t * springCoils * 2f) + (animationOffset / Mathf.PI)) % 2 == 0 ? 1f : -1f) * springRadius * 2f;

                Vector3 offset = right * zigzag;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateDoubleHelixLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;

                // Create two intertwined helixes
                float helixSelect = Mathf.Sin(t * springSegments * 0.5f);
                float offsetMultiplier = helixSelect > 0 ? 1f : -1f;

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * springRadius * 1.5f * offsetMultiplier;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateSpiralLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;
                float radius = springRadius * (1f + t * 2f); // Expanding radius

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateLightningLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Random-looking offset using sine waves
                float randomX = Mathf.Sin(t * 50f + animationOffset * 10f) * springRadius * 3f;
                float randomY = Mathf.Cos(t * 37f + animationOffset * 8f) * springRadius * 3f;

                Vector3 offset = right * randomX + up * randomY;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdatePulseLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Pulsing wave effect
                float pulse = Mathf.Sin((t - animationOffset * 0.5f) * Mathf.PI * 2f * springCoils);
                float wave = pulse * springRadius * 2f;

                Vector3 offset = right * wave;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateTwistedLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 4f) + animationOffset;

                // Twisted ribbon effect
                Vector3 offset = (Mathf.Cos(angle) * right) * springRadius * 2f;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateChainLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Chain link drooping effect
                float droop = Mathf.Sin(t * Mathf.PI) * springRadius * 2f;
                float wave = Mathf.Sin((t * springCoils * Mathf.PI * 4f) + animationOffset) * springRadius * 0.5f;

                Vector3 position = start + direction * t + Vector3.down * droop + Vector3.right * wave;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateRibbonLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI) + animationOffset;

                // Flowing ribbon
                Vector3 offset = up * Mathf.Sin(angle) * springRadius * 2f + right * Mathf.Cos(angle * 2f) * springRadius;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateDottedLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Create gaps in the line
                float dotPattern = Mathf.Sin((t * springCoils * 10f) + animationOffset * 5f);
                float scale = dotPattern > 0.5f ? 1f : 0.01f; // Very small when "off"

                Vector3 position = start + direction * t;

                // Offset dots slightly to create visible pattern
                if (scale < 0.1f)
                {
                    position += Vector3.up * 100f; // Move off-screen
                }

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateTripleWaveLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Three overlapping waves
                float wave1 = Mathf.Sin((t * springCoils * Mathf.PI * 2f) + animationOffset) * springRadius;
                float wave2 = Mathf.Sin((t * springCoils * Mathf.PI * 2f * 1.5f) + animationOffset) * springRadius * 0.7f;
                float wave3 = Mathf.Sin((t * springCoils * Mathf.PI * 2f * 0.5f) + animationOffset) * springRadius * 1.3f;

                Vector3 offset = right * (wave1 + wave2) + up * wave3;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateSquareLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Square wave pattern
                float squareValue = Mathf.Sign(Mathf.Sin((t * springCoils * Mathf.PI * 2f) + animationOffset));
                float wave = squareValue * springRadius * 2f;

                Vector3 offset = right * wave;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateSine3DLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;

                // 3D sine wave
                float x = Mathf.Sin(angle) * springRadius * 2f;
                float y = Mathf.Sin(angle * 1.5f + Mathf.PI * 0.5f) * springRadius * 2f;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateFractalLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Multiple frequency sine waves combined
                float fractal = 0f;
                fractal += Mathf.Sin((t * 10f + animationOffset) * Mathf.PI * 2f) * springRadius * 0.5f;
                fractal += Mathf.Sin((t * 20f + animationOffset * 1.3f) * Mathf.PI * 2f) * springRadius * 0.3f;
                fractal += Mathf.Sin((t * 40f + animationOffset * 0.7f) * Mathf.PI * 2f) * springRadius * 0.2f;

                Vector3 offset = (right * fractal) + (up * fractal * 0.5f);
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateDNALine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;

                // Two strands with connecting bridges
                int strand = i % 40 < 20 ? 1 : -1;
                float bridgeFactor = Mathf.SmoothStep(0f, 1f, (i % 20) / 20f);

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * springRadius * 1.2f * strand;
                offset *= Mathf.Lerp(1f, 0.3f, Mathf.PingPong((i % 20) / 10f, 1f));

                Vector3 position = start + direction * t + offset;
                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateVortexLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 4f) + animationOffset * 2f;

                // Expanding and contracting vortex
                float radiusMultiplier = Mathf.Sin(t * Mathf.PI) * (1f + Mathf.Sin(animationOffset * 2f) * 0.3f);
                float radius = springRadius * 2.5f * radiusMultiplier;

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateHelixLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 2f) + animationOffset;

                // Smooth triple helix
                float helix1 = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up).magnitude;
                float helix2 = (Mathf.Cos(angle + Mathf.PI * 2f / 3f) * right + Mathf.Sin(angle + Mathf.PI * 2f / 3f) * up).magnitude;
                float helix3 = (Mathf.Cos(angle + Mathf.PI * 4f / 3f) * right + Mathf.Sin(angle + Mathf.PI * 4f / 3f) * up).magnitude;

                float helixSelect = Mathf.Sin(i * Mathf.PI * 3f / springSegments);
                float selectedHelix = helixSelect > 0.33f ? (helixSelect > 0.66f ? helix3 : helix2) : helix1;

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * springRadius * 1.5f;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateTornadoLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * springCoils * Mathf.PI * 3f) + animationOffset * 3f;

                // Tornado shape - wider at top and bottom, narrow in middle
                float tornadoShape = 1f - Mathf.Abs(Mathf.Sin(t * Mathf.PI));
                float radius = springRadius * 2f * (0.5f + tornadoShape);

                Vector3 offset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * radius;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateWeaveLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Weaving pattern - over and under
                float weaveX = Mathf.Sin((t * springCoils * Mathf.PI * 4f) + animationOffset) * springRadius * 1.5f;
                float weaveY = Mathf.Cos((t * springCoils * Mathf.PI * 4f) + animationOffset + Mathf.PI * 0.5f) * springRadius * 1.5f;

                // Add depth to weave
                float depth = Mathf.Sin(t * springCoils * Mathf.PI * 8f) * springRadius * 0.3f;

                Vector3 offset = right * weaveX + up * weaveY + forward * depth;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateInfinityLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Infinity symbol (lemniscate)
                float scale = springRadius * 3f;
                float x = Mathf.Sin(angle) * scale / (1f + Mathf.Pow(Mathf.Cos(angle), 2f));
                float y = Mathf.Sin(angle) * Mathf.Cos(angle) * scale / (1f + Mathf.Pow(Mathf.Cos(angle), 2f));

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateDragonLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Dragon curve approximation with smooth sine waves
                float wave1 = Mathf.Sin((t * 20f + animationOffset * 2f) * Mathf.PI) * springRadius * 2f;
                float wave2 = Mathf.Sin((t * 13f - animationOffset * 1.5f) * Mathf.PI) * springRadius * 1.5f;
                float wave3 = Mathf.Sin((t * 7f + animationOffset) * Mathf.PI) * springRadius;

                Vector3 offset = right * (wave1 + wave2 * 0.5f) + up * (wave2 + wave3 * 0.5f);
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdatePlasmaLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Plasma effect - multiple frequency interference
                float plasma = 0f;
                plasma += Mathf.Sin((t * 10f + animationOffset * 3f) * Mathf.PI);
                plasma += Mathf.Sin((t * 15f - animationOffset * 2f) * Mathf.PI);
                plasma += Mathf.Sin((t * 8f + animationOffset * 4f) * Mathf.PI);
                plasma *= springRadius * 0.8f;

                float plasma2 = Mathf.Sin((t * 12f + animationOffset * 2.5f + Mathf.PI * 0.5f) * Mathf.PI) * springRadius * 0.6f;

                Vector3 offset = right * plasma + up * plasma2;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateGalaxyLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Spiral galaxy arms
                float spiralAngle = (t * Mathf.PI * 6f) + animationOffset;
                float spiralRadius = springRadius * 3f * t;

                // Add wobble to arms
                float wobble = Mathf.Sin(spiralAngle * 3f) * springRadius * 0.5f;
                spiralRadius += wobble;

                float x = Mathf.Cos(spiralAngle) * spiralRadius;
                float y = Mathf.Sin(spiralAngle) * spiralRadius;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateNeuralLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);

                // Neural network branching effect
                float branch1 = Mathf.Sin((t * 25f + animationOffset * 5f) * Mathf.PI) * springRadius;
                float branch2 = Mathf.Sin((t * 17f - animationOffset * 3f + 1f) * Mathf.PI) * springRadius;
                float branch3 = Mathf.Sin((t * 31f + animationOffset * 4f + 2f) * Mathf.PI) * springRadius * 0.5f;

                // Pulse through branches
                float pulse = Mathf.Sin((t * 5f - animationOffset * 2f) * Mathf.PI);
                float pulseMultiplier = Mathf.Max(0.3f, pulse);

                Vector3 offset = (right * (branch1 + branch3) + up * (branch2 + branch3)) * pulseMultiplier;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateButterflyLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Butterfly curve (polar form)
                float r = Mathf.Exp(Mathf.Cos(angle)) - 2f * Mathf.Cos(4f * angle) + Mathf.Pow(Mathf.Sin(angle / 12f), 5f);
                r *= springRadius * 0.3f;

                float x = Mathf.Sin(angle) * r;
                float y = Mathf.Cos(angle) * r;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateFlowerLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Flower pattern with petals
                int petals = 6;
                float r = springRadius * 2f * (1f + 0.5f * Mathf.Cos(petals * angle));

                float x = Mathf.Cos(angle) * r;
                float y = Mathf.Sin(angle) * r;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateHeartLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset - Mathf.PI;

                // Parametric heart curve
                float x = 16f * Mathf.Pow(Mathf.Sin(angle), 3f);
                float y = 13f * Mathf.Cos(angle) - 5f * Mathf.Cos(2f * angle) - 2f * Mathf.Cos(3f * angle) - Mathf.Cos(4f * angle);

                x *= springRadius * 0.08f;
                y *= springRadius * 0.08f;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateStarLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Five-pointed star
                int points = 5;
                float innerRadius = springRadius * 1.5f;
                float outerRadius = springRadius * 3f;

                float r = (Mathf.Floor((angle / (Mathf.PI * 2f)) * points * 2f) % 2f == 0f) ? outerRadius : innerRadius;
                r = Mathf.Lerp(r, (outerRadius + innerRadius) * 0.5f, Mathf.SmoothStep(0f, 1f, (angle / (Mathf.PI * 2f) * points * 2f) % 1f));

                float x = Mathf.Cos(angle) * r;
                float y = Mathf.Sin(angle) * r;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateMobiusLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Mobius strip projection
                float u = angle;
                float v = Mathf.Sin(angle * 2f) * springRadius * 0.5f;

                float x = (1f + v * Mathf.Cos(u * 0.5f)) * Mathf.Cos(u) * springRadius * 2f;
                float y = (1f + v * Mathf.Cos(u * 0.5f)) * Mathf.Sin(u) * springRadius * 2f;
                float z = v * Mathf.Sin(u * 0.5f) * springRadius;

                Vector3 offset = right * x + up * y + forward * z * 0.5f;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateTrefoilLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Trefoil knot
                float x = Mathf.Sin(angle) + 2f * Mathf.Sin(2f * angle);
                float y = Mathf.Cos(angle) - 2f * Mathf.Cos(2f * angle);
                float z = -Mathf.Sin(3f * angle);

                x *= springRadius * 0.5f;
                y *= springRadius * 0.5f;
                z *= springRadius * 0.5f;

                Vector3 offset = right * x + up * y + forward * z;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateRoseLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Rose curve (rhodonea curve)
                float k = 7f / 3f; // Creates interesting petal pattern
                float r = springRadius * 2.5f * Mathf.Cos(k * angle);

                float x = r * Mathf.Cos(angle);
                float y = r * Mathf.Sin(angle);

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateLissajousLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Lissajous curve with different frequencies
                float A = 3f;
                float B = 4f;
                float delta = Mathf.PI * 0.5f;

                float x = Mathf.Sin(A * angle + delta) * springRadius * 2.5f;
                float y = Mathf.Sin(B * angle) * springRadius * 2.5f;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateEpitrochoidLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Epitrochoid (Spirograph-like pattern)
                float R = 5f;  // Fixed circle radius
                float r = 3f;  // Rolling circle radius
                float d = 5f;  // Distance from center

                float x = (R + r) * Mathf.Cos(angle) - d * Mathf.Cos(((R + r) / r) * angle);
                float y = (R + r) * Mathf.Sin(angle) - d * Mathf.Sin(((R + r) / r) * angle);

                x *= springRadius * 0.15f;
                y *= springRadius * 0.15f;

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }

        private static void UpdateCardioidLine(Vector3 start, Vector3 end)
        {
            Vector3 direction = end - start;
            Vector3 forward = direction.normalized;

            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < springSegments; i++)
            {
                float t = i / (float)(springSegments - 1);
                float angle = (t * Mathf.PI * 2f) + animationOffset;

                // Cardioid (heart-shaped curve)
                float a = springRadius * 2f;
                float r = a * (1f - Mathf.Cos(angle));

                float x = r * Mathf.Cos(angle);
                float y = r * Mathf.Sin(angle);

                Vector3 offset = right * x + up * y;
                Vector3 position = start + direction * t + offset;

                Gunlib.lineRenderer.SetPosition(i, position);
            }
        }
        private static void UpdateOrbs(Vector3 start, Vector3 end)
        {
            orbOffset += Time.deltaTime * 2f;
            if (orbOffset > 1f)
            {
                orbOffset -= 1f;
            }

            Vector3 direction = end - start;
            float distance = direction.magnitude;

            Vector3 forward = direction.normalized;
            Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
            if (right.magnitude < 0.1f)
            {
                right = Vector3.Cross(forward, Vector3.right).normalized;
            }
            Vector3 up = Vector3.Cross(forward, right).normalized;

            for (int i = 0; i < orbs.Length; i++)
            {
                // Create orb if it doesn't exist
                if (orbs[i] == null)
                {
                    orbs[i] = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    UnityEngine.Object.Destroy(orbs[i].GetComponent<Collider>());
                    orbs[i].transform.localScale = Vector3.one * 0.08f;

                    Material mat = new Material(Shader.Find("GorillaTag/UberShader"));
                    mat.SetColor("_BaseColor", Settings.menuColor);
                    mat.SetColor("_EmissionColor", Settings.menuColor);
                    mat.EnableKeyword("_EMISSION");
                    orbs[i].GetComponent<Renderer>().material = mat;
                }

                // Calculate position along line
                float spacing = 1f / orbs.Length;
                float t = (orbOffset + (i * spacing)) % 1f;

                // Circular motion around the line
                float angle = Time.time * 3f + (i * Mathf.PI * 2f / orbs.Length);
                float circleRadius = 0.05f;
                Vector3 circleOffset = (Mathf.Cos(angle) * right + Mathf.Sin(angle) * up) * circleRadius;

                Vector3 position = start + direction * t + circleOffset;
                orbs[i].transform.position = position;

                // Update color
                Material orbMat = orbs[i].GetComponent<Renderer>().material;
                orbMat.SetColor("_BaseColor", Settings.menuColor);
                orbMat.SetColor("_EmissionColor", Settings.menuColor);
            }
        }

        private static void UpdateRings(Vector3 position)
        {
            for (int i = 0; i < rings.Length; i++)
            {
                // Create ring if it doesn't exist
                if (rings[i] == null)
                {
                    rings[i] = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    UnityEngine.Object.Destroy(rings[i].GetComponent<Collider>());
                    rings[i].transform.localScale = new Vector3(0.3f, 0.01f, 0.3f);

                    Material mat = new Material(Shader.Find("GorillaTag/UberShader"));
                    mat.SetColor("_BaseColor", Settings.OutlineColor);
                    mat.SetColor("_EmissionColor", Settings.OutlineColor);
                    mat.EnableKeyword("_EMISSION");
                    rings[i].GetComponent<Renderer>().material = mat;
                }

                // Pulsing animation with offset for each ring
                float timeOffset = i * 0.5f;
                float scale = 0.2f + Mathf.PingPong(Time.time * 1.5f + timeOffset, 0.4f);
                rings[i].transform.localScale = new Vector3(scale, 0.01f, scale);

                // Position at pointer with slight offset
                rings[i].transform.position = position + Vector3.up * (i * 0.05f - 0.05f);
                rings[i].transform.rotation = Quaternion.Euler(90f, Time.time * 30f + (i * 120f), 0f);

                // Update color with pulsing alpha effect
                Material ringMat = rings[i].GetComponent<Renderer>().material;
                Color ringColor = Settings.OutlineColor;
                float alpha = 0.3f + Mathf.PingPong(Time.time * 2f + timeOffset, 0.5f);
                ringColor.a = alpha;
                ringMat.SetColor("_BaseColor", ringColor);
                ringMat.SetColor("_EmissionColor", ringColor);
            }
        }

        private static void CreatePointer()
        {
            Gunlib.sphereObject = GameObject.CreatePrimitive(sphere);
            UnityEngine.Object.Destroy(Gunlib.sphereObject.GetComponent<Collider>());
            Gunlib.sphereObject.transform.localScale = Vector3.one * 0.1f;
            Material mat = new Material(Shader.Find("GorillaTag/UberShader"));
            mat.SetColor("_BaseColor", Gunlib.DustyBlue);
            mat.SetColor("_EmissionColor", Gunlib.DustyBlue);
            mat.EnableKeyword("_EMISSION");
            Gunlib.sphereObject.GetComponent<Renderer>().material = mat;

            Gunlib.lineRenderer = new GameObject("GunLibLine").AddComponent<LineRenderer>();

            // Set position count based on line type
            if (currentLineType == LineType.Straight)
            {
                Gunlib.lineRenderer.positionCount = 2;
            }
            else
            {
                Gunlib.lineRenderer.positionCount = springSegments;
            }

            Gunlib.lineRenderer.startWidth = lineThickness;
            Gunlib.lineRenderer.endWidth = lineThickness;
            Gunlib.lineRenderer.numCornerVertices = 20;
            Gunlib.lineRenderer.numCapVertices = 20;
            Gunlib.lineRenderer.useWorldSpace = true;
            Gunlib.lineRenderer.alignment = LineAlignment.View;
            Gunlib.lineRenderer.textureMode = LineTextureMode.Stretch;
            Gunlib.lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Gunlib.lineRenderer.receiveShadows = false;
            Material lineMat = new Material(Shader.Find("GorillaTag/UberShader"));
            lineMat.SetColor("_BaseColor", Gunlib.DustyBlue);
            lineMat.SetColor("_EmissionColor", Gunlib.DustyBlue);
            lineMat.EnableKeyword("_EMISSION");
            Gunlib.lineRenderer.material = lineMat;
        }

        private static void Cleanup()
        {
            bool flag = Gunlib.sphereObject != null;
            if (flag)
            {
                UnityEngine.Object.Destroy(Gunlib.sphereObject);
            }
            bool flag2 = Gunlib.lineRenderer != null;
            if (flag2)
            {
                UnityEngine.Object.Destroy(Gunlib.lineRenderer.gameObject);
            }

            for (int i = 0; i < orbs.Length; i++)
            {
                if (orbs[i] != null)
                {
                    UnityEngine.Object.Destroy(orbs[i]);
                    orbs[i] = null;
                }
            }

            for (int i = 0; i < rings.Length; i++)
            {
                if (rings[i] != null)
                {
                    UnityEngine.Object.Destroy(rings[i]);
                    rings[i] = null;
                }
            }

            Gunlib.sphereObject = null;
            Gunlib.lineRenderer = null;
            Gunlib.LockedPlayer = null;
            animationOffset = 0f;
            orbOffset = 0f;
        }
    }
}