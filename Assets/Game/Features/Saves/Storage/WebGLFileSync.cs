#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace Features.Saves.Storage
{
    internal static class WebGLFileSync
    {
        [DllImport("__Internal")]
        private static extern void SaveSync_Persist();

        public static void Persist()
        {
            SaveSync_Persist();
        }
    }
}
#endif
