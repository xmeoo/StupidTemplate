using BepInEx;
using HarmonyLib;
using StupidTemplate.Classes;
using StupidTemplate.Notifications;
using StupidTemplate.Patches;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.UI;
using static StupidTemplate.Menu.Buttons;
using static StupidTemplate.Settings;

namespace StupidTemplate.Menu
{
    [HarmonyPatch(typeof(GorillaLocomotion.GTPlayer))]
    [HarmonyPatch("LateUpdate", MethodType.Normal)]
    public class Main : MonoBehaviour
    {
        public static bool useRoundedMenu = true;
        public static bool showOutline = true;

        public enum PageButtonPosition
        {
            Sides,
            Top,
            Bottom,
            TopCorners,
            BottomCorners,
            VerticalLeft,
            VerticalRight
        }

        public enum AnimationStyle
        {
            None,
            Fade,
            Scale,
            Slide,
            FadeScale,
            SlideScale
        }

        public static PageButtonPosition pageButtonPosition = PageButtonPosition.Sides;
        public static AnimationStyle currentAnimation = AnimationStyle.FadeScale;

        // Persistence keys
        private const string PREF_ROUNDED = "menu_rounded";
        private const string PREF_OUTLINE = "menu_outline";
        private const string PREF_PAGE_POS = "menu_page_pos";
        private const string PREF_ANIMATION = "menu_animation";
        private const string PREF_FONT = "menu_font";
        private const string PREF_ENABLED_MODS = "menu_enabled_mods";
        private const string PREF_THEME = "menu_theme";
        private const string PREF_MENU_COLOR_R = "menu_color_r";
        private const string PREF_MENU_COLOR_G = "menu_color_g";
        private const string PREF_MENU_COLOR_B = "menu_color_b";
        private const string PREF_OUTLINE_COLOR_R = "outline_color_r";
        private const string PREF_OUTLINE_COLOR_G = "outline_color_g";
        private const string PREF_OUTLINE_COLOR_B = "outline_color_b";
        private const string PREF_MENU_EFFECT = "menu_effect_index";

        public static int menuEffectsIndex = 0;
        private static GameObject effectsContainer;
        private static List<GameObject> activeEffects = new List<GameObject>();

        // Initialize settings on startup
        static Main()
        {
            LoadSettings();
        }

        public static void Prefix()
        {
            try
            {
                bool toOpen = (!rightHanded && ControllerInputPoller.instance.leftControllerSecondaryButton) || (rightHanded && ControllerInputPoller.instance.rightControllerSecondaryButton);
                bool keyboardOpen = UnityInput.Current.GetKey(keyboardButton);

                if (menu == null)
                {
                    if (toOpen || keyboardOpen)
                    {
                        CreateMenu();

                        RecenterMenu(rightHanded, keyboardOpen);

                        if (reference == null)
                        {
                            CreateReference(rightHanded);
                        }

                        if (menuEffectsIndex > 0)
                        {
                            ApplyMenuEffect();
                        }
                    }
                }

                else
                {
                    if ((toOpen || keyboardOpen))
                    {
                        RecenterMenu(rightHanded, keyboardOpen);
                    }
                    else
                    {
                        {
                            GameObject.Find("Shoulder Camera").transform.Find("CM vcam1").gameObject.SetActive(true);

                            Rigidbody comp = menu.AddComponent(typeof(Rigidbody)) as Rigidbody;
                            if (rightHanded)
                            {
                                comp.velocity = GorillaLocomotion.GTPlayer.Instance.rightHandCenterVelocityTracker.GetAverageVelocity(true, 0);
                            }
                            else
                            {
                                comp.velocity = GorillaLocomotion.GTPlayer.Instance.leftHandCenterVelocityTracker.GetAverageVelocity(true, 0);
                            }

                            UnityEngine.Object.Destroy(menu, 2);
                            menu = null;

                            UnityEngine.Object.Destroy(reference);
                            reference = null;

                            DestroyMenuEffects();
                        }
                        ;
                    }
                }
            }
            catch (Exception exc)
            {
                UnityEngine.Debug.LogError(string.Format("{0} // Error initializing at {1}: {2}", PluginInfo.Name, exc.StackTrace, exc.Message));
            }

            try
            {
                if (fpsObject != null)
                {
                    fpsObject.text = "FPS: " + Mathf.Ceil(1f / Time.unscaledDeltaTime).ToString();
                }

                foreach (ButtonInfo[] buttonlist in buttons)
                {
                    foreach (ButtonInfo v in buttonlist)
                    {
                        if (v.enabled)
                        {
                            if (v.method != null)
                            {
                                try
                                {
                                    v.method.Invoke();
                                }
                                catch (Exception exc)
                                {
                                    UnityEngine.Debug.LogError(string.Format("{0} // Error with mod {1} at {2}: {3}", PluginInfo.Name, v.buttonText, exc.StackTrace, exc.Message));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exc)
            {
                UnityEngine.Debug.LogError(string.Format("{0} // Error with executing mods at {1}: {2}", PluginInfo.Name, exc.StackTrace, exc.Message));
            }
        }

        public static void LoadSettings()
        {
            useRoundedMenu = PlayerPrefs.GetInt(PREF_ROUNDED, 1) == 1;
            showOutline = PlayerPrefs.GetInt(PREF_OUTLINE, 1) == 1;
            pageButtonPosition = (PageButtonPosition)PlayerPrefs.GetInt(PREF_PAGE_POS, 0);
            currentAnimation = (AnimationStyle)PlayerPrefs.GetInt(PREF_ANIMATION, 4);
            menuEffectsIndex = PlayerPrefs.GetInt(PREF_MENU_EFFECT, 0);

            // Load enabled mods
            string enabledMods = PlayerPrefs.GetString(PREF_ENABLED_MODS, "");
            if (!string.IsNullOrEmpty(enabledMods))
            {
                string[] modNames = enabledMods.Split('|');
                foreach (string modName in modNames)
                {
                    ButtonInfo button = GetIndex(modName);
                    if (button != null && button.isTogglable)
                    {
                        button.enabled = true;
                    }
                }
            }
        }

        public static void SaveSettings()
        {
            PlayerPrefs.SetInt(PREF_ROUNDED, useRoundedMenu ? 1 : 0);
            PlayerPrefs.SetInt(PREF_OUTLINE, showOutline ? 1 : 0);
            PlayerPrefs.SetInt(PREF_PAGE_POS, (int)pageButtonPosition);
            PlayerPrefs.SetInt(PREF_ANIMATION, (int)currentAnimation);
            PlayerPrefs.SetInt(PREF_MENU_EFFECT, menuEffectsIndex);

            // Save theme colors
            PlayerPrefs.SetFloat(PREF_MENU_COLOR_R, menuColor.r);
            PlayerPrefs.SetFloat(PREF_MENU_COLOR_G, menuColor.g);
            PlayerPrefs.SetFloat(PREF_MENU_COLOR_B, menuColor.b);

            PlayerPrefs.SetFloat(PREF_OUTLINE_COLOR_R, OutlineColor.r);
            PlayerPrefs.SetFloat(PREF_OUTLINE_COLOR_G, OutlineColor.g);
            PlayerPrefs.SetFloat(PREF_OUTLINE_COLOR_B, OutlineColor.b);

            // Save enabled mods
            List<string> enabledMods = new List<string>();
            foreach (ButtonInfo[] buttonlist in buttons)
            {
                foreach (ButtonInfo button in buttonlist)
                {
                    if (button.enabled && button.isTogglable)
                    {
                        enabledMods.Add(button.buttonText);
                    }
                }
            }
            PlayerPrefs.SetString(PREF_ENABLED_MODS, string.Join("|", enabledMods.ToArray()));
            PlayerPrefs.Save();
        }


        public static IEnumerator PlaySFX(string url)
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
                {
                    Debug.LogError("Audio download error: " + www.error);
                }
                else
                {
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                    GameObject go = new GameObject("VisionSFX");
                    AudioSource source = go.AddComponent<AudioSource>();
                    source.clip = clip;
                    source.Play();
                    UnityEngine.Object.Destroy(go, clip.length);
                }
            }
        }

        // Toggle Methods
        public static void ToggleMenuRounding()
        {
            useRoundedMenu = !useRoundedMenu;
            SaveSettings();
            RecreateMenu();
        }

        public static void ToggleOutline()
        {
            showOutline = !showOutline;
            SaveSettings();
            RecreateMenu();
        }

        public static void ChangeAnimationStyle(AnimationStyle style)
        {
            currentAnimation = style;
            SaveSettings();
        }

        public static void NextAnimationStyle()
        {
            currentAnimation = (AnimationStyle)(((int)currentAnimation + 1) % Enum.GetValues(typeof(AnimationStyle)).Length);
            SaveSettings();
        }

        public static void ChangePagePosition(PageButtonPosition position)
        {
            pageButtonPosition = position;
            SaveSettings();
            RecreateMenu();
        }

        public static void NextPagePosition()
        {
            pageButtonPosition = (PageButtonPosition)(((int)pageButtonPosition + 1) % 3);
            SaveSettings();
            RecreateMenu();
        }

        public static void PreviousPagePosition()
        {
            int current = (int)pageButtonPosition;
            pageButtonPosition = (PageButtonPosition)((current - 1 + 3) % 3);
            SaveSettings();
            RecreateMenu();
        }

        // Theme saving methods
        public static void SaveCurrentTheme()
        {
            SaveSettings();
        }

        public static void SetMenuColor(Color color)
        {
            menuColor = color;
            SaveSettings();
            RecreateMenu();
        }

        public static void SetOutlineColor(Color color)
        {
            OutlineColor = color;
            SaveSettings();
            RecreateMenu();
        }

        // Effects Methods
        public static void NextMenuEffect()
        {
            menuEffectsIndex++;
            if (menuEffectsIndex > 5) menuEffectsIndex = 0;
            SaveSettings();
            ApplyMenuEffect();
        }

        public static void PreviousMenuEffect()
        {
            menuEffectsIndex--;
            if (menuEffectsIndex < 0) menuEffectsIndex = 5;
            SaveSettings();
            ApplyMenuEffect();
        }

        public static void ApplyMenuEffect()
        {
            if (menu == null) return;

            DestroyMenuEffects();

            // Create container for effects if needed
            if (menuEffectsIndex > 0)
            {
                effectsContainer = new GameObject("MenuEffects");
                effectsContainer.transform.parent = menu.transform;
                effectsContainer.transform.localPosition = Vector3.zero;
                effectsContainer.transform.localRotation = Quaternion.identity;
            }

            switch (menuEffectsIndex)
            {
                case 0:
                    ButtonInfo noneButton = GetIndex("Menu Effect:");
                    if (noneButton != null)
                        noneButton.overlapText = "Menu Effect: <color=grey>None</color>";
                    break;
                case 1:
                    ButtonInfo ringsButton = GetIndex("Menu Effect:");
                    if (ringsButton != null)
                        ringsButton.overlapText = "Menu Effect: <color=cyan>Rings</color>";
                    CreateOrbitingRings();
                    break;
                case 2:
                    ButtonInfo orbButton = GetIndex("Menu Effect:");
                    if (orbButton != null)
                        orbButton.overlapText = "Menu Effect: <color=magenta>Orb</color>";
                    CreateOrbitingOrb();
                    break;
                case 3:
                    ButtonInfo particlesButton = GetIndex("Menu Effect:");
                    if (particlesButton != null)
                        particlesButton.overlapText = "Menu Effect: <color=yellow>Particles</color>";
                    CreateParticleEffect();
                    break;
                case 4:
                    ButtonInfo helixButton = GetIndex("Menu Effect:");
                    if (helixButton != null)
                        helixButton.overlapText = "Menu Effect: <color=green>Helix</color>";
                    CreateHelixEffect();
                    break;
                case 5:
                    ButtonInfo spheresButton = GetIndex("Menu Effect:");
                    if (spheresButton != null)
                        spheresButton.overlapText = "Menu Effect: <color=red>Spheres</color>";
                    CreateCornerSpheres();
                    break;
            }
        }

        public static void CreateOrbitingRings()
        {
            if (menu == null || effectsContainer == null) return;

            try
            {
                for (int i = 0; i < 3; i++)
                {
                    GameObject ring = new GameObject($"OrbitRing_{i}");
                    ring.transform.parent = effectsContainer.transform;
                    ring.transform.localPosition = new Vector3(0.56f, 0f, 0f);

                    // Create ring mesh
                    LineRenderer lineRenderer = ring.AddComponent<LineRenderer>();
                    lineRenderer.material.shader = Shader.Find("GorillaTag/UberShader");
                    lineRenderer.startWidth = 0.005f;
                    lineRenderer.endWidth = 0.005f;
                    lineRenderer.useWorldSpace = false;

                    // Set gradient color
                    Gradient gradient = new Gradient();
                    gradient.SetKeys(
                        new GradientColorKey[] {
                            new GradientColorKey(new Color(menuColor.r, menuColor.g, menuColor.b, 0.7f), 0f),
                            new GradientColorKey(new Color(OutlineColor.r, OutlineColor.g, OutlineColor.b, 0.7f), 1f)
                        },
                        new GradientAlphaKey[] {
                            new GradientAlphaKey(0.8f, 0f),
                            new GradientAlphaKey(0.8f, 1f)
                        }
                    );
                    lineRenderer.colorGradient = gradient;

                    // Create ring vertices - smaller radius
                    int segments = 48;
                    lineRenderer.positionCount = segments + 1;
                    float radius = 0.15f + (i * 0.05f);

                    for (int j = 0; j <= segments; j++)
                    {
                        float angle = (j / (float)segments) * Mathf.PI * 2f;
                        Vector3 pos = new Vector3(0f, Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
                        lineRenderer.SetPosition(j, pos);
                    }

                    // Add rotation component
                    RingRotator rotator = ring.AddComponent<RingRotator>();
                    rotator.rotationSpeed = 30f + (i * 20f);
                    rotator.rotationAxis = new Vector3(1, 0.5f * i, 0.2f * i).normalized;

                    activeEffects.Add(ring);
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error creating rings: " + e.Message);
            }
        }

        public static void CreateOrbitingOrb()
        {
            if (menu == null || effectsContainer == null) return;

            try
            {
                GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = "OrbitingOrb";
                UnityEngine.Object.Destroy(orb.GetComponent<Collider>());
                orb.transform.parent = effectsContainer.transform;
                orb.transform.localScale = Vector3.one * 0.025f;

                // Make it glow
                Renderer orbRenderer = orb.GetComponent<Renderer>();
                orbRenderer.material.shader = Shader.Find("GorillaTag/UberShader");
                orbRenderer.material.color = new Color(menuColor.r, menuColor.g, menuColor.b, 0.9f);

                // Add trail
                TrailRenderer trail = orb.AddComponent<TrailRenderer>();
                trail.material.shader = Shader.Find("GorillaTag/UberShader");
                trail.startWidth = 0.015f;
                trail.endWidth = 0.005f;
                trail.time = 0.3f;
                trail.minVertexDistance = 0.005f;

                Gradient trailGradient = new Gradient();
                trailGradient.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(menuColor, 0f),
                        new GradientColorKey(OutlineColor, 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(1f, 0f),
                        new GradientAlphaKey(0f, 1f)
                    }
                );
                trail.colorGradient = trailGradient;

                // Add orbiter component
                OrbOrbiter orbiter = orb.AddComponent<OrbOrbiter>();
                orbiter.orbitRadius = 0.25f;
                orbiter.orbitSpeed = 80f;
                orbiter.centerOffset = new Vector3(0.56f, 0f, 0f);

                activeEffects.Add(orb);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error creating orb: " + e.Message);
            }
        }

        public static void CreateParticleEffect()
        {
            if (menu == null || effectsContainer == null) return;

            try
            {
                GameObject particleObj = new GameObject("ParticleEffect");
                particleObj.transform.parent = effectsContainer.transform;
                particleObj.transform.localPosition = new Vector3(0.56f, 0f, 0f);

                ParticleSystem particles = particleObj.AddComponent<ParticleSystem>();
                var main = particles.main;
                main.startLifetime = 1.5f;
                main.startSpeed = 0.05f;
                main.startSize = 0.01f;
                main.startColor = new Color(menuColor.r, menuColor.g, menuColor.b, 0.6f);
                main.maxParticles = 30;
                main.simulationSpace = ParticleSystemSimulationSpace.Local;

                var emission = particles.emission;
                emission.rateOverTime = 8f;

                var shape = particles.shape;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = 0.2f;

                var colorOverLifetime = particles.colorOverLifetime;
                colorOverLifetime.enabled = true;
                Gradient grad = new Gradient();
                grad.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(menuColor, 0f),
                        new GradientColorKey(OutlineColor, 0.5f),
                        new GradientColorKey(menuColor, 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(0f, 0f),
                        new GradientAlphaKey(0.8f, 0.5f),
                        new GradientAlphaKey(0f, 1f)
                    }
                );
                colorOverLifetime.color = grad;

                var renderer = particles.GetComponent<ParticleSystemRenderer>();
                renderer.material.shader = Shader.Find("GorillaTag/UberShader");

                activeEffects.Add(particleObj);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error creating particles: " + e.Message);
            }
        }

        public static void CreateHelixEffect()
        {
            if (menu == null || effectsContainer == null) return;

            try
            {
                GameObject helix = new GameObject("HelixEffect");
                helix.transform.parent = effectsContainer.transform;
                helix.transform.localPosition = new Vector3(0.56f, 0f, 0f);

                LineRenderer lineRenderer = helix.AddComponent<LineRenderer>();
                lineRenderer.material.shader = Shader.Find("GorillaTag/UberShader");
                lineRenderer.startWidth = 0.008f;
                lineRenderer.endWidth = 0.008f;
                lineRenderer.useWorldSpace = false;

                Gradient gradient = new Gradient();
                gradient.SetKeys(
                    new GradientColorKey[] {
                        new GradientColorKey(menuColor, 0f),
                        new GradientColorKey(OutlineColor, 0.5f),
                        new GradientColorKey(menuColor, 1f)
                    },
                    new GradientAlphaKey[] {
                        new GradientAlphaKey(0.6f, 0f),
                        new GradientAlphaKey(0.8f, 0.5f),
                        new GradientAlphaKey(0.6f, 1f)
                    }
                );
                lineRenderer.colorGradient = gradient;

                int segments = 80;
                lineRenderer.positionCount = segments;
                float height = 0.5f;
                float radius = 0.12f;
                float turns = 2.5f;

                for (int i = 0; i < segments; i++)
                {
                    float t = i / (float)segments;
                    float angle = t * Mathf.PI * 2f * turns;
                    float y = (t - 0.5f) * height;
                    Vector3 pos = new Vector3(0f, y, 0f);
                    pos.y += Mathf.Cos(angle) * radius;
                    pos.z += Mathf.Sin(angle) * radius;
                    lineRenderer.SetPosition(i, pos);
                }

                HelixRotator rotator = helix.AddComponent<HelixRotator>();
                rotator.rotationSpeed = 45f;

                activeEffects.Add(helix);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error creating helix: " + e.Message);
            }
        }

        public static void CreateCornerSpheres()
        {
            if (menu == null || effectsContainer == null) return;

            try
            {
                Vector3[] cornerPositions = new Vector3[]
                {
                    new Vector3(0.56f, 0.42f, 0.32f),
                    new Vector3(0.56f, -0.42f, 0.32f),
                    new Vector3(0.56f, 0.42f, -0.32f),
                    new Vector3(0.56f, -0.42f, -0.32f)
                };

                for (int i = 0; i < cornerPositions.Length; i++)
                {
                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.name = $"CornerSphere_{i}";
                    UnityEngine.Object.Destroy(sphere.GetComponent<Collider>());
                    sphere.transform.parent = effectsContainer.transform;
                    sphere.transform.localPosition = cornerPositions[i];
                    sphere.transform.localScale = Vector3.one * 0.02f;

                    Renderer renderer = sphere.GetComponent<Renderer>();
                    renderer.material.shader = Shader.Find("GorillaTag/UberShader");
                    renderer.material.color = new Color(OutlineColor.r, OutlineColor.g, OutlineColor.b, 0.8f);

                    SpherePulser pulser = sphere.AddComponent<SpherePulser>();
                    pulser.pulseSpeed = 2f + (i * 0.5f);
                    pulser.minScale = 0.015f;
                    pulser.maxScale = 0.03f;

                    activeEffects.Add(sphere);
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error creating corner spheres: " + e.Message);
            }
        }

        public static void DestroyMenuEffects()
        {
            try
            {
                if (effectsContainer != null)
                {
                    UnityEngine.Object.Destroy(effectsContainer);
                    effectsContainer = null;
                }

                foreach (GameObject effect in activeEffects)
                {
                    if (effect != null)
                    {
                        UnityEngine.Object.Destroy(effect);
                    }
                }
                activeEffects.Clear();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError("Error destroying effects: " + e.Message);
            }
        }

        public static void CreateMenu()
        {
            menu = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(menu.GetComponent<Rigidbody>());
            UnityEngine.Object.Destroy(menu.GetComponent<BoxCollider>());
            UnityEngine.Object.Destroy(menu.GetComponent<Renderer>());
            menu.transform.localScale = new Vector3(0.1f, 0.3f, 0.3825f);

            float bevel = 0.025f;

            if (useRoundedMenu)
            {
                if (showOutline)
                {
                    CreateRoundedRectangle(new Vector3(0.5f, 0f, 0f), menuSize * 1.02f, OutlineColor, bevel);
                }

                menuBackground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                UnityEngine.Object.Destroy(menuBackground.GetComponent<Rigidbody>());
                UnityEngine.Object.Destroy(menuBackground.GetComponent<BoxCollider>());
                UnityEngine.Object.Destroy(menuBackground.GetComponent<Renderer>());
                menuBackground.transform.parent = menu.transform;
                menuBackground.transform.rotation = Quaternion.identity;
                menuBackground.transform.localPosition = new Vector3(0.51f, 0f, 0f);
                CreateRoundedRectangle(new Vector3(0.51f, 0f, 0f), menuSize, menuColor, bevel);
            }
            else
            {
                if (showOutline)
                {
                    GameObject menuOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    UnityEngine.Object.Destroy(menuOutline.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(menuOutline.GetComponent<BoxCollider>());
                    menuOutline.transform.parent = menu.transform;
                    menuOutline.transform.rotation = Quaternion.identity;
                    menuOutline.transform.localScale = menuSize * 1.02f;
                    menuOutline.GetComponent<Renderer>().material.color = OutlineColor;
                    menuOutline.transform.localPosition = new Vector3(0.5f, 0f, 0f);
                }

                menuBackground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                UnityEngine.Object.Destroy(menuBackground.GetComponent<Rigidbody>());
                UnityEngine.Object.Destroy(menuBackground.GetComponent<BoxCollider>());
                menuBackground.transform.parent = menu.transform;
                menuBackground.transform.rotation = Quaternion.identity;
                menuBackground.transform.localScale = menuSize;
                menuBackground.GetComponent<Renderer>().material.color = menuColor;
                menuBackground.transform.localPosition = new Vector3(0.51f, 0f, 0f);
            }

            canvasObject = new GameObject();
            canvasObject.transform.parent = menu.transform;
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvasScaler.dynamicPixelsPerUnit = 3000f;

            Text text = new GameObject
            {
                transform =
                {
                    parent = canvasObject.transform
                }
            }.AddComponent<Text>();
            text.font = currentFont;
            text.text = PluginInfo.Name + " <color=grey>[</color><color=white>" + (pageNumber + 1).ToString() + "</color><color=grey>]</color>";
            text.fontSize = 1;
            text.color = textColors[0];
            text.supportRichText = true;
            text.fontStyle = FontStyle.Italic;
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 0;
            RectTransform component = text.GetComponent<RectTransform>();
            component.localPosition = Vector3.zero;
            component.sizeDelta = new Vector2(0.28f, 0.05f);
            component.position = new Vector3(0.06f, 0f, 0.165f);
            component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));

            if (fpsCounter)
            {
                fpsObject = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                fpsObject.font = currentFont;
                fpsObject.text = "FPS: " + Mathf.Ceil(1f / Time.unscaledDeltaTime).ToString();
                fpsObject.color = textColors[0];
                fpsObject.fontSize = 1;
                fpsObject.supportRichText = true;
                fpsObject.fontStyle = FontStyle.Italic;
                fpsObject.alignment = TextAnchor.MiddleCenter;
                fpsObject.horizontalOverflow = UnityEngine.HorizontalWrapMode.Overflow;
                fpsObject.resizeTextForBestFit = true;
                fpsObject.resizeTextMinSize = 0;
                RectTransform component2 = fpsObject.GetComponent<RectTransform>();
                component2.localPosition = Vector3.zero;
                component2.sizeDelta = new Vector2(0.28f, 0.02f);
                component2.position = new Vector3(0.06f, 0f, 0.135f);
                component2.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
            }

            if (disconnectButton)
            {
                if (useRoundedMenu)
                {
                    if (showOutline)
                    {
                        CreateRoundedRectangle(new Vector3(0.56f, 0f, 0.6f), new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f), OutlineColor, bevel);
                    }

                    GameObject disconnectbutton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    if (!UnityInput.Current.GetKey(KeyCode.Q))
                    {
                        disconnectbutton.layer = 2;
                    }
                    UnityEngine.Object.Destroy(disconnectbutton.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(disconnectbutton.GetComponent<Renderer>());
                    disconnectbutton.GetComponent<BoxCollider>().isTrigger = true;
                    disconnectbutton.transform.parent = menu.transform;
                    disconnectbutton.transform.rotation = Quaternion.identity;
                    disconnectbutton.transform.localScale = new Vector3(0.09f, 0.9f, 0.08f);
                    disconnectbutton.transform.localPosition = new Vector3(0.565f, 0f, 0.6f);
                    disconnectbutton.AddComponent<Classes.Button>().relatedText = "Disconnect";

                    CreateRoundedRectangle(new Vector3(0.565f, 0f, 0.6f), new Vector3(0.09f, 0.9f, 0.08f), buttonColors[0].colors[0].color, bevel);
                }
                else
                {
                    if (showOutline)
                    {
                        GameObject disconnectOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        UnityEngine.Object.Destroy(disconnectOutline.GetComponent<Rigidbody>());
                        UnityEngine.Object.Destroy(disconnectOutline.GetComponent<BoxCollider>());
                        disconnectOutline.transform.parent = menu.transform;
                        disconnectOutline.transform.rotation = Quaternion.identity;
                        disconnectOutline.transform.localScale = new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f);
                        disconnectOutline.transform.localPosition = new Vector3(0.56f, 0f, 0.6f);
                        disconnectOutline.GetComponent<Renderer>().material.color = OutlineColor;
                    }

                    GameObject disconnectbutton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    if (!UnityInput.Current.GetKey(KeyCode.Q))
                    {
                        disconnectbutton.layer = 2;
                    }
                    UnityEngine.Object.Destroy(disconnectbutton.GetComponent<Rigidbody>());
                    disconnectbutton.GetComponent<BoxCollider>().isTrigger = true;
                    disconnectbutton.transform.parent = menu.transform;
                    disconnectbutton.transform.rotation = Quaternion.identity;
                    disconnectbutton.transform.localScale = new Vector3(0.09f, 0.9f, 0.08f);
                    disconnectbutton.transform.localPosition = new Vector3(0.565f, 0f, 0.6f);
                    disconnectbutton.GetComponent<Renderer>().material.color = buttonColors[0].colors[0].color;
                    disconnectbutton.AddComponent<Classes.Button>().relatedText = "Disconnect";
                }

                Text discontext = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                discontext.text = "Disconnect";
                discontext.font = currentFont;
                discontext.fontSize = 1;
                discontext.color = textColors[0];
                discontext.alignment = TextAnchor.MiddleCenter;
                discontext.resizeTextForBestFit = true;
                discontext.resizeTextMinSize = 0;
                RectTransform rectt = discontext.GetComponent<RectTransform>();
                rectt.localPosition = Vector3.zero;
                rectt.sizeDelta = new Vector2(0.2f, 0.03f);
                rectt.localPosition = new Vector3(0.064f, 0f, 0.23f);
                rectt.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
            }

            GameObject pageButton;
            Vector3 prevButtonPos, nextButtonPos;
            Vector3 prevTextPos, nextTextPos;

            switch (pageButtonPosition)
            {
                case PageButtonPosition.Top:
                    prevButtonPos = new Vector3(0.565f, 0.31f, 0.71f);
                    nextButtonPos = new Vector3(0.565f, -0.31f, 0.71f);
                    // Using same calculation pattern as regular buttons: base position - (button Z / 2.6)
                    // For top: 0.71 relative to center (0.28), offset = 0.43
                    prevTextPos = new Vector3(0.064f, 0.115f, 0.111f - (-0.43f / 2.6f));
                    nextTextPos = new Vector3(0.064f, -0.115f, 0.111f - (-0.43f / 2.6f));
                    break;
                case PageButtonPosition.Bottom:
                    prevButtonPos = new Vector3(0.565f, 0.31f, -0.6f);
                    nextButtonPos = new Vector3(0.565f, -0.31f, -0.6f);
                    // For bottom: -0.6 relative to center (0.28), offset = -0.88
                    prevTextPos = new Vector3(0.064f, 0.115f, 0.111f - (0.88f / 2.6f));
                    nextTextPos = new Vector3(0.064f, -0.115f, 0.111f - (0.88f / 2.6f));
                    break;
                case PageButtonPosition.Sides:
                default:
                    prevButtonPos = new Vector3(0.565f, 0.65f, 0);
                    nextButtonPos = new Vector3(0.565f, -0.65f, 0);
                    prevTextPos = new Vector3(0.064f, 0.195f, 0f);
                    nextTextPos = new Vector3(0.064f, -0.195f, 0f);
                    break;
            }

            Vector3 buttonScale;
            if (pageButtonPosition == PageButtonPosition.Sides)
            {
                buttonScale = new Vector3(0.09f, 0.2f, 0.9f);
            }
            else if (pageButtonPosition == PageButtonPosition.VerticalLeft || pageButtonPosition == PageButtonPosition.VerticalRight)
            {
                buttonScale = new Vector3(0.09f, 0.18f, 0.08f);
            }
            else
            {
                buttonScale = new Vector3(0.09f, 0.28f, 0.08f);
            }

            Vector3 outlineScale = Vector3.Scale(buttonScale, new Vector3(1.05f, 1.03f, 1.05f));

            if (useRoundedMenu)
            {
                if (showOutline)
                {
                    CreateRoundedRectangle(prevButtonPos - new Vector3(0.005f, 0f, 0f), outlineScale, OutlineColor, bevel);
                }

                pageButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    pageButton.layer = 2;
                }
                UnityEngine.Object.Destroy(pageButton.GetComponent<Rigidbody>());
                UnityEngine.Object.Destroy(pageButton.GetComponent<Renderer>());
                pageButton.GetComponent<BoxCollider>().isTrigger = true;
                pageButton.transform.parent = menu.transform;
                pageButton.transform.rotation = Quaternion.identity;
                pageButton.transform.localScale = buttonScale;
                pageButton.transform.localPosition = prevButtonPos;
                pageButton.AddComponent<Classes.Button>().relatedText = "PreviousPage";

                CreateRoundedRectangle(prevButtonPos, buttonScale, buttonColors[0].colors[0].color, bevel);
            }
            else
            {
                if (showOutline)
                {
                    GameObject prevPageOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    UnityEngine.Object.Destroy(prevPageOutline.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(prevPageOutline.GetComponent<BoxCollider>());
                    prevPageOutline.transform.parent = menu.transform;
                    prevPageOutline.transform.rotation = Quaternion.identity;
                    prevPageOutline.transform.localScale = outlineScale;
                    prevPageOutline.transform.localPosition = prevButtonPos - new Vector3(0.005f, 0f, 0f);
                    prevPageOutline.GetComponent<Renderer>().material.color = OutlineColor;
                }

                pageButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    pageButton.layer = 2;
                }
                UnityEngine.Object.Destroy(pageButton.GetComponent<Rigidbody>());
                pageButton.GetComponent<BoxCollider>().isTrigger = true;
                pageButton.transform.parent = menu.transform;
                pageButton.transform.rotation = Quaternion.identity;
                pageButton.transform.localScale = buttonScale;
                pageButton.transform.localPosition = prevButtonPos;
                pageButton.GetComponent<Renderer>().material.color = buttonColors[0].colors[0].color;
                pageButton.AddComponent<Classes.Button>().relatedText = "PreviousPage";
            }

            text = new GameObject
            {
                transform =
    {
        parent = canvasObject.transform
    }
            }.AddComponent<Text>();
            text.font = currentFont;
            text.text = "-";
            text.fontSize = 1;
            text.color = textColors[0];
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 0;
            component = text.GetComponent<RectTransform>();
            component.localPosition = Vector3.zero;
            component.sizeDelta = new Vector2(0.2f, 0.03f);

            // Adjust position based on button placement
            Vector3 adjustedPrevTextPos = prevTextPos;
            if (pageButtonPosition == PageButtonPosition.Top)
            {
                adjustedPrevTextPos = new Vector3(0.064f, 0.115f, 0.27f);
            }
            else if (pageButtonPosition == PageButtonPosition.Bottom)
            {
                adjustedPrevTextPos = new Vector3(0.064f, 0.115f, -0.23f);
            }

            component.localPosition = adjustedPrevTextPos;
            component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));

            if (useRoundedMenu)
            {
                if (showOutline)
                {
                    CreateRoundedRectangle(nextButtonPos - new Vector3(0.005f, 0f, 0f), outlineScale, OutlineColor, bevel);
                }

                pageButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    pageButton.layer = 2;
                }
                UnityEngine.Object.Destroy(pageButton.GetComponent<Rigidbody>());
                UnityEngine.Object.Destroy(pageButton.GetComponent<Renderer>());
                pageButton.GetComponent<BoxCollider>().isTrigger = true;
                pageButton.transform.parent = menu.transform;
                pageButton.transform.rotation = Quaternion.identity;
                pageButton.transform.localScale = buttonScale;
                pageButton.transform.localPosition = nextButtonPos;
                pageButton.AddComponent<Classes.Button>().relatedText = "NextPage";

                CreateRoundedRectangle(nextButtonPos, buttonScale, buttonColors[0].colors[0].color, bevel);
            }
            else
            {
                if (showOutline)
                {
                    GameObject nextPageOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    UnityEngine.Object.Destroy(nextPageOutline.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(nextPageOutline.GetComponent<BoxCollider>());
                    nextPageOutline.transform.parent = menu.transform;
                    nextPageOutline.transform.rotation = Quaternion.identity;
                    nextPageOutline.transform.localScale = outlineScale;
                    nextPageOutline.transform.localPosition = nextButtonPos - new Vector3(0.005f, 0f, 0f);
                    nextPageOutline.GetComponent<Renderer>().material.color = OutlineColor;
                }

                pageButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    pageButton.layer = 2;
                }
                UnityEngine.Object.Destroy(pageButton.GetComponent<Rigidbody>());
                pageButton.GetComponent<BoxCollider>().isTrigger = true;
                pageButton.transform.parent = menu.transform;
                pageButton.transform.rotation = Quaternion.identity;
                pageButton.transform.localScale = buttonScale;
                pageButton.transform.localPosition = nextButtonPos;
                pageButton.GetComponent<Renderer>().material.color = buttonColors[0].colors[0].color;
                pageButton.AddComponent<Classes.Button>().relatedText = "NextPage";
            }

            text = new GameObject
            {
                transform =
    {
        parent = canvasObject.transform
    }
            }.AddComponent<Text>();
            text.font = currentFont;
            text.text = "+";
            text.fontSize = 1;
            text.color = textColors[0];
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 0;
            component = text.GetComponent<RectTransform>();
            component.localPosition = Vector3.zero;
            component.sizeDelta = new Vector2(0.2f, 0.03f);

            // Adjust position based on button placement
            Vector3 adjustedNextTextPos = nextTextPos;
            if (pageButtonPosition == PageButtonPosition.Top)
            {
                adjustedNextTextPos = new Vector3(0.064f, -0.115f, 0.27f);
            }
            else if (pageButtonPosition == PageButtonPosition.Bottom)
            {
                adjustedNextTextPos = new Vector3(0.064f, -0.115f, -0.23f);
            }

            component.localPosition = adjustedNextTextPos;
            component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
            ButtonInfo[] activeButtons = buttons[buttonsType].Skip(pageNumber * buttonsPerPage).Take(buttonsPerPage).ToArray();
            for (int i = 0; i < activeButtons.Length; i++)
            {
                CreateButton(i * 0.1f, activeButtons[i]);
            }
        }

        private static void CreateRoundedRectangle(Vector3 position, Vector3 scale, Color color, float bevel)
        {
            GameObject BaseA = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(BaseA.GetComponent<Collider>());
            BaseA.transform.parent = menu.transform;
            BaseA.transform.localPosition = position;
            BaseA.transform.localRotation = Quaternion.identity;
            BaseA.transform.localScale = scale + new Vector3(0f, -bevel * 2f, 0f);
            Renderer rendA = BaseA.GetComponent<Renderer>();
            rendA.material.shader = Shader.Find("GorillaTag/UberShader");
            rendA.material.color = color;

            GameObject BaseB = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.Destroy(BaseB.GetComponent<Collider>());
            BaseB.transform.parent = menu.transform;
            BaseB.transform.localPosition = position;
            BaseB.transform.localRotation = Quaternion.identity;
            BaseB.transform.localScale = scale + new Vector3(0f, 0f, -bevel * 2f);
            Renderer rendB = BaseB.GetComponent<Renderer>();
            rendB.material.shader = Shader.Find("GorillaTag/UberShader");
            rendB.material.color = color;

            CreateCornerCylinder(position, scale, bevel, color, 1, 1);
            CreateCornerCylinder(position, scale, bevel, color, -1, 1);
            CreateCornerCylinder(position, scale, bevel, color, 1, -1);
            CreateCornerCylinder(position, scale, bevel, color, -1, -1);
        }

        private static void CreateCornerCylinder(Vector3 basePosition, Vector3 scale, float bevel, Color color, int ySign, int zSign)
        {
            GameObject corner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            UnityEngine.Object.Destroy(corner.GetComponent<Collider>());
            corner.transform.parent = menu.transform;
            Vector3 cornerOffset = new Vector3(0f, ySign * (scale.y / 2f - bevel), zSign * (scale.z / 2f - bevel));
            corner.transform.localPosition = basePosition + cornerOffset;
            corner.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            corner.transform.localScale = new Vector3(bevel * 2f, scale.x / 2f, bevel * 2f);
            Renderer rend = corner.GetComponent<Renderer>();
            rend.material.shader = Shader.Find("GorillaTag/UberShader");
            rend.material.color = color;
        }

        public static void CreateButton(float offset, ButtonInfo method)
        {
            float bevel = 0.025f;

            if (method.incremental)
            {
                if (useRoundedMenu)
                {
                    if (showOutline)
                    {
                        CreateRoundedRectangle(new Vector3(0.56f, 0f, 0.28f - offset), new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f), OutlineColor, bevel);
                    }

                    CreateRoundedRectangle(new Vector3(0.565f, 0f, 0.28f - offset), new Vector3(0.09f, 0.9f, 0.08f), buttonColors[0].colors[0].color, bevel);
                }
                else
                {
                    if (showOutline)
                    {
                        GameObject buttonOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        UnityEngine.Object.Destroy(buttonOutline.GetComponent<Rigidbody>());
                        UnityEngine.Object.Destroy(buttonOutline.GetComponent<BoxCollider>());
                        buttonOutline.transform.parent = menu.transform;
                        buttonOutline.transform.rotation = Quaternion.identity;
                        buttonOutline.transform.localScale = new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f);
                        buttonOutline.transform.localPosition = new Vector3(0.56f, 0f, 0.28f - offset);
                        buttonOutline.GetComponent<Renderer>().material.color = OutlineColor;
                    }

                    GameObject mainButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    UnityEngine.Object.Destroy(mainButton.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(mainButton.GetComponent<BoxCollider>());
                    mainButton.transform.parent = menu.transform;
                    mainButton.transform.rotation = Quaternion.identity;
                    mainButton.transform.localScale = new Vector3(0.09f, 0.9f, 0.08f);
                    mainButton.transform.localPosition = new Vector3(0.565f, 0f, 0.28f - offset);

                    ColorChanger bgColorChanger = mainButton.AddComponent<ColorChanger>();
                    bgColorChanger.colorInfo = buttonColors[0];
                    bgColorChanger.Start();
                }

                GameObject decrementButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    decrementButton.layer = 2;
                }
                UnityEngine.Object.Destroy(decrementButton.GetComponent<Rigidbody>());
                decrementButton.GetComponent<BoxCollider>().isTrigger = true;
                decrementButton.transform.parent = menu.transform;
                decrementButton.transform.rotation = Quaternion.identity;
                decrementButton.transform.localScale = new Vector3(0.09f, 0.28f, 0.08f);
                decrementButton.transform.localPosition = new Vector3(0.565f, 0.31f, 0.28f - offset);
                UnityEngine.Object.Destroy(decrementButton.GetComponent<Renderer>());

                Classes.Button decrementBtn = decrementButton.AddComponent<Classes.Button>();
                decrementBtn.relatedText = method.buttonText + "-";

                Text decrementText = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                decrementText.font = currentFont;
                decrementText.text = "-";
                decrementText.supportRichText = true;
                decrementText.fontSize = 1;
                decrementText.color = textColors[0];
                decrementText.alignment = TextAnchor.MiddleCenter;
                decrementText.fontStyle = FontStyle.Italic;
                decrementText.resizeTextForBestFit = true;
                decrementText.resizeTextMinSize = 0;
                RectTransform decrementRect = decrementText.GetComponent<RectTransform>();
                decrementRect.localPosition = Vector3.zero;
                decrementRect.sizeDelta = new Vector2(.05f, .03f);
                decrementRect.localPosition = new Vector3(.064f, 0.115f, .111f - offset / 2.6f);
                decrementRect.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));

                GameObject incrementButton = GameObject.CreatePrimitive(PrimitiveType.Cube);
                if (!UnityInput.Current.GetKey(KeyCode.Q))
                {
                    incrementButton.layer = 2;
                }
                UnityEngine.Object.Destroy(incrementButton.GetComponent<Rigidbody>());
                incrementButton.GetComponent<BoxCollider>().isTrigger = true;
                incrementButton.transform.parent = menu.transform;
                incrementButton.transform.rotation = Quaternion.identity;
                incrementButton.transform.localScale = new Vector3(0.09f, 0.28f, 0.08f);
                incrementButton.transform.localPosition = new Vector3(0.565f, -0.31f, 0.28f - offset);
                UnityEngine.Object.Destroy(incrementButton.GetComponent<Renderer>());

                Classes.Button incrementBtn = incrementButton.AddComponent<Classes.Button>();
                incrementBtn.relatedText = method.buttonText + "+";

                Text incrementText = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                incrementText.font = currentFont;
                incrementText.text = "+";
                incrementText.supportRichText = true;
                incrementText.fontSize = 1;
                incrementText.color = textColors[0];
                incrementText.alignment = TextAnchor.MiddleCenter;
                incrementText.fontStyle = FontStyle.Italic;
                incrementText.resizeTextForBestFit = true;
                incrementText.resizeTextMinSize = 0;
                RectTransform incrementRect = incrementText.GetComponent<RectTransform>();
                incrementRect.localPosition = Vector3.zero;
                incrementRect.sizeDelta = new Vector2(.05f, .03f);
                incrementRect.localPosition = new Vector3(.064f, -0.115f, .111f - offset / 2.6f);
                incrementRect.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));

                Text labelText = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                labelText.font = currentFont;
                labelText.text = method.buttonText;
                if (method.overlapText != null)
                {
                    labelText.text = method.overlapText;
                }
                labelText.supportRichText = true;
                labelText.fontSize = 1;
                labelText.color = textColors[0];
                labelText.alignment = TextAnchor.MiddleCenter;
                labelText.fontStyle = FontStyle.Italic;
                labelText.resizeTextForBestFit = true;
                labelText.resizeTextMinSize = 0;
                RectTransform labelRect = labelText.GetComponent<RectTransform>();
                labelRect.localPosition = Vector3.zero;
                labelRect.sizeDelta = new Vector2(.12f, .03f);
                labelRect.localPosition = new Vector3(.064f, 0, .111f - offset / 2.6f);
                labelRect.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
            }
            else
            {
                if (useRoundedMenu)
                {
                    if (showOutline)
                    {
                        CreateRoundedRectangle(new Vector3(0.56f, 0f, 0.28f - offset), new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f), OutlineColor, bevel);
                    }

                    GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    if (!UnityInput.Current.GetKey(KeyCode.Q))
                    {
                        gameObject.layer = 2;
                    }
                    UnityEngine.Object.Destroy(gameObject.GetComponent<Rigidbody>());
                    UnityEngine.Object.Destroy(gameObject.GetComponent<Renderer>());
                    gameObject.GetComponent<BoxCollider>().isTrigger = true;
                    gameObject.transform.parent = menu.transform;
                    gameObject.transform.rotation = Quaternion.identity;
                    gameObject.transform.localScale = new Vector3(0.09f, 0.9f, 0.08f);
                    gameObject.transform.localPosition = new Vector3(0.565f, 0f, 0.28f - offset);
                    gameObject.AddComponent<Classes.Button>().relatedText = method.buttonText;

                    CreateRoundedRectangle(new Vector3(0.565f, 0f, 0.28f - offset), new Vector3(0.09f, 0.9f, 0.08f),
                        method.enabled ? buttonColors[1].colors[0].color : buttonColors[0].colors[0].color, bevel);

                    ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
                    if (method.enabled)
                    {
                        colorChanger.colorInfo = buttonColors[1];
                    }
                    else
                    {
                        colorChanger.colorInfo = buttonColors[0];
                    }
                    colorChanger.Start();
                }
                else
                {
                    if (showOutline)
                    {
                        GameObject buttonOutline = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        UnityEngine.Object.Destroy(buttonOutline.GetComponent<Rigidbody>());
                        UnityEngine.Object.Destroy(buttonOutline.GetComponent<BoxCollider>());
                        buttonOutline.transform.parent = menu.transform;
                        buttonOutline.transform.rotation = Quaternion.identity;
                        buttonOutline.transform.localScale = new Vector3(0.09f * 1.05f, 0.9f * 1.01f, 0.08f * 1.05f);
                        buttonOutline.transform.localPosition = new Vector3(0.56f, 0f, 0.28f - offset);
                        buttonOutline.GetComponent<Renderer>().material.color = OutlineColor;
                    }

                    GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    if (!UnityInput.Current.GetKey(KeyCode.Q))
                    {
                        gameObject.layer = 2;
                    }
                    UnityEngine.Object.Destroy(gameObject.GetComponent<Rigidbody>());
                    gameObject.GetComponent<BoxCollider>().isTrigger = true;
                    gameObject.transform.parent = menu.transform;
                    gameObject.transform.rotation = Quaternion.identity;
                    gameObject.transform.localScale = new Vector3(0.09f, 0.9f, 0.08f);
                    gameObject.transform.localPosition = new Vector3(0.565f, 0f, 0.28f - offset);
                    gameObject.AddComponent<Classes.Button>().relatedText = method.buttonText;

                    ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
                    if (method.enabled)
                    {
                        colorChanger.colorInfo = buttonColors[1];
                    }
                    else
                    {
                        colorChanger.colorInfo = buttonColors[0];
                    }
                    colorChanger.Start();
                }

                Text text = new GameObject
                {
                    transform =
                    {
                        parent = canvasObject.transform
                    }
                }.AddComponent<Text>();
                text.font = currentFont;
                text.text = method.buttonText;
                if (method.overlapText != null)
                {
                    text.text = method.overlapText;
                }
                text.supportRichText = true;
                text.fontSize = 1;
                if (method.enabled)
                {
                    text.color = textColors[1];
                }
                else
                {
                    text.color = textColors[0];
                }
                text.alignment = TextAnchor.MiddleCenter;
                text.fontStyle = FontStyle.Italic;
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = 0;
                RectTransform component = text.GetComponent<RectTransform>();
                component.localPosition = Vector3.zero;
                component.sizeDelta = new Vector2(.2f, .03f);
                component.localPosition = new Vector3(.064f, 0, .111f - offset / 2.6f);
                component.rotation = Quaternion.Euler(new Vector3(180f, 90f, 90f));
            }
        }

        public static void RecreateMenu()
        {
            if (menu != null)
            {
                UnityEngine.Object.Destroy(menu);
                menu = null;

                CreateMenu();
                RecenterMenu(rightHanded, UnityInput.Current.GetKey(keyboardButton));

                if (menuEffectsIndex > 0)
                {
                    ApplyMenuEffect();
                }
            }
        }

        public static void RecenterMenu(bool isRightHanded, bool isKeyboardCondition)
        {
            if (!isKeyboardCondition)
            {
                if (!isRightHanded)
                {
                    menu.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                    menu.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
                }
                else
                {
                    menu.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                    Vector3 rotation = GorillaTagger.Instance.rightHandTransform.rotation.eulerAngles;
                    rotation += new Vector3(0f, 0f, 180f);
                    menu.transform.rotation = Quaternion.Euler(rotation);
                }
            }
            else
            {
                try
                {
                    TPC = GameObject.Find("Player Objects/Third Person Camera/Shoulder Camera").GetComponent<Camera>();
                }
                catch { }

                GameObject.Find("Shoulder Camera").transform.Find("CM vcam1").gameObject.SetActive(false);

                if (TPC != null)
                {
                    TPC.transform.position = new Vector3(-999f, -999f, -999f);
                    TPC.transform.rotation = Quaternion.identity;
                    GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bg.transform.localScale = new Vector3(10f, 10f, 0.01f);
                    bg.transform.transform.position = TPC.transform.position + TPC.transform.forward;
                    bg.GetComponent<Renderer>().material.color = new Color32((byte)(backgroundColor.colors[0].color.r * 50), (byte)(backgroundColor.colors[0].color.g * 50), (byte)(backgroundColor.colors[0].color.b * 50), 255);
                    GameObject.Destroy(bg, Time.deltaTime);
                    menu.transform.parent = TPC.transform;
                    menu.transform.position = (TPC.transform.position + (Vector3.Scale(TPC.transform.forward, new Vector3(0.5f, 0.5f, 0.5f)))) + (Vector3.Scale(TPC.transform.up, new Vector3(-0.02f, -0.02f, -0.02f)));
                    Vector3 rot = TPC.transform.rotation.eulerAngles;
                    rot = new Vector3(rot.x - 90, rot.y + 90, rot.z);
                    menu.transform.rotation = Quaternion.Euler(rot);

                    if (reference != null)
                    {
                        if (Mouse.current.leftButton.isPressed)
                        {
                            Ray ray = TPC.ScreenPointToRay(Mouse.current.position.ReadValue());
                            RaycastHit hit;
                            bool worked = Physics.Raycast(ray, out hit, 100);
                            if (worked)
                            {
                                Classes.Button collide = hit.transform.gameObject.GetComponent<Classes.Button>();
                                if (collide != null)
                                {
                                    collide.OnTriggerEnter(buttonCollider);
                                }
                            }
                        }
                        else
                        {
                            reference.transform.position = new Vector3(999f, -999f, -999f);
                        }
                    }
                }
            }
        }

        public static void CreateReference(bool isRightHanded)
        {
            reference = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            if (isRightHanded)
            {
                reference.transform.parent = GorillaTagger.Instance.leftHandTransform;
            }
            else
            {
                reference.transform.parent = GorillaTagger.Instance.rightHandTransform;
            }
            reference.GetComponent<Renderer>().material.color = backgroundColor.colors[0].color;
            reference.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            reference.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
            buttonCollider = reference.GetComponent<SphereCollider>();

            ColorChanger colorChanger = reference.AddComponent<ColorChanger>();
            colorChanger.colorInfo = backgroundColor;
            colorChanger.Start();
        }

        public static void Toggle(string buttonText)
        {
            int lastPage = ((buttons[buttonsType].Length + buttonsPerPage - 1) / buttonsPerPage) - 1;
            if (buttonText == "PreviousPage")
            {
                pageNumber--;
                if (pageNumber < 0)
                {
                    pageNumber = lastPage;
                }
            }
            else
            {
                if (buttonText == "NextPage")
                {
                    pageNumber++;
                    if (pageNumber > lastPage)
                    {
                        pageNumber = 0;
                    }
                }
                else
                {
                    bool isIncrementalClick = buttonText.EndsWith("+") || buttonText.EndsWith("-");
                    bool isIncrement = buttonText.EndsWith("+");
                    string actualButtonText = isIncrementalClick ? buttonText.Substring(0, buttonText.Length - 1) : buttonText;

                    ButtonInfo target = GetIndex(actualButtonText);
                    if (target != null)
                    {
                        if (target.incremental && isIncrementalClick)
                        {
                            if (isIncrement)
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=green>INCREMENT</color><color=grey>]</color> " + target.toolTip);
                                if (target.enableMethod != null)
                                {
                                    try { target.enableMethod.Invoke(); } catch { }
                                }
                            }
                            else
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=red>DECREMENT</color><color=grey>]</color> " + target.toolTip);
                                if (target.disableMethod != null)
                                {
                                    try { target.disableMethod.Invoke(); } catch { }
                                }
                            }
                        }
                        else if (target.isTogglable)
                        {
                            target.enabled = !target.enabled;
                            if (target.enabled)
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip);
                                if (target.enableMethod != null)
                                {
                                    try { target.enableMethod.Invoke(); } catch { }
                                }
                            }
                            else
                            {
                                NotifiLib.SendNotification("<color=grey>[</color><color=red>DISABLE</color><color=grey>]</color> " + target.toolTip);
                                if (target.disableMethod != null)
                                {
                                    try { target.disableMethod.Invoke(); } catch { }
                                }
                            }
                            SaveSettings();
                        }
                        else
                        {
                            NotifiLib.SendNotification("<color=grey>[</color><color=green>ENABLE</color><color=grey>]</color> " + target.toolTip);
                            if (target.method != null)
                            {
                                try { target.method.Invoke(); } catch { }
                            }
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError(buttonText + " does not exist");
                    }
                }
            }
            RecreateMenu();
        }

        public static GradientColorKey[] GetSolidGradient(Color color)
        {
            return new GradientColorKey[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) };
        }

        public static ButtonInfo GetIndex(string buttonText)
        {
            foreach (ButtonInfo[] buttons in Menu.Buttons.buttons)
            {
                foreach (ButtonInfo button in buttons)
                {
                    if (button.buttonText == buttonText)
                    {
                        return button;
                    }
                }
            }

            return null;
        }

        // Variables
        public static GameObject menu;
        public static GameObject menuBackground;
        public static GameObject reference;
        public static GameObject canvasObject;

        public static SphereCollider buttonCollider;
        public static Camera TPC;
        public static Text fpsObject;

        public static int pageNumber = 0;
        public static int buttonsType = 0;
    }

    // Helper Components for Effects
    public class RingRotator : MonoBehaviour
    {
        public float rotationSpeed = 30f;
        public Vector3 rotationAxis = Vector3.right;

        void Update()
        {
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    public class OrbOrbiter : MonoBehaviour
    {
        public float orbitRadius = 0.25f;
        public float orbitSpeed = 80f;
        public Vector3 centerOffset = Vector3.zero;
        private float angle = 0f;

        void Update()
        {
            angle += orbitSpeed * Time.deltaTime;
            if (angle > 360f) angle -= 360f;

            float rad = angle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(0f, Mathf.Cos(rad) * orbitRadius, Mathf.Sin(rad) * orbitRadius);
            transform.localPosition = centerOffset + offset;
        }
    }

    public class HelixRotator : MonoBehaviour
    {
        public float rotationSpeed = 45f;

        void Update()
        {
            transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    public class SpherePulser : MonoBehaviour
    {
        public float pulseSpeed = 2f;
        public float minScale = 0.03f;
        public float maxScale = 0.06f;
        private float timer = 0f;

        void Update()
        {
            timer += Time.deltaTime * pulseSpeed;
            float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(timer) + 1f) / 2f);
            transform.localScale = Vector3.one * scale;
        }
    }
}