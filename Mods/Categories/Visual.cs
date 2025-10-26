using GorillaLocomotion;
using System.Linq;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class Visual
    {
        private static GameObject[] beacons = new GameObject[0];
        private static GameObject[] boxes = new GameObject[0];
        private static GameObject[] skeletons = new GameObject[0];
        private static GameObject[] chams = new GameObject[0];

        public static void Beacons()
        {
            int rigCount = GorillaParent.instance.vrrigs.Count - 1;

            if (beacons.Length != rigCount)
            {
                for (int j = rigCount; j < beacons.Length; j++)
                {
                    if (beacons[j] != null)
                    {
                        Object.Destroy(beacons[j]);
                    }
                }
                GameObject[] newBeacons = new GameObject[rigCount];
                for (int j = 0; j < Mathf.Min(rigCount, beacons.Length); j++)
                {
                    newBeacons[j] = beacons[j];
                }
                beacons = newBeacons;
            }

            int i = 0;
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    if (beacons[i] == null)
                    {
                        beacons[i] = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        beacons[i].transform.localScale = new Vector3(0.05f, 100f, 0.05f);
                        Object.Destroy(beacons[i].GetComponent<Collider>());
                    }
                    beacons[i].transform.position = rig.transform.position;
                    Renderer rend = beacons[i].GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = rig.playerColor;
                    i++;
                }
            }
        }
        public static void DisableBeacons()
        {
            foreach (GameObject beacon in beacons)
            {
                if (beacon != null)
                {
                    GameObject.Destroy(beacon);
                }
            }
            beacons = new GameObject[0];
        }

        public static void Boxes()
        {
            int i = 0;
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    if (boxes.Length != GorillaParent.instance.vrrigs.Count - 1)
                    {
                        boxes = new GameObject[GorillaParent.instance.vrrigs.Count - 1];
                    }

                    if (boxes[i] == null)
                    {
                        boxes[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        boxes[i].transform.localScale = new Vector3(0.4f, 0.8f, 0.4f);
                        Object.Destroy(boxes[i].GetComponent<Collider>());
                    }

                    boxes[i].transform.position = rig.transform.position;
                    boxes[i].transform.rotation = rig.transform.rotation;
                    Renderer rend = boxes[i].GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = new Color(rig.playerColor.r, rig.playerColor.g, rig.playerColor.b, 0.5f);
                    i++;
                }
            }
        }

        public static void DisableBoxes()
        {
            foreach (GameObject box in boxes)
            {
                if (box != null)
                {
                    Object.Destroy(box);
                }
            }
            boxes = new GameObject[0];
        }

        public static void Skeletons()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    DrawLine(rig.headMesh.transform.position, rig.leftHandTransform.position, rig.playerColor);
                    DrawLine(rig.headMesh.transform.position, rig.rightHandTransform.position, rig.playerColor);
                    DrawLine(rig.headMesh.transform.position, rig.transform.position, rig.playerColor);
                    DrawLine(rig.leftHandTransform.position, rig.rightHandTransform.position, rig.playerColor);
                }
            }
        }

        public static void Chams()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                    rig.mainSkin.material.color = rig.playerColor;
                }
            }
        }

        public static void XRayChams()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                    rig.mainSkin.material.color = Color.white;
                }
            }
        }

        public static void RainbowChams()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                    rig.mainSkin.material.color = GetRainbowColor();
                }
            }
        }

        public static void Snaplines()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    DrawLine(GTPlayer.Instance.transform.position, rig.transform.position, rig.playerColor);
                }
            }
        }

        public static void DistanceTracers()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    float distance = Vector3.Distance(GTPlayer.Instance.transform.position, rig.transform.position);
                    Color color = Color.Lerp(Color.green, Color.red, distance / 50f);
                    DrawLine(GTPlayer.Instance.rightControllerTransform.transform.position, rig.transform.position, color);
                }
            }
        }

        public static void Radar()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    Vector3 direction = rig.transform.position - GTPlayer.Instance.transform.position;
                    direction.y = 0;
                    Vector3 radarPos = GTPlayer.Instance.headCollider.transform.position + direction.normalized * 2f + Vector3.up * 0.5f;

                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.transform.position = radarPos;
                    sphere.transform.localScale = Vector3.one * 0.1f;
                    Object.Destroy(sphere.GetComponent<Collider>());
                    Renderer rend = sphere.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = rig.playerColor;
                    Object.Destroy(sphere, Time.deltaTime);
                }
            }
        }

        public static void PlayerESP()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    Vector3 headPos = rig.headMesh.transform.position;
                    Vector3 leftHand = rig.leftHandTransform.position;
                    Vector3 rightHand = rig.rightHandTransform.position;
                    Vector3 body = rig.transform.position;

                    CreateMarker(headPos, rig.playerColor, 0.15f);
                    CreateMarker(leftHand, rig.playerColor, 0.1f);
                    CreateMarker(rightHand, rig.playerColor, 0.1f);
                    CreateMarker(body, rig.playerColor, 0.2f);
                }
            }
        }

        public static void PlayerNames()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    GameObject textObj = new GameObject("NameTag");
                    TextMesh textMesh = textObj.AddComponent<TextMesh>();
                    textMesh.text = rig.name;
                    textMesh.fontSize = 1;
                    textMesh.color = rig.playerColor;
                    textMesh.alignment = TextAlignment.Center;
                    textMesh.anchor = TextAnchor.MiddleCenter;
                    textObj.transform.position = rig.headMesh.transform.position + Vector3.up * 0.3f;
                    textObj.transform.rotation = Camera.main.transform.rotation;
                    Object.Destroy(textObj, Time.deltaTime);
                }
            }
        }

        public static void PlayerDistances()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    float distance = Vector3.Distance(GTPlayer.Instance.transform.position, rig.transform.position);
                    GameObject textObj = new GameObject("Distance");
                    TextMesh textMesh = textObj.AddComponent<TextMesh>();
                    textMesh.text = distance.ToString("F1") + "m";
                    textMesh.fontSize = 1;
                    textMesh.color = Color.white;
                    textMesh.alignment = TextAlignment.Center;
                    textMesh.anchor = TextAnchor.MiddleCenter;
                    textObj.transform.position = rig.headMesh.transform.position + Vector3.up * 0.5f;
                    textObj.transform.rotation = Camera.main.transform.rotation;
                    Object.Destroy(textObj, Time.deltaTime);
                }
            }
        }

        public static void Highlights()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    float distance = Vector3.Distance(GTPlayer.Instance.transform.position, rig.transform.position);
                    if (distance < 5f)
                    {
                        rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                        rig.mainSkin.material.color = Color.yellow;
                    }
                }
            }
        }

        public static void GlowESP()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    glow.transform.position = rig.transform.position;
                    glow.transform.localScale = Vector3.one * 0.6f;
                    Object.Destroy(glow.GetComponent<Collider>());
                    Renderer rend = glow.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = new Color(rig.playerColor.r, rig.playerColor.g, rig.playerColor.b, 0.3f);
                    Object.Destroy(glow, Time.deltaTime);
                }
            }
        }

        public static void Wallhack()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    rig.mainSkin.material.shader = Shader.Find("Standard");
                    rig.mainSkin.material.SetInt("_ZTest", 0);
                }
            }
        }

        public static void FovCircle()
        {
            int segments = 50;
            float radius = 2f;

            for (int i = 0; i < segments; i++)
            {
                float angle1 = (float)i / segments * 360f * Mathf.Deg2Rad;
                float angle2 = (float)(i + 1) / segments * 360f * Mathf.Deg2Rad;

                Vector3 point1 = GTPlayer.Instance.headCollider.transform.position +
                    new Vector3(Mathf.Cos(angle1) * radius, 0, Mathf.Sin(angle1) * radius);
                Vector3 point2 = GTPlayer.Instance.headCollider.transform.position +
                    new Vector3(Mathf.Cos(angle2) * radius, 0, Mathf.Sin(angle2) * radius);

                DrawLine(point1, point2, Settings.menuColor);
            }
        }

        public static void Arrows()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    Vector3 direction = (rig.transform.position - GTPlayer.Instance.transform.position).normalized;
                    Vector3 arrowPos = GTPlayer.Instance.headCollider.transform.position + direction * 1f;

                    GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    arrow.transform.position = arrowPos;
                    arrow.transform.localScale = new Vector3(0.1f, 0.1f, 0.3f);
                    arrow.transform.LookAt(rig.transform.position);
                    Object.Destroy(arrow.GetComponent<Collider>());
                    Renderer rend = arrow.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = rig.playerColor;
                    Object.Destroy(arrow, Time.deltaTime);
                }
            }
        }

        public static void HealthBars()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    float distance = Vector3.Distance(GTPlayer.Instance.transform.position, rig.transform.position);
                    float health = Mathf.Clamp(1f - (distance / 50f), 0f, 1f);

                    Vector3 barPos = rig.headMesh.transform.position + Vector3.up * 0.5f;
                    GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bar.transform.position = barPos;
                    bar.transform.localScale = new Vector3(0.3f * health, 0.05f, 0.01f);
                    Object.Destroy(bar.GetComponent<Collider>());
                    Renderer rend = bar.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = Color.Lerp(Color.red, Color.green, health);
                    Object.Destroy(bar, Time.deltaTime);
                }
            }
        }

        public static void Trails()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    GameObject trailObj = new GameObject("Trail");
                    TrailRenderer trail = trailObj.AddComponent<TrailRenderer>();
                    trail.time = 1f;
                    trail.startWidth = 0.1f;
                    trail.endWidth = 0f;
                    trail.material = new Material(Shader.Find("GUI/Text Shader"));
                    trail.startColor = rig.playerColor;
                    trail.endColor = new Color(rig.playerColor.r, rig.playerColor.g, rig.playerColor.b, 0f);
                    trailObj.transform.position = rig.transform.position;
                    Object.Destroy(trailObj, 2f);
                }
            }
        }

        public static void LookTracers()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    DrawLine(rig.headMesh.transform.position,
                            rig.headMesh.transform.position + rig.headMesh.transform.forward * 5f,
                            rig.playerColor);
                }
            }
        }

        public static void Spheres()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.transform.position = rig.transform.position;
                    sphere.transform.localScale = Vector3.one * 0.5f;
                    Object.Destroy(sphere.GetComponent<Collider>());
                    Renderer rend = sphere.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = new Color(rig.playerColor.r, rig.playerColor.g, rig.playerColor.b, 0.5f);
                    Object.Destroy(sphere, Time.deltaTime);
                }
            }
        }

        public static void PulsingESP()
        {
            float pulse = Mathf.PingPong(Time.time * 2f, 1f);
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.transform.position = rig.transform.position;
                    sphere.transform.localScale = Vector3.one * (0.5f + pulse * 0.3f);
                    Object.Destroy(sphere.GetComponent<Collider>());
                    Renderer rend = sphere.GetComponent<Renderer>();
                    rend.material.shader = Shader.Find("GUI/Text Shader");
                    rend.material.color = new Color(rig.playerColor.r, rig.playerColor.g, rig.playerColor.b, 0.3f);
                    Object.Destroy(sphere, Time.deltaTime);
                }
            }
        }

        public static void VelocityTracers()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig && rig.GetComponent<Rigidbody>() != null)
                {
                    Vector3 velocity = rig.GetComponent<Rigidbody>().linearVelocity;
                    DrawLine(rig.transform.position, rig.transform.position + velocity, Color.cyan);
                }
            }
        }

        public static void TargetLock()
        {
            VRRig closest = null;
            float minDist = float.MaxValue;

            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    float dist = Vector3.Distance(GTPlayer.Instance.transform.position, rig.transform.position);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        closest = rig;
                    }
                }
            }

            if (closest != null)
            {
                DrawLine(GTPlayer.Instance.headCollider.transform.position, closest.transform.position, Color.red);

                GameObject cross = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cross.transform.position = closest.transform.position;
                cross.transform.localScale = Vector3.one * 0.2f;
                Object.Destroy(cross.GetComponent<Collider>());
                Renderer rend = cross.GetComponent<Renderer>();
                rend.material.shader = Shader.Find("GUI/Text Shader");
                rend.material.color = Color.red;
                Object.Destroy(cross, Time.deltaTime);
            }
        }

        private static void DrawLine(Vector3 start, Vector3 end, Color color)
        {
            GameObject line = new GameObject("Line");
            LineRenderer lr = line.AddComponent<LineRenderer>();
            lr.startWidth = 0.01f;
            lr.endWidth = 0.01f;
            lr.startColor = color;
            lr.endColor = color;
            lr.positionCount = 2;
            lr.SetPosition(0, start);
            lr.SetPosition(1, end);
            Renderer rend = lr.GetComponent<Renderer>();
            rend.material.shader = Shader.Find("GUI/Text Shader");
            Object.Destroy(line, Time.deltaTime);
        }

        private static void CreateMarker(Vector3 position, Color color, float size)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * size;
            Object.Destroy(marker.GetComponent<Collider>());
            Renderer rend = marker.GetComponent<Renderer>();
            rend.material.shader = Shader.Find("GUI/Text Shader");
            rend.material.color = color;
            Object.Destroy(marker, Time.deltaTime);
        }

        private static Color GetRainbowColor()
        {
            return Color.HSVToRGB((Time.time * 0.5f) % 1f, 1f, 1f);
        }
        public static void InfectionChams()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    if (rig.mainSkin.material.name.Contains("fected"))
                    {
                        rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                        rig.mainSkin.material.color = Color.red;
                    }
                    else
                    {
                        rig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
                        rig.mainSkin.material.color = rig.playerColor;
                    }
                }
            }
        }
        public static void ResetChams()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    rig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
                    rig.mainSkin.material.color = rig.playerColor;
                }
            }
        }
        public static void InfectionESP()
        {
            foreach (VRRig rig in GorillaParent.instance.vrrigs)
            {
                if (rig != GorillaTagger.Instance.offlineVRRig)
                {
                    if (rig.mainSkin.material.name.Contains("fected"))
                    {
                        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        sphere.transform.position = rig.transform.position;
                        sphere.transform.localScale = Vector3.one * 0.5f;
                        Object.Destroy(sphere.GetComponent<Collider>());
                        Renderer rend = sphere.GetComponent<Renderer>();
                        rend.material.shader = Shader.Find("GUI/Text Shader");
                        rend.material.color = new Color(1f, 0f, 0f, 0.5f);
                        Object.Destroy(sphere, Time.deltaTime);
                    }
                    else
                    {
                        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        sphere.transform.position = rig.transform.position;
                        sphere.transform.localScale = Vector3.one * 0.5f;
                        Object.Destroy(sphere.GetComponent<Collider>());
                        Renderer rend = sphere.GetComponent<Renderer>();
                        rend.material.shader = Shader.Find("GUI/Text Shader");
                        rend.material.color = Settings.OutlineColor;
                        Object.Destroy(sphere, Time.deltaTime);
                    }
                }
            }
        }
    }
}