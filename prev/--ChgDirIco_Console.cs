using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
//using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;

namespace ConsoleApp1 {

    class Program1 {

        private static void ApplyFolderIcon(string targetFolderPath, string iconFilePath) {

            LPSHFOLDERCUSTOMSETTINGS FolderSettings = new LPSHFOLDERCUSTOMSETTINGS();
            FolderSettings.dwMask = 0x10;
            //FolderSettings.pszIconFile = iconFilePath;
            FolderSettings.pszIconFile = Path.GetFileName(iconFilePath);
            FolderSettings.iIconIndex = 0;

            UInt32 FCS_READ = 0x00000001;
            UInt32 FCS_FORCEWRITE = 0x00000002;
            UInt32 FCS_WRITE = FCS_FORCEWRITE;

            string pszPath = targetFolderPath;
            UInt32 HRESULT = SHGetSetFolderCustomSettings(ref FolderSettings, pszPath, FCS_WRITE);
            // if the return value is zero (S_OK) it means the functon succeeded
            //Console.WriteLine(HRESULT.ToString("x"));
            //Console.ReadLine();

        }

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

        static void Main(string[] args) {

            if (args.Length == 2) {
                string dir = args[0];
                string ico = args[1];
                if (Directory.Exists(dir) && File.Exists(ico)) {
                    dir = Path.GetFullPath(dir);
                    ico = Path.GetFullPath(ico);
                    string folderIco = Path.Combine(dir, Path.GetFileName(ico));
                    if (ico != folderIco) {
                        File.Copy(ico, folderIco, true); //OVERWRITE !
                    }
                    ApplyFolderIcon(dir, ico);
                }
            } else {
                Console.WriteLine("\n\tusage:\n\t\tChgDirIco dir_path icon_path");
            }
        }

    } //class

} //namespace
