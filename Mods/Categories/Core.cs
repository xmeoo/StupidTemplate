using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace StupidTemplate.Mods.Categories
{
    internal class Core
    {
        public static void Noclip()
        {
            foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
            {
                C.enabled = false;
            }
        }
        public static void Yesclip()
        {
            foreach (MeshCollider C in Resources.FindObjectsOfTypeAll<MeshCollider>())
            {
                C.enabled = true;
            }
        }
    }
}
