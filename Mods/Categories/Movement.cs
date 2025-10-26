using GorillaLocomotion;
using UnityEngine;
using StupidTemplate;
using BepInEx;
using UnityEngine.InputSystem;
using Photon.Voice;
using StupidTemplate.Utilities;

namespace StupidTemplate.Mods.Categories
{
    internal class Movement
    {
        static GameObject ball;
        public static float flySpeed = 6f;
        public static float boostSpeed = 8f;

        static GameObject lplat = null;
        static GameObject rplat = null;

        public static float teleportDistance = 10f;
        public static float wallRunSpeed = 8f;
        public static float grappleSpeed = 15f;
        public static float dashSpeed = 20f;
        public static float magnetRange = 5f;
        public static float subThingy;
        public static float subThingyZ;
        public static float startX = -1f;
        public static float startY = -1f;

        private static bool isDashing = false;
        private static float dashTimer = 0f;
        private static Vector3 dashDirection;
        private static LineRenderer grappleLine = null;
        private static GameObject checkpoint = null;
        private static Vector3 checkpointPos;
        private static float lastPullTime = 0;
        private static float pullCooldown = 0;
        private static float pullDistance = 0.2f;

        public static void Platforms()
        {
            if (ControllerInputPoller.instance.leftControllerGripFloat > 0.1f && lplat == null)
            {
                lplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lplat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                lplat.transform.position = GTPlayer.Instance.leftControllerTransform.transform.position;
                lplat.transform.rotation = GTPlayer.Instance.leftControllerTransform.transform.rotation;

                Renderer rend = lplat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = Settings.menuColor;

                GameObject outline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                outline.transform.localScale = new Vector3(0.03f, 0.32f, 0.32f);
                outline.transform.position = lplat.transform.position;
                outline.transform.rotation = lplat.transform.rotation;
                outline.transform.parent = lplat.transform;
                Object.Destroy(outline.GetComponent<Collider>());

                Renderer outlineRend = outline.GetComponent<Renderer>();
                outlineRend.material.shader = Shader.Find("GorillaTag/UberShader");
                outlineRend.material.color = Settings.OutlineColor;
            }
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.1f && rplat == null)
            {
                rplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rplat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                rplat.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
                rplat.transform.rotation = GTPlayer.Instance.rightControllerTransform.transform.rotation;

                Renderer rend = rplat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = Settings.menuColor;

                GameObject outline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                outline.transform.localScale = new Vector3(0.03f, 0.32f, 0.32f);
                outline.transform.position = rplat.transform.position;
                outline.transform.rotation = rplat.transform.rotation;
                outline.transform.parent = rplat.transform;
                Object.Destroy(outline.GetComponent<Collider>());

                Renderer outlineRend = outline.GetComponent<Renderer>();
                outlineRend.material.shader = Shader.Find("GorillaTag/UberShader");
                outlineRend.material.color = Settings.OutlineColor;
            }
            if (ControllerInputPoller.instance.rightControllerGripFloat < 0.1f && rplat != null)
            {
                Object.Destroy(rplat);
                rplat = null;
            }
            if (ControllerInputPoller.instance.leftControllerGripFloat < 0.1f && lplat != null)
            {
                Object.Destroy(lplat);
                lplat = null;
            }
        }

        public static void InvizPlatforms()
        {
            if (ControllerInputPoller.instance.leftControllerGripFloat > 0.1f && lplat == null)
            {
                lplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lplat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                lplat.transform.position = GTPlayer.Instance.leftControllerTransform.transform.position;
                lplat.transform.rotation = GTPlayer.Instance.leftControllerTransform.transform.rotation;

                Renderer rend = lplat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("UI/Default");
                rend.material.color = Color.clear;
            }
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.1f && rplat == null)
            {
                rplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rplat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                rplat.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
                rplat.transform.rotation = GTPlayer.Instance.rightControllerTransform.transform.rotation;

                Renderer rend = rplat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("UI/Default");
                rend.material.color = Color.clear;
            }
            if (ControllerInputPoller.instance.rightControllerGripFloat < 0.1f && rplat != null)
            {
                Object.Destroy(rplat);
                rplat = null;
            }
            if (ControllerInputPoller.instance.leftControllerGripFloat < 0.1f && lplat != null)
            {
                Object.Destroy(lplat);
                lplat = null;
            }
        }

        public static void Frozone()
        {
            if (ControllerInputPoller.instance.leftControllerGripFloat > 0.1f)
            {
                GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                plat.transform.position = GTPlayer.Instance.leftControllerTransform.transform.position;
                plat.transform.rotation = GTPlayer.Instance.leftControllerTransform.transform.rotation;
                plat.AddComponent<GorillaSurfaceOverride>().overrideIndex = 61;

                Renderer rend = plat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = Settings.menuColor;

                GameObject outline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                outline.transform.localScale = new Vector3(0.03f, 0.32f, 0.32f);
                outline.transform.position = plat.transform.position;
                outline.transform.rotation = plat.transform.rotation;
                Object.Destroy(outline.GetComponent<Collider>());

                Renderer outlineRend = outline.GetComponent<Renderer>();
                outlineRend.material.shader = Shader.Find("GorillaTag/UberShader");
                outlineRend.material.color = Settings.OutlineColor;

                FrozoneBlock block = plat.AddComponent<FrozoneBlock>();
                block.outline = outline;
                block.startTime = Time.time;
                block.startColor = Settings.menuColor;
                block.outlineStartColor = Settings.OutlineColor;
            }
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.1f)
            {
                GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plat.transform.localScale = new Vector3(0.025f, 0.4f, 0.4f);
                plat.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
                plat.transform.rotation = GTPlayer.Instance.rightControllerTransform.transform.rotation;
                plat.AddComponent<GorillaSurfaceOverride>().overrideIndex = 61;

                Renderer rend = plat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = Settings.menuColor;

                GameObject outline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                outline.transform.localScale = new Vector3(0.03f, 0.32f, 0.32f);
                outline.transform.position = plat.transform.position;
                outline.transform.rotation = plat.transform.rotation;
                Object.Destroy(outline.GetComponent<Collider>());

                Renderer outlineRend = outline.GetComponent<Renderer>();
                outlineRend.material.shader = Shader.Find("GorillaTag/UberShader");
                outlineRend.material.color = Settings.OutlineColor;

                FrozoneBlock block = plat.AddComponent<FrozoneBlock>();
                block.outline = outline;
                block.startTime = Time.time;
                block.startColor = Settings.menuColor;
                block.outlineStartColor = Settings.OutlineColor;
            }
        }
        internal class FrozoneBlock : MonoBehaviour
        {
            public GameObject outline;
            public float startTime;
            public Color startColor;
            public Color outlineStartColor;
            private float lifetime = 1f;
            private Material platMaterial;
            private Material outlineMaterial;

            void Start()
            {
                Renderer rend = GetComponent<Renderer>();
                if (rend != null)
                {
                    platMaterial = new Material(rend.material);
                    rend.material = platMaterial;
                }

                if (outline != null)
                {
                    Renderer outlineRend = outline.GetComponent<Renderer>();
                    if (outlineRend != null)
                    {
                        outlineMaterial = new Material(outlineRend.material);
                        outlineRend.material = outlineMaterial;
                    }
                }
            }

            void Update()
            {
                float elapsed = Time.time - startTime;
                float alpha = 1f - (elapsed / lifetime);

                if (alpha <= 0f)
                {
                    if (outline != null) Object.Destroy(outline);
                    Object.Destroy(gameObject);
                    return;
                }

                if (platMaterial != null)
                {
                    platMaterial.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                }

                if (outlineMaterial != null && outline != null)
                {
                    outlineMaterial.color = new Color(outlineStartColor.r, outlineStartColor.g, outlineStartColor.b, alpha);
                }
            }
        }
        public static void Speedboost()
        {
            GTPlayer.Instance.maxJumpSpeed = boostSpeed;
            GTPlayer.Instance.jumpMultiplier = 1f;
        }
        public static void Noclip()
        {
            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1f)
            {
                foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
                {
                    C.enabled = false;
                }
            }
            else
            {
                foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
                {
                    C.enabled = true;
                }
            }
        }
        public static void Teleport()
        {
            if (ControllerInputPoller.instance.rightControllerSecondaryButton)
            {
                RaycastHit hit;
                if (Physics.Raycast(GTPlayer.Instance.headCollider.transform.position,
                    GTPlayer.Instance.headCollider.transform.forward, out hit, teleportDistance))
                {
                    GTPlayer.Instance.transform.position = hit.point;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
            }
        }
        public static void Dash()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton && !isDashing)
            {
                isDashing = true;
                dashTimer = 0.3f;
                dashDirection = GTPlayer.Instance.headCollider.transform.forward;
            }

            if (isDashing)
            {
                dashTimer -= Time.deltaTime;
                GTPlayer.Instance.transform.position += dashDirection * dashSpeed * Time.deltaTime;
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

                if (dashTimer <= 0f)
                {
                    isDashing = false;
                }
            }
        }
        public static void LowGravity()
        {
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity += Vector3.up * 9.81f * 0.7f * Time.deltaTime;
        }
        public static void ReverseGravity()
        {
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity += Vector3.up * 19.62f * Time.deltaTime;
        }
        public static void ZeroGravity()
        {
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity += Vector3.up * 9.81f * Time.deltaTime;
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity *= 0.95f;
        }
        public static void Grapple()
        {
            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.1f)
            {
                RaycastHit hit;
                if (Physics.Raycast(GTPlayer.Instance.headCollider.transform.position,
                    GTPlayer.Instance.headCollider.transform.forward, out hit, 50f))
                {
                    Vector3 direction = (hit.point - GTPlayer.Instance.transform.position).normalized;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = direction * grappleSpeed;

                    if (grappleLine == null)
                    {
                        GameObject lineObj = new GameObject("GrappleLine");
                        grappleLine = lineObj.AddComponent<LineRenderer>();
                        grappleLine.startWidth = 0.02f;
                        grappleLine.endWidth = 0.02f;
                        grappleLine.material = new Material(Shader.Find("GorillaTag/UberShader"));
                        grappleLine.material.color = Settings.menuColor;
                    }
                    grappleLine.SetPosition(0, GTPlayer.Instance.transform.position);
                    grappleLine.SetPosition(1, hit.point);
                }
            }
            else if (grappleLine != null)
            {
                Object.Destroy(grappleLine.gameObject);
                grappleLine = null;
            }
        }
        public static void Magnet()
        {
            RaycastHit hit;
            if (Physics.Raycast(GTPlayer.Instance.transform.position, Vector3.down, out hit, magnetRange))
            {
                Vector3 targetPos = hit.point + Vector3.up * 0.5f;
                GTPlayer.Instance.transform.position = Vector3.Lerp(
                    GTPlayer.Instance.transform.position, targetPos, Time.deltaTime * 5f);
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity *= 0.8f;
            }
        }
        public static void WallWalk()
        {
            RaycastHit hit;
            Vector3[] directions = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };

            foreach (Vector3 dir in directions)
            {
                if (Physics.Raycast(GTPlayer.Instance.transform.position, dir, out hit, 1f))
                {
                    Vector3 pullDirection = -hit.normal;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity += pullDirection * wallRunSpeed * Time.deltaTime;
                }
            }
        }
        public static void Bounce()
        {
            if (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false))
            {
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = new Vector3(
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity.x,
                    15f,
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity.z
                );
            }
        }
        public static void CheckPoint()
        {
            if (StupidLib.B && ball == null)
            {
                ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ball.transform.position = GTPlayer.Instance.rightControllerTransform.transform.position;
                ball.transform.localScale = Vector3.one * 0.2f;
                ball.transform.rotation = Quaternion.identity;
                Renderer rend = ball.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = new Color(Settings.menuColor.r, Settings.menuColor.g, Settings.menuColor.b, 0.5f);
            }
            if (StupidLib.RT && ball != null)
            {
                GTPlayer.Instance.transform.position = ball.transform.position;
            }
        }
        public static void DestroyCheckPoint()
        {
            if (ball != null)
            {
                GameObject.Destroy(ball);
            }
        }
        public static void IronMonke()
        {
            GTPlayer.Instance.maxJumpSpeed = 4f;
            GTPlayer.Instance.jumpMultiplier = 0.5f;
            Rigidbody rb = GTPlayer.Instance.GetComponent<Rigidbody>();
            rb.mass = 1000f;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y - 5f * Time.deltaTime, rb.linearVelocity.z);
        }
        public static void Slippery()
        {
            GTPlayer.Instance.maxJumpSpeed = 10f;
            GTPlayer.Instance.jumpMultiplier = 1.5f;
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity *= 0.99f;
        }
        public static void AutoRun()
        {
            GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * 3f;
        }
        public static void RocketJump()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton &&
                (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false)))
            {
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.up * 25f;
            }
        }
        public static void Helicopter()
        {
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.1f)
            {
                GTPlayer.Instance.transform.Rotate(Vector3.up, 360f * Time.deltaTime);
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = new Vector3(
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity.x,
                    5f,
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity.z
                );
            }
        }
        public static void SpeedLines()
        {
            Vector3 input = Vector3.zero;
            if (UnityInput.Current.GetKey(KeyCode.W)) input += Vector3.forward;
            if (UnityInput.Current.GetKey(KeyCode.S)) input += Vector3.back;
            if (UnityInput.Current.GetKey(KeyCode.A)) input += Vector3.left;
            if (UnityInput.Current.GetKey(KeyCode.D)) input += Vector3.right;

            if (input != Vector3.zero)
            {
                Vector3 worldInput = GTPlayer.Instance.headCollider.transform.TransformDirection(input);
                GTPlayer.Instance.transform.position += worldInput * Time.deltaTime * 12f;
            }
        }
        public static void Blink()
        {
            if (ControllerInputPoller.instance.rightControllerSecondaryButton)
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * 2f;
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            }
        }
        public static void AirSwim()
        {
            if (ControllerInputPoller.instance.rightControllerGripFloat > 0.1f ||
                ControllerInputPoller.instance.leftControllerGripFloat > 0.1f)
            {
                Vector3 swimDir = (GTPlayer.Instance.leftControllerTransform.position +
                                  GTPlayer.Instance.rightControllerTransform.position) / 2f;
                swimDir = GTPlayer.Instance.transform.position - swimDir;
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = swimDir.normalized * 5f;
            }
        }
        public static void MoonJump()
        {
            GTPlayer.Instance.maxJumpSpeed = 15f;
            GTPlayer.Instance.jumpMultiplier = 1.2f;
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity += Vector3.up * 9.81f * 0.6f * Time.deltaTime;
        }
        public static void WASDFly()
        {
            GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = new Vector3(0f, 0.067f, 0f);

            bool W = UnityInput.Current.GetKey(KeyCode.W);
            bool A = UnityInput.Current.GetKey(KeyCode.A);
            bool S = UnityInput.Current.GetKey(KeyCode.S);
            bool D = UnityInput.Current.GetKey(KeyCode.D);
            bool Space = UnityInput.Current.GetKey(KeyCode.Space);
            bool Ctrl = UnityInput.Current.GetKey(KeyCode.LeftControl);

            if (Mouse.current.rightButton.isPressed)
            {
                Transform parentTransform = GorillaLocomotion.GTPlayer.Instance.rightControllerTransform.parent;
                Quaternion currentRotation = parentTransform.rotation;
                Vector3 euler = currentRotation.eulerAngles;

                if (startX < 0)
                {
                    startX = euler.y;
                    subThingy = Mouse.current.position.value.x / UnityEngine.Screen.width;
                }
                if (startY < 0)
                {
                    startY = euler.x;
                    subThingyZ = Mouse.current.position.value.y / UnityEngine.Screen.height;
                }

                float newX = startY - ((((Mouse.current.position.value.y / UnityEngine.Screen.height) - subThingyZ) * 360) * 1.33f);
                float newY = startX + ((((Mouse.current.position.value.x / UnityEngine.Screen.width) - subThingy) * 360) * 1.33f);

                newX = (newX > 180f) ? newX - 360f : newX;
                newX = Mathf.Clamp(newX, -90f, 90f);

                parentTransform.rotation = Quaternion.Euler(newX, newY, euler.z);
            }
            else
            {
                startX = -1;
                startY = -1;
            }

            float speed = flySpeed;
            if (UnityInput.Current.GetKey(KeyCode.LeftShift))
                speed *= 2f;
            if (W)
            {
                GorillaTagger.Instance.rigidbody.transform.position += GorillaLocomotion.GTPlayer.Instance.rightControllerTransform.parent.forward * Time.deltaTime * speed;
            }

            if (S)
            {
                GorillaTagger.Instance.rigidbody.transform.position += GorillaLocomotion.GTPlayer.Instance.rightControllerTransform.parent.forward * Time.deltaTime * -speed;
            }

            if (A)
            {
                GorillaTagger.Instance.rigidbody.transform.position += GorillaLocomotion.GTPlayer.Instance.rightControllerTransform.parent.right * Time.deltaTime * -speed;
            }

            if (D)
            {
                GorillaTagger.Instance.rigidbody.transform.position += GorillaLocomotion.GTPlayer.Instance.rightControllerTransform.parent.right * Time.deltaTime * speed;
            }

            if (Space)
            {
                GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * speed, 0f);
            }

            if (Ctrl)
            {
                GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * -speed, 0f);
            }
        }
        public static void FlyType()
        {
            if (ModSettings.Movement.flyTypeIndex == 0)
            {
                if (StupidLib.B)
                {
                    GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * flySpeed;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
            }
            else if (ModSettings.Movement.flyTypeIndex == 1)
            {
                if (StupidLib.RT)
                {
                    GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * flySpeed;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
            }
            else if (ModSettings.Movement.flyTypeIndex == 2)
            {
                if (StupidLib.B)
                {
                    foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
                    {
                        C.enabled = false;
                    }
                    GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * flySpeed;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
                else
                {
                    foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
                    {
                        C.enabled = true;
                    }
                }
            }
            else if (ModSettings.Movement.flyTypeIndex == 3)
            {
                if (StupidLib.B)
                {
                    GTPlayer.Instance.transform.position += GTPlayer.Instance.bodyCollider.transform.forward * Time.deltaTime * flySpeed;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
            }
            else if (ModSettings.Movement.flyTypeIndex == 4)
            {
                if (StupidLib.B)
                {
                    GTPlayer.Instance.transform.position += GTPlayer.Instance.rightControllerTransform.transform.forward * Time.deltaTime * flySpeed;
                    GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
            }
        }
        public static void PullMod()
        {
            if (ControllerInputPoller.instance.rightGrab && (GTPlayer.Instance.IsHandTouching(false) || GTPlayer.Instance.IsHandTouching(true)) && GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity.magnitude > 0.5f && Time.time - lastPullTime > pullCooldown)
            {
                Vector3 pull = GTPlayer.Instance.headCollider.transform.forward;
                pull.y = 0;
                pull.Normalize();
                GTPlayer.Instance.transform.position = GTPlayer.Instance.transform.position = (pull * pullDistance);
                lastPullTime = Time.time;
            }
        }
        public static void PlatformGun()
        {
            Gunlib.Create(delegate {
                GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plat.transform.localScale = new Vector3(0.05f, 0.4f, 0.4f);
                plat.transform.position = Gunlib.sphereObject.transform.position;
                plat.transform.rotation = Gunlib.sphereObject.transform.rotation;

                Renderer rend = plat.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GorillaTag/UberShader");
                rend.material.color = Settings.menuColor;

                GameObject outline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                outline.transform.localScale = new Vector3(0.12f, 0.32f, 0.32f);
                outline.transform.position = plat.transform.position;
                outline.transform.rotation = plat.transform.rotation;
                outline.transform.parent = plat.transform;
                Object.Destroy(outline.GetComponent<Collider>());

                Renderer outlineRend = outline.GetComponent<Renderer>();
                outlineRend.material.shader = Shader.Find("GorillaTag/UberShader");
                outlineRend.material.color = Settings.OutlineColor;

                Object.Destroy(plat, 1f);
            }, false);
        }
    }
}