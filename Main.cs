using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace ChgDirIco {

    static class Program {


        [STAThread]
        static void Main(string[] args) {

        	//const string ICON_FILENAME = "foldericon.ico";
        	
            //string lastDir = Properties.Settings.Default.LastDir;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length < 1) {
                MessageBox.Show("Supply a directory path as a command line argument", "Change Directory Icon");
                return;
            }

            string folderPath = args[0];
            if (!Directory.Exists(folderPath))
                return;
            var dialog = new OpenFileDialog {
                Title = "Select an icon for the folder",
                Filter = "Image Files|*.ico;*.png;*.bmp;*.jpg",
                CheckFileExists = true
            };
            string sourceIcon, targetIcon;
            if (dialog.ShowDialog() == DialogResult.OK) {
                string sourceImage = dialog.FileName;
                if (Path.GetExtension(sourceImage) == ".ico") {
                    sourceIcon = sourceImage;
                    //targetIcon = Path.Combine(folderPath, Path.GetFileName(sourceIcon));
                    //targetIcon = Path.Combine(folderPath, ICON_FILENAME);
                    targetIcon = GetUniqueFileName(folderPath, ".ico");
                } else {
                    string baseName = Path.GetFileName(sourceImage);
                    //baseName = Path.ChangeExtension(baseName, ".ico");
                    //baseName = ICON_FILENAME;
                    //sourceIcon = Path.Combine(folderPath, baseName);
                    sourceIcon = GetUniqueFileName(folderPath, ".ico");
                    targetIcon = sourceIcon;
                    IconMaker.SaveMultiIcon(sourceImage, targetIcon);
                }
				//MessageBox.Show(sourceIcon);
                //MessageBox.Show(targetIcon);
                //targetIcon = GetUniqueFileName(targetIcon);
                if (sourceIcon != targetIcon) {
                    /*
                	// Just to be safe, remove attributes
                    if (File.Exists(targetIcon)) {
	                    
 						FileAttributes attributes = File.GetAttributes(targetIcon);
						attributes &= ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System);
						File.SetAttributes(targetIcon, attributes);
						File.Delete(targetIcon);
					}
					*/
                    // copy and OVERWRITE
					File.Copy(sourceIcon, targetIcon, true);
                }
                // Delete old icon and desktop.ini file
                DeleteIconAndInifile(folderPath);
                Win32API.ApplyFolderIcon(folderPath, targetIcon);
				FileAttributes attrs = File.GetAttributes(targetIcon);
				attrs |= (FileAttributes.Hidden | FileAttributes.System); //this is not actually required
				File.SetAttributes(targetIcon, attrs);
            } else {
                //Offer to remove folder icon
                /*
                // We use MessageBoxOptions.ServiceNotification to make messagebox topmost
                DialogResult result = MessageBox.Show(
                    "Do you want to REMOVE folder icon?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.DefaultDesktopOnly | MessageBoxOptions.ServiceNotification
                    );
                */
                // The Vista TaskDIalog
                DialogResult result = (DialogResult) TaskDialogNet.Show(
                    Title: "Confirm",
                    MainMessage: "Do you want to REMOVE folder icon?",
                    AdditionalMessage: folderPath,
                    Buttons: TaskDialogNet.TaskDialogCommonButtons.Yes |
                             TaskDialogNet.TaskDialogCommonButtons.No
                );
                if (result == DialogResult.No)
                    return;
                DeleteIconAndInifile(folderPath);
                Win32API.ApplyFolderIcon(folderPath, "");
            }
        }


            /*if (args.Length == 2) {
                string folderPath = args[0];
                string ico = args[1];
                if (Directory.Exists(folderPath) && File.Exists(ico)) {
                    folderPath = Path.GetFullPath(folderPath);
                    ico = Path.GetFullPath(ico);
                    string targetIcon = Path.Combine(folderPath, Path.GetFileName(ico));
                    if (ico != targetIcon) {
                        File.Copy(ico, targetIcon, true); //OVERWRITE !
                    }
                    API.ApplyFolderIcon(folderPath, ico);
                }
            } else {
                Console.WriteLine("\n\tusage:\n\t\tChgDirIco dir_path icon_path");
            }*/




    /// <summary>
    /// Generates a unique file name in the specified directory using date and time.
    /// </summary>
    /// <param name="directory">Directory where the file will be created</param>
    /// <param name="extension">File extension including dot (e.g. ".txt")</param>
    /// <returns>Full path of a unique file name</returns>
        public static string GetUniqueFileName(string directory, string extension) {
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException($"Directory not found: {directory}");

            string fileName;
            string fullPath;
            int counter = 0;

            do {
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff"); // year-month-day-hour-minute-second-ms
                if (counter > 0)
                    timestamp += $"_{counter}"; // add counter if needed to avoid collisions

                fileName = timestamp + extension;
                fullPath = Path.Combine(directory, fileName);
                counter++;
            } while (File.Exists(fullPath));

            return fullPath;
        }

        public static string GetNextFilename(string outputFile, bool verbose = false) {
            if (!File.Exists(outputFile)) {
                return outputFile;
            }
            /*if (verbose)
                Console.WriteLine($"\"{outputFile}\" already exists.");*/
            string directory = Path.GetDirectoryName(outputFile);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(outputFile);
            string extension = Path.GetExtension(outputFile);
            int counter = 1;
            string newOutputFile;
            do {
                newOutputFile = Path.Combine(directory, $"{fileNameWithoutExtension}_{counter}{extension}");
                counter++;
            } while (File.Exists(newOutputFile));
            /*if (verbose)
                Console.WriteLine($"Using alternative filename: \"{newOutputFile}\"");*/
            return newOutputFile;
        }

        /// <summary>
        /// Parses the desktop.ini file in the specified folder,
        /// and deletes the icon file if it exists (even if hidden/system),
        /// then deletes the desktop.ini file itself.
        /// </summary>
        /// <param name="folderPath">Path to the folder containing desktop.ini</param>
        public static void DeleteIconAndInifile(string folderPath) {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder not found: {folderPath}");

            string iniPath = Path.Combine(folderPath, "desktop.ini");
            if (!File.Exists(iniPath))
                return; // no desktop.ini, nothing to do

            try {
                string iconPath = null;

                // Read lines of desktop.ini
                foreach (var line in File.ReadAllLines(iniPath)) {
                    string trimmed = line.Trim();

                    // Look for IconResource or IconFile entries
                    if (trimmed.StartsWith("IconResource=", StringComparison.OrdinalIgnoreCase)) {
                        // Format: IconResource=iconpath,0
                        int commaIndex = trimmed.IndexOf(',');
                        iconPath = commaIndex > 0 ? 
                                   trimmed.Substring(13, commaIndex - 13) : trimmed.Substring(13);
                        break;
                    } 
                    else if (trimmed.StartsWith("IconFile=", StringComparison.OrdinalIgnoreCase)) {
                        // Format: IconFile=iconpath
                        iconPath = trimmed.Substring(9);
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(iconPath)) {
                    // Resolve relative paths
                    if (!Path.IsPathRooted(iconPath))
                        iconPath = Path.Combine(folderPath, iconPath);

                    // Remove quotes if any
                    iconPath = iconPath.Trim('"');

                    // Delete the icon file if it exists
                    if (File.Exists(iconPath)) {
                        // Remove ReadOnly, Hidden, System attributes first
                        File.SetAttributes(iconPath, File.GetAttributes(iconPath) & 
                         ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
                        File.Delete(iconPath);
                    }
                }

                // Remove ReadOnly, Hidden, System attributes from desktop.ini before deleting
                File.SetAttributes(iniPath, File.GetAttributes(iniPath) & 
                 ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
                File.Delete(iniPath);
            } 
            catch (Exception ex) {
                Console.WriteLine($"Failed to remove folder icon: {ex.Message}");
            }
        }

    }
    

}
