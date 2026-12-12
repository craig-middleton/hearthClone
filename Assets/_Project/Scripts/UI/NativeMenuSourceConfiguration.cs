using System;

namespace HearthstoneClone.UI
{
    [Serializable] public sealed class NativeMenuSourceConfiguration
    {
        public NativeMenuSourceMaterial[] materials;
        public NativeMenuLibrary.Rig rig;
        public NativeMenuLibrary.Startup startup;
        public NativeMenuLibrary.Transitions transitions;
        public NativeMenuLibrary.Sound[] sounds;
    }
    [Serializable] public sealed class NativeMenuSourceMaterial
    {
        public string guid, name, sourceShader;
    }
}
