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
            var iniPath = Path.Combine(targetFolderPath, "desktop.ini");
            if (File.Exists(iniPath)) {
                //remove hidden and system attributes to make ini file writable
                File.SetAttributes(
                   iniPath,
                   File.GetAttributes(iniPath) &
                   ~(FileAttributes.Hidden | FileAttributes.System));
            }

            //create new ini file with the required contents
            var iniContents = new StringBuilder()
                .AppendLine("[.ShellClassInfo]")
                //.AppendLine("IconResource=" + iconFilePath + ",0")
                .AppendLine("IconResource=icon.ico,0")
                //.AppendLine("IconFile=" + iconFilePath)
                .AppendLine("IconFile=icon.ico")
                .AppendLine("IconIndex=0")
                .ToString();
            File.WriteAllText(iniPath, iniContents);

            //hide the ini file and set it as system
            File.SetAttributes(
               iniPath,
               File.GetAttributes(iniPath) | FileAttributes.Hidden | FileAttributes.System);
            //set the folder as system
            File.SetAttributes(
                targetFolderPath,
                File.GetAttributes(targetFolderPath) | FileAttributes.System);
        }

        static void Main(string[] args) {

            if (args.Length == 2) {
                string dir = args[0];
                string ico = args[1];
                if (Directory.Exists(dir) && File.Exists(ico)) {
                    File.Copy(ico, Path.Combine(dir, "icon.ico"), true);
                    ApplyFolderIcon(dir, ico);
                }
            }
        }

    } //class

} //namespace
