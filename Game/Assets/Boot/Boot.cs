using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hourmorrow
{
    /// <summary>Shared scene entry. Only the destination scene owns a camera and input.</summary>
    public sealed class Boot : MonoBehaviour
    {
        public const string Entry = "Assets/Boot/Boot.unity";
        public const string Porch = "Assets/SideScroll/Porch/MirrorPorch.unity";
        public const string Temple = "Assets/Temple/Scenes/Temple.unity";

        void Start()
        {
            var templeRequested = Array.Exists(Environment.GetCommandLineArgs(), a => a == "--temple");
            var target = templeRequested && Application.CanStreamedLevelBeLoaded(Temple) ? Temple : Porch;
            SceneManager.LoadScene(target, LoadSceneMode.Single);
        }
    }
}
