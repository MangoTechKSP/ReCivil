using UnityEngine;

namespace ReCivil {
    internal static class DesktopBundle {
        public static string Name {
            get {
                switch(Application.platform){
                    case RuntimePlatform.LinuxPlayer:return "recivil-linux.bundle";
                    case RuntimePlatform.OSXPlayer:return "recivil-macos.bundle";
                    default:return "recivil.bundle";
                }
            }
        }
    }
}
