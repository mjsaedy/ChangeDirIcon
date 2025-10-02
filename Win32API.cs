using System;
using System.IO;
using System.Runtime.InteropServices;

static class Win32API {
        [DllImport("Shell32.dll", CharSet = CharSet.Auto)]
        static extern UInt32 SHGetSetFolderCustomSettings(ref LPSHFOLDERCUSTOMSETTINGS pfcs, string pszPath, UInt32 dwReadWrite);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        struct LPSHFOLDERCUSTOMSETTINGS {
            public UInt32 dwSize;
            public UInt32 dwMask;
            public IntPtr pvid;
            public string pszWebViewTemplate;
            public UInt32 cchWebViewTemplate;
            public string pszWebViewTemplateVersion;
            public string pszInfoTip;
            public UInt32 cchInfoTip;
            public IntPtr pclsid;
            public UInt32 dwFlags;
            public string pszIconFile;
            public UInt32 cchIconFile;
            public int iIconIndex;
            public string pszLogo;
            public UInt32 cchLogo;
        }

        const UInt32 FCS_READ = 0x00000001;
        const UInt32 FCS_FORCEWRITE = 0x00000002;
        const UInt32 FCS_WRITE = FCS_FORCEWRITE;

        public static void ApplyFolderIcon(string targetFolderPath, string iconFilePath) {

            LPSHFOLDERCUSTOMSETTINGS FolderSettings = new LPSHFOLDERCUSTOMSETTINGS();
            FolderSettings.dwMask = 0x10;
            //FolderSettings.pszIconFile = iconFilePath;
            FolderSettings.pszIconFile = Path.GetFileName(iconFilePath);
            FolderSettings.iIconIndex = 0;

            string pszPath = targetFolderPath;
            UInt32 HRESULT = SHGetSetFolderCustomSettings(ref FolderSettings, pszPath, FCS_WRITE);
            // if the return value is zero (S_OK) it means the functon succeeded
            //Console.WriteLine(HRESULT.ToString("x"));
            //Console.ReadLine();

        }
    }