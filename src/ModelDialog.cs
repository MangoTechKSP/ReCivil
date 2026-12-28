using System;
using System.Runtime.InteropServices;

namespace ReCivil {
    internal static class ModelDialog {
        [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
        struct OpenFile {
            public int Size;
            public IntPtr Owner,Instance;
            public string Filter;
            public IntPtr CustomFilter;
            public int CustomSize,FilterIndex;
            public IntPtr File;
            public int MaxFile;
            public IntPtr FileTitle;
            public int MaxTitle;
            public string StartDirectory,Title;
            public int Flags;
            public ushort Offset,Extension;
            public string DefaultExtension;
            public IntPtr Data,Hook,Template,Reserved;
            public int ReservedSize,ExtraFlags;
        }
        [DllImport("comdlg32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
        static extern bool GetOpenFileNameW(ref OpenFile dialog);
        [DllImport("user32.dll")]
        static extern IntPtr GetActiveWindow();
        [DllImport("comdlg32.dll")]
        static extern int CommDlgExtendedError();
        internal static string Open(string title){
            const int length=32768;
            IntPtr buffer=Marshal.AllocHGlobal(2*length);
            try{
                Marshal.WriteInt16(buffer,0);
                var options=new OpenFile{
                    Size=Marshal.SizeOf(typeof(OpenFile)),Owner=GetActiveWindow(),
                    Filter="Wavefront OBJ\0*.obj\0\0",FilterIndex=1,Title=title,File=buffer,
                    MaxFile=length,DefaultExtension="obj",Flags=0x80000|0x1000|0x800|0x8|0x4
                };
                if(GetOpenFileNameW(ref options))return Marshal.PtrToStringUni(buffer);
                int error=CommDlgExtendedError();
                if(error!=0)throw new InvalidOperationException("Windows "+error);
                return null;
            }finally{Marshal.FreeHGlobal(buffer);}
        }
    }
}
