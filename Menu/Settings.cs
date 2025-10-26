using StupidTemplate.Classes;
using StupidTemplate.Menu;
using System;
using System.Collections;
using UnityEngine;
using static StupidTemplate.Menu.Main;

namespace StupidTemplate
{
    internal class Settings
    {
        // Default Dusty Blue Theme Colors
        public static ExtGradient backgroundColor = new ExtGradient { isRainbow = false, colors = GetSolidGradient(new Color(0.25f, 0.35f, 0.45f)) };
        public static ExtGradient[] buttonColors = new ExtGradient[]
        {
            new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.42f, 0.5f)) }, // Disabled - muted slate
            new ExtGradient { colors = GetSolidGradient(new Color(0.55f, 0.65f, 0.75f)) } // Enabled - lighter dusty blue
        };
        public static Color[] textColors = new Color[]
        {
            new Color(0.9f, 0.92f, 0.95f), // Disabled - soft white with blue tint
            Color.white // Enabled - pure white
        };

        public static bool fpsCounter = true;
        public static bool disconnectButton = true;
        public static bool rightHanded = false;
        public static bool disableNotifications = false;
        public static KeyCode keyboardButton = KeyCode.Q;
        public static Color menuColor = new Color(0.4f, 0.5f, 0.6f); // Dusty blue
        public static Color OutlineColor = new Color(0.7f, 0.78f, 0.85f); // Pale dusty blue
        public static Vector3 menuSize = new Vector3(0.1f, 1f, 1f); // Depth, Width, Height
        public static int buttonsPerPage = 8;
        public static int themeIndex = 0;
        private const int maxThemeIndex = 31;
        public static int pagePositionIndex = 0;
        public static int customSoundIndex = 0;
        public static int menuEffectsIndex = 0;

        public static void NextMenuTheme()
        {
            themeIndex++;
            if (themeIndex > maxThemeIndex) themeIndex = 0;
            ApplyTheme();
        }

        public static void PreviousMenuTheme()
        {
            themeIndex--;
            if (themeIndex < 0) themeIndex = maxThemeIndex;
            ApplyTheme();
        }
        private static void ApplyTheme()
        {
            switch (themeIndex)
            {
                case 0: // Dusty Blue
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#6680A0>Dusty Blue</color>";
                    menuColor = new Color(0.4f, 0.5f, 0.6f);
                    OutlineColor = new Color(0.7f, 0.78f, 0.85f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.42f, 0.5f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.55f, 0.65f, 0.75f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.25f, 0.35f, 0.45f)) };
                    break;

                case 1: // Ocean Deep
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#006994>Ocean Deep</color>";
                    menuColor = new Color(0f, 0.41f, 0.58f);
                    OutlineColor = new Color(0f, 0.65f, 0.85f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.3f, 0.45f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.7f, 0.9f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.2f, 0.35f)) };
                    break;

                case 2: // Purple Haze
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#9370DB>Purple Haze</color>";
                    menuColor = new Color(0.58f, 0.44f, 0.86f);
                    OutlineColor = new Color(0.85f, 0.75f, 0.95f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.45f, 0.3f, 0.65f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.55f, 0.95f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.2f, 0.55f)) };
                    break;

                case 3: // Midnight
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#2C3E50>Midnight</color>";
                    menuColor = new Color(0.17f, 0.24f, 0.31f);
                    OutlineColor = new Color(0.52f, 0.6f, 0.68f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.13f, 0.18f, 0.24f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.33f, 0.47f, 0.61f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.08f, 0.12f, 0.16f)) };
                    break;

                case 4: // Forest Green
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#2E8B57>Forest Green</color>";
                    menuColor = new Color(0.18f, 0.55f, 0.34f);
                    OutlineColor = new Color(0.56f, 0.93f, 0.56f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.13f, 0.4f, 0.25f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.3f, 0.7f, 0.45f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.08f, 0.25f, 0.15f)) };
                    break;

                case 5: // Crimson
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#DC143C>Crimson</color>";
                    menuColor = new Color(0.86f, 0.08f, 0.24f);
                    OutlineColor = new Color(1f, 0.41f, 0.5f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.05f, 0.15f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.25f, 0.4f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.4f, 0.03f, 0.1f)) };
                    break;

                case 6: // Golden Hour
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#DAA520>Golden Hour</color>";
                    menuColor = new Color(0.85f, 0.65f, 0.13f);
                    OutlineColor = new Color(1f, 0.84f, 0f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.45f, 0.08f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.75f, 0.2f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.4f, 0.3f, 0.05f)) };
                    break;

                case 7: // Sakura
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FFB7C5>Sakura</color>";
                    menuColor = new Color(1f, 0.72f, 0.77f);
                    OutlineColor = new Color(1f, 0.89f, 0.92f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.9f, 0.55f, 0.62f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.8f, 0.85f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.75f, 0.4f, 0.47f)) };
                    break;

                case 8: // Cyber Neon
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#00FFFF>Cyber Neon</color>";
                    menuColor = new Color(0.1f, 0.1f, 0.2f);
                    OutlineColor = new Color(0f, 1f, 1f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0f, 0.4f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0f, 1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.05f, 0.05f, 0.1f)) };
                    break;

                case 9: // Slate Gray
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#708090>Slate Gray</color>";
                    menuColor = new Color(0.44f, 0.5f, 0.56f);
                    OutlineColor = new Color(0.75f, 0.75f, 0.75f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.3f, 0.35f, 0.4f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.65f, 0.7f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.23f, 0.26f)) };
                    break;

                case 10: // Sunset Orange
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FF8C00>Sunset Orange</color>";
                    menuColor = new Color(1f, 0.55f, 0f);
                    OutlineColor = new Color(1f, 0.85f, 0.4f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.8f, 0.4f, 0f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.65f, 0.2f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.25f, 0f)) };
                    break;

                case 11: // Arctic Ice
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#E0FFFF>Arctic Ice</color>";
                    menuColor = new Color(0.88f, 1f, 1f);
                    OutlineColor = new Color(0.68f, 0.85f, 0.9f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.9f, 0.95f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.95f, 1f, 1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.8f, 0.85f)) };
                    break;

                case 12: // Volcanic
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FF4500>Volcanic</color>";
                    menuColor = new Color(1f, 0.27f, 0f);
                    OutlineColor = new Color(1f, 0.65f, 0f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.1f, 0f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.4f, 0.1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.5f, 0.05f, 0f)) };
                    break;

                case 13: // Emerald Dream
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#50C878>Emerald Dream</color>";
                    menuColor = new Color(0.31f, 0.78f, 0.47f);
                    OutlineColor = new Color(0.6f, 1f, 0.7f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.6f, 0.35f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.4f, 0.9f, 0.55f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.15f, 0.45f, 0.25f)) };
                    break;

                case 14: // Royal Purple
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#7851A9>Royal Purple</color>";
                    menuColor = new Color(0.47f, 0.32f, 0.66f);
                    OutlineColor = new Color(0.8f, 0.6f, 1f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.2f, 0.5f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.4f, 0.85f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.25f, 0.15f, 0.38f)) };
                    break;

                case 15: // Mint Fresh
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#98FF98>Mint Fresh</color>";
                    menuColor = new Color(0.6f, 1f, 0.6f);
                    OutlineColor = new Color(0.8f, 1f, 0.8f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.45f, 0.85f, 0.45f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 1f, 0.7f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.7f, 0.35f)) };
                    break;

                case 16: // Dark Matter
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#1C1C1C>Dark Matter</color>";
                    menuColor = new Color(0.11f, 0.11f, 0.11f);
                    OutlineColor = new Color(0.3f, 0.3f, 0.3f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.07f, 0.07f, 0.07f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.2f, 0.2f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.03f, 0.03f, 0.03f)) };
                    break;

                case 17: // Coral Reef
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FF7F50>Coral Reef</color>";
                    menuColor = new Color(1f, 0.5f, 0.31f);
                    OutlineColor = new Color(1f, 0.75f, 0.65f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.9f, 0.35f, 0.2f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.6f, 0.45f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.75f, 0.25f, 0.15f)) };
                    break;

                case 18: // Lavender Fields
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#E6E6FA>Lavender Fields</color>";
                    menuColor = new Color(0.9f, 0.9f, 0.98f);
                    OutlineColor = new Color(0.8f, 0.7f, 0.95f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.75f, 0.7f, 0.9f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.85f, 0.8f, 1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.65f, 0.6f, 0.8f)) };
                    break;

                case 19: // Electric Blue
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#7DF9FF>Electric Blue</color>";
                    menuColor = new Color(0.49f, 0.98f, 1f);
                    OutlineColor = new Color(0.3f, 0.7f, 0.9f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.6f, 0.8f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.95f, 1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.1f, 0.45f, 0.65f)) };
                    break;

                case 20: // Blood Moon
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#8B0000>Blood Moon</color>";
                    menuColor = new Color(0.55f, 0f, 0f);
                    OutlineColor = new Color(0.8f, 0.2f, 0.2f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.4f, 0f, 0f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.1f, 0.1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.25f, 0f, 0f)) };
                    break;

                case 21: // Champagne
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#F7E7CE>Champagne</color>";
                    menuColor = new Color(0.97f, 0.9f, 0.81f);
                    OutlineColor = new Color(1f, 0.95f, 0.7f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.85f, 0.75f, 0.6f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.9f, 0.75f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.6f, 0.45f)) };
                    break;

                case 22: // Toxic Green
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#00FF00>Toxic Green</color>";
                    menuColor = new Color(0f, 1f, 0f);
                    OutlineColor = new Color(0.5f, 1f, 0.5f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.7f, 0f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.3f, 1f, 0.3f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.5f, 0f)) };
                    break;

                case 23: // Steel Blue
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#4682B4>Steel Blue</color>";
                    menuColor = new Color(0.27f, 0.51f, 0.71f);
                    OutlineColor = new Color(0.69f, 0.77f, 0.87f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.4f, 0.6f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.4f, 0.65f, 0.85f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.15f, 0.3f, 0.5f)) };
                    break;

                case 24: // Peach
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FFDAB9>Peach</color>";
                    menuColor = new Color(1f, 0.85f, 0.73f);
                    OutlineColor = new Color(1f, 0.95f, 0.85f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.95f, 0.7f, 0.55f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(1f, 0.8f, 0.65f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.85f, 0.6f, 0.45f)) };
                    break;

                case 25: // Matrix
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#00FF41>Matrix</color>";
                    menuColor = new Color(0f, 0.1f, 0f);
                    OutlineColor = new Color(0f, 1f, 0.25f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.3f, 0.05f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.8f, 0.2f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0f, 0.05f, 0f)) };
                    break;

                case 26: // Cotton Candy
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#FFBCD9>Cotton Candy</color>";
                    menuColor = new Color(1f, 0.74f, 0.85f);
                    OutlineColor = new Color(0.8f, 0.8f, 1f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.9f, 0.6f, 0.75f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.7f, 0.7f, 1f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.8f, 0.5f, 0.65f)) };
                    break;

                case 27: // Copper
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#B87333>Copper</color>";
                    menuColor = new Color(0.72f, 0.45f, 0.2f);
                    OutlineColor = new Color(0.85f, 0.65f, 0.4f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 0.35f, 0.15f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.8f, 0.55f, 0.3f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.45f, 0.25f, 0.1f)) };
                    break;

                case 28: // Aquamarine
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#7FFFD4>Aquamarine</color>";
                    menuColor = new Color(0.5f, 1f, 0.83f);
                    OutlineColor = new Color(0.7f, 1f, 0.9f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.3f, 0.8f, 0.65f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.6f, 1f, 0.85f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.2f, 0.65f, 0.5f)) };
                    break;

                case 29: // Charcoal
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#36454F>Charcoal</color>";
                    menuColor = new Color(0.21f, 0.27f, 0.31f);
                    OutlineColor = new Color(0.5f, 0.5f, 0.5f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.15f, 0.2f, 0.24f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.4f, 0.45f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.1f, 0.13f, 0.16f)) };
                    break;

                case 30: // bleu
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#6495ED>bleu</color>";
                    menuColor = new Color(0.35f, 0.52f, 0.85f);
                    OutlineColor = new Color(0.25f, 0.4f, 0.65f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.25f, 0.4f, 0.68f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.45f, 0.63f, 0.92f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.18f, 0.3f, 0.55f)) };
                    break;

                case 31: // Default case
                    GetIndex("Menu Theme:").overlapText = "Menu Theme: <color=#6680A0>Dusty Blue</color>";
                    menuColor = new Color(0.4f, 0.5f, 0.6f);
                    OutlineColor = new Color(0.7f, 0.78f, 0.85f);
                    buttonColors[0] = new ExtGradient { colors = GetSolidGradient(new Color(0.35f, 0.42f, 0.5f)) };
                    buttonColors[1] = new ExtGradient { colors = GetSolidGradient(new Color(0.55f, 0.65f, 0.75f)) };
                    backgroundColor = new ExtGradient { colors = GetSolidGradient(new Color(0.25f, 0.35f, 0.45f)) };
                    break;
            }

            Main.SaveSettings();
            RecreateMenu();
        }

        public static Font currentFont = (Font.CreateDynamicFontFromOSFont("Gill Sans MT", 14));

        public static int fontIndex = 0;
        public static string currentFontName = "Gill Sans MT";

        public static void ResetFont()
        {
            fontIndex = 0;
            currentFontName = "Gill Sans MT";
            currentFont = Font.CreateDynamicFontFromOSFont("Gill Sans MT", 14);
            GetIndex("Change Font:").overlapText = "Gill Sans";
            Main.RecreateMenu();
        }

        public static void NextFont()
        {
            fontIndex++;
            if (fontIndex > 50) fontIndex = 0;
            ChangeFontType();
        }

        public static void PreviousFont()
        {
            fontIndex--;
            if (fontIndex < 0) fontIndex = 50;
            ChangeFontType();
        }
        public static void ChangeFontType()
        {
            switch (fontIndex)
            {
                case 0: // Segoe UI
                    currentFontName = "Segoe UI";
                    currentFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Segoe UI";
                    break;
                case 1: // Arial
                    currentFontName = "Arial";
                    currentFont = Font.CreateDynamicFontFromOSFont("Arial", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Arial";
                    break;
                case 2: // Consolas
                    currentFontName = "Consolas";
                    currentFont = Font.CreateDynamicFontFromOSFont("Consolas", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Consolas";
                    break;
                case 3: // Courier New
                    currentFontName = "Courier New";
                    currentFont = Font.CreateDynamicFontFromOSFont("Courier New", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Courier New";
                    break;
                case 4: // Tahoma
                    currentFontName = "Tahoma";
                    currentFont = Font.CreateDynamicFontFromOSFont("Tahoma", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Tahoma";
                    break;
                case 5: // Verdana
                    currentFontName = "Verdana";
                    currentFont = Font.CreateDynamicFontFromOSFont("Verdana", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Verdana";
                    break;
                case 6: // Times New Roman
                    currentFontName = "Times New Roman";
                    currentFont = Font.CreateDynamicFontFromOSFont("Times New Roman", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Times New Roman";
                    break;
                case 7: // Trebuchet MS
                    currentFontName = "Trebuchet MS";
                    currentFont = Font.CreateDynamicFontFromOSFont("Trebuchet MS", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Trebuchet MS";
                    break;
                case 8: // Georgia
                    currentFontName = "Georgia";
                    currentFont = Font.CreateDynamicFontFromOSFont("Georgia", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Georgia";
                    break;
                case 9: // Comic Sans MS
                    currentFontName = "Comic Sans MS";
                    currentFont = Font.CreateDynamicFontFromOSFont("Comic Sans MS", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Comic Sans MS";
                    break;
                case 10: // Calibri
                    currentFontName = "Calibri";
                    currentFont = Font.CreateDynamicFontFromOSFont("Calibri", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Calibri";
                    break;
                case 11: // Cambria
                    currentFontName = "Cambria";
                    currentFont = Font.CreateDynamicFontFromOSFont("Cambria", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Cambria";
                    break;
                case 12: // Candara
                    currentFontName = "Candara";
                    currentFont = Font.CreateDynamicFontFromOSFont("Candara", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Candara";
                    break;
                case 13: // Constantia
                    currentFontName = "Constantia";
                    currentFont = Font.CreateDynamicFontFromOSFont("Constantia", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Constantia";
                    break;
                case 14: // Corbel
                    currentFontName = "Corbel";
                    currentFont = Font.CreateDynamicFontFromOSFont("Corbel", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Corbel";
                    break;
                case 15: // Franklin Gothic Medium
                    currentFontName = "Franklin Gothic Medium";
                    currentFont = Font.CreateDynamicFontFromOSFont("Franklin Gothic Medium", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Franklin Gothic";
                    break;
                case 16: // Garamond
                    currentFontName = "Garamond";
                    currentFont = Font.CreateDynamicFontFromOSFont("Garamond", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Garamond";
                    break;
                case 17: // Impact
                    currentFontName = "Impact";
                    currentFont = Font.CreateDynamicFontFromOSFont("Impact", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Impact";
                    break;
                case 18: // Lucida Console
                    currentFontName = "Lucida Console";
                    currentFont = Font.CreateDynamicFontFromOSFont("Lucida Console", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Lucida Console";
                    break;
                case 19: // Lucida Sans Unicode
                    currentFontName = "Lucida Sans Unicode";
                    currentFont = Font.CreateDynamicFontFromOSFont("Lucida Sans Unicode", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Lucida Sans";
                    break;
                case 20: // Microsoft Sans Serif
                    currentFontName = "Microsoft Sans Serif";
                    currentFont = Font.CreateDynamicFontFromOSFont("Microsoft Sans Serif", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: MS Sans Serif";
                    break;
                case 21: // Palatino Linotype
                    currentFontName = "Palatino Linotype";
                    currentFont = Font.CreateDynamicFontFromOSFont("Palatino Linotype", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Palatino";
                    break;
                case 22: // Book Antiqua
                    currentFontName = "Book Antiqua";
                    currentFont = Font.CreateDynamicFontFromOSFont("Book Antiqua", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Book Antiqua";
                    break;
                case 23: // Century Gothic
                    currentFontName = "Century Gothic";
                    currentFont = Font.CreateDynamicFontFromOSFont("Century Gothic", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Century Gothic";
                    break;
                case 24: // MS Reference Sans Serif
                    currentFontName = "MS Reference Sans Serif";
                    currentFont = Font.CreateDynamicFontFromOSFont("MS Reference Sans Serif", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: MS Reference";
                    break;
                case 25: // Rockwell
                    currentFontName = "Rockwell";
                    currentFont = Font.CreateDynamicFontFromOSFont("Rockwell", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Rockwell";
                    break;
                case 26: // Gill Sans MT
                    currentFontName = "Gill Sans MT";
                    currentFont = Font.CreateDynamicFontFromOSFont("Gill Sans MT", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Gill Sans";
                    break;
                case 27: // Century
                    currentFontName = "Century";
                    currentFont = Font.CreateDynamicFontFromOSFont("Century", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Century";
                    break;
                case 28: // Bodoni MT
                    currentFontName = "Bodoni MT";
                    currentFont = Font.CreateDynamicFontFromOSFont("Bodoni MT", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Bodoni";
                    break;
                case 29: // Copperplate Gothic
                    currentFontName = "Copperplate Gothic Light";
                    currentFont = Font.CreateDynamicFontFromOSFont("Copperplate Gothic Light", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Copperplate";
                    break;
                case 30: // OCR A Extended
                    currentFontName = "OCR A Extended";
                    currentFont = Font.CreateDynamicFontFromOSFont("OCR A Extended", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: OCR A";
                    break;
                case 31: // Bauhaus 93
                    currentFontName = "Bauhaus 93";
                    currentFont = Font.CreateDynamicFontFromOSFont("Bauhaus 93", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Bauhaus";
                    break;
                case 32: // Berlin Sans FB
                    currentFontName = "Berlin Sans FB";
                    currentFont = Font.CreateDynamicFontFromOSFont("Berlin Sans FB", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Berlin Sans";
                    break;
                case 33: // Broadway
                    currentFontName = "Broadway";
                    currentFont = Font.CreateDynamicFontFromOSFont("Broadway", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Broadway";
                    break;
                case 34: // Chiller
                    currentFontName = "Chiller";
                    currentFont = Font.CreateDynamicFontFromOSFont("Chiller", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Chiller";
                    break;
                case 35: // Stencil
                    currentFontName = "Stencil";
                    currentFont = Font.CreateDynamicFontFromOSFont("Stencil", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Stencil";
                    break;
                case 36: // Showcard Gothic
                    currentFontName = "Showcard Gothic";
                    currentFont = Font.CreateDynamicFontFromOSFont("Showcard Gothic", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Showcard Gothic";
                    break;
                case 37: // Snap ITC
                    currentFontName = "Snap ITC";
                    currentFont = Font.CreateDynamicFontFromOSFont("Snap ITC", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Snap ITC";
                    break;
                case 38: // Agency FB
                    currentFontName = "Agency FB";
                    currentFont = Font.CreateDynamicFontFromOSFont("Agency FB", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Agency FB";
                    break;
                case 39: // Arial Black
                    currentFontName = "Arial Black";
                    currentFont = Font.CreateDynamicFontFromOSFont("Arial Black", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Arial Black";
                    break;
                case 40: // Arial Narrow
                    currentFontName = "Arial Narrow";
                    currentFont = Font.CreateDynamicFontFromOSFont("Arial Narrow", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Arial Narrow";
                    break;
                case 41: // Arial Rounded MT Bold
                    currentFontName = "Arial Rounded MT Bold";
                    currentFont = Font.CreateDynamicFontFromOSFont("Arial Rounded MT Bold", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Arial Rounded";
                    break;
                case 42: // Baskerville Old Face
                    currentFontName = "Baskerville Old Face";
                    currentFont = Font.CreateDynamicFontFromOSFont("Baskerville Old Face", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Baskerville";
                    break;
                case 43: // Bell MT
                    currentFontName = "Bell MT";
                    currentFont = Font.CreateDynamicFontFromOSFont("Bell MT", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Bell MT";
                    break;
                case 44: // Bernard MT Condensed
                    currentFontName = "Bernard MT Condensed";
                    currentFont = Font.CreateDynamicFontFromOSFont("Bernard MT Condensed", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Bernard MT";
                    break;
                case 45: // Blackadder ITC
                    currentFontName = "Blackadder ITC";
                    currentFont = Font.CreateDynamicFontFromOSFont("Blackadder ITC", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Blackadder";
                    break;
                case 46: // Bradley Hand ITC
                    currentFontName = "Bradley Hand ITC";
                    currentFont = Font.CreateDynamicFontFromOSFont("Bradley Hand ITC", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Bradley Hand";
                    break;
                case 47: // Britannic Bold
                    currentFontName = "Britannic Bold";
                    currentFont = Font.CreateDynamicFontFromOSFont("Britannic Bold", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Britannic";
                    break;
                case 48: // Brush Script MT
                    currentFontName = "Brush Script MT";
                    currentFont = Font.CreateDynamicFontFromOSFont("Brush Script MT", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Brush Script";
                    break;
                case 49: // Cooper Black
                    currentFontName = "Cooper Black";
                    currentFont = Font.CreateDynamicFontFromOSFont("Cooper Black", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Cooper Black";
                    break;
                default:
                    currentFontName = "Segoe UI";
                    currentFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 14);
                    GetIndex("Change Font:").overlapText = "Change Font: Segoe UI";
                    break;
            }
            SaveSettings();
            RecreateMenu();
            AutoSave();
        }
        public static void NextPagePosition()
        {
            pagePositionIndex++;
            if (pagePositionIndex > 3) pagePositionIndex = 0;
            ApplyPagePosition();
        }

        public static void PreviousPagePosition()
        {
            pagePositionIndex--;
            if (pagePositionIndex < 0) pagePositionIndex = 3;
            ApplyPagePosition();
        }

        public static void ApplyPagePosition()
        {
            switch (pagePositionIndex)
            {
                case 0:
                    pageButtonPosition = PageButtonPosition.Sides;
                    GetIndex("Page Position:").overlapText = "Page Position: Sides";
                    break;
                case 1:
                    pageButtonPosition = PageButtonPosition.Top;
                    GetIndex("Page Position:").overlapText = "Page Position: Top";
                    break;
                case 2:
                    pageButtonPosition = PageButtonPosition.Bottom;
                    GetIndex("Page Position:").overlapText = "Page Position: Bottom";
                    break;
            }
            RecreateMenu();
        }
        public static void NextCustomSound()
        {
            customSoundIndex++;
            if (customSoundIndex > 12) customSoundIndex = 0;
            ApplyCustomSound();
        }
        public static void PreviousCustomSound()
        {
            customSoundIndex--;
            if (customSoundIndex < 0) customSoundIndex = 12;
            ApplyCustomSound();
        }
        public static void ApplyCustomSound()
        {
            switch (customSoundIndex)
            {
                case 0:
                    GetIndex("Click Sound:").overlapText = "Click Sound: Default";
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/default.mp3";
                    break;
                case 1:
                    GetIndex("Click Sound:").overlapText = "Click Sound: Clicky";
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/clickyy.mp3";
                    break;
                case 2:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/minecraft.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Minecraft";
                    break;
                case 3:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/pisseim-mund-online-audio-converter.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Wii";
                    break;
                case 4:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/clickv2.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: ClickyV2";
                    break;
                case 5:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/digi.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Digi";
                    break;
                case 6:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/error.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Error";
                    break;
                case 7:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/pad.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Pad";
                    break;
                case 8:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/pop.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Pop";
                    break;
                case 9:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/roblox.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: Roblox";
                    break;
                case 10:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/tf2.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: TF2";
                    break;
                case 11:
                    Button.buttonSfxUrl = "https://github.com/xmeoo/click-sounds/raw/refs/heads/main/wiiv2.mp3";
                    GetIndex("Click Sound:").overlapText = "Click Sound: WiiV2";
                    break;
            }
        }
        public static void NextMenuEffect()
        {
            menuEffectsIndex++;
            if (menuEffectsIndex > 6) menuEffectsIndex = 0;
            ApplyMenuEffect();
        }
        public static void PreviousMenuEffect()
        {
            menuEffectsIndex--;
            if (menuEffectsIndex < 0) menuEffectsIndex = 6;
            ApplyMenuEffect();
        }
        public static void ApplyMenuEffect()
        {
            switch (menuEffectsIndex)
            {
                case 0:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: None";
                    DestroyMenuEffects();
                    break;
                case 1:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: Rings";
                    CreateOrbitingRings();
                    break;
                case 2:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: Orb";
                    CreateOrbitingOrb();
                    break;
                case 3:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: Particles";
                    CreateParticleEffect();
                    break;
                case 4:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: Helix";
                    CreateHelixEffect();
                    break;
                case 5:
                    GetIndex("Menu Effect:").overlapText = "Menu Effect: Corner Spheres";
                    CreateCornerSpheres();
                    break;
            }
        }
        public static void AutoSave()
        {
            try
            {
                SaveSettings();
            }
            catch
            {

            }

        }
        public static IEnumerator AutoSaveLoop()
        {
            while (true)
            {
                Main.SaveSettings();
                yield return new WaitForSeconds(5f);
            }
        }
    }
}