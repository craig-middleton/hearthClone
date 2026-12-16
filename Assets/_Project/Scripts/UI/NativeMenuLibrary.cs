using System;
using UnityEngine;

namespace HearthstoneClone.UI
{
    // Source state poses and explicit channels only; no original client behaviours.
    public sealed class NativeMenuLibrary : ScriptableObject
    {
        [Serializable] public sealed class Rig
        {
            public string rootObject,leftDoor,rightDoor,disk,drawer,camera,logo;
            public string closedCamera,hubCamera,openCamera,closedDrawer,openDrawer,openBoxDrawer;
            public string haze,backLight,motes,glowRing;
        }
        [Serializable] public sealed class Startup
        {
            public string sourceCameraClip,sourceHazeClip;
            public float hubSpellSeconds,cameraSeconds,lightFadeSeconds,particleSpeed;
            public float[] lightFrom,lightTo;
        }
        [Serializable] public sealed class Transition { public float seconds,delay; public int ease; }
        [Serializable] public sealed class Transitions { public Transition camera,doors,disk,drawerOpen,drawerClose; public float collectionReadyDelay; }
        [Serializable] public sealed class Sound { public string name,clipPath; public float volume,delay; public AudioClip clip; }
        [Serializable] public sealed class StartupSurface
        {
            public string path;
            public int slot;
            public Material material;
        }
        [Serializable] public sealed class TavernQuad
        {
            // Centre offset and size in frame heights, then texture origin and extent.
            public Vector4 frame,uv;
        }
        [Serializable] public sealed class TavernLayers
        {
            public TavernQuad title,blue,cyan,upper,lower;
        }
        public Texture2D tavernDoors,tavernTitle;
        public Material tavernSpirals,tavernLight;
        public TavernLayers tavernLayers;
        public StartupSurface[] startupSurfaces;
        public Mesh diskRecess;
        public GameObject classicTray;
        public Vector3[] classicCollectionPoints;
        public Color modeTextColor;
        public Material trayLettering;
        public Rig rig;
        public Startup startup;
        public Transitions transitions;
        public Sound[] sounds;
        public NativeOpeningLibrary.Clip[] clips;
        public NativeOpeningLibrary.Clip Find(string name)=>Array.Find(clips??Array.Empty<NativeOpeningLibrary.Clip>(),c=>c.name==name);
    }
}
