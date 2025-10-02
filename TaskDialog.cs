/* Vista Task Dialog */
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

/*
    // Usage:
    DialogResult result = (DialogResult) TaskDialogNet.Show(
        Title: "Confirm",
        MainMessage: "Do you want to REMOVE folder icon?",
        AdditionalMessage: folderPath,
        Buttons: TaskDialogNet.TaskDialogCommonButtons.Yes |
                 TaskDialogNet.TaskDialogCommonButtons.No
    );
    if (result == DialogResult.No)
        return;

*/


class TaskDialogNet {
    [DllImport("comctl32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int TaskDialog(
        IntPtr hwndParent,
        IntPtr hInstance,
        string pszWindowTitle,
        string pszMainInstruction,
        string pszContent,
        int dwCommonButtons,
        IntPtr pszIcon,
        out int pnButton);

    [Flags]
    public enum TaskDialogCommonButtons
    {
        Ok = 0x0001,
        Yes = 0x0002,
        No = 0x0004,
        Cancel = 0x0008,
        Retry = 0x0010,
        Close = 0x0020
    }

    public static int Show(string Title = "", string MainMessage = "",string AdditionalMessage = "", TaskDialogCommonButtons Buttons = TaskDialogCommonButtons.Ok )
    {
        int buttonPressed;
        TaskDialog(IntPtr.Zero,
                   IntPtr.Zero,
                   Title,
                   MainMessage,
                   AdditionalMessage,
                   //(int)(TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No | TaskDialogCommonButtons.Cancel),
                   (int)Buttons,
                   IntPtr.Zero,
                   out buttonPressed);

        return buttonPressed;
    }
}
