using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\User\Desktop\study2025\library\result_file.txt";

            while (true)
            {
                int result = NativeMethods.MessageBox(IntPtr.Zero, "guess a number (1-100)", ".NET + user32.dll", (uint)MB_BTN.OKCANCEL);

                if (result == (int)RES.CANCEL)
                    break;

                int low = 1;
                int high = 100;
                int tries = 1;

                while (low <= high)
                {
                    int mid = (low + high) / 2;

                    result = NativeMethods.MessageBox(IntPtr.Zero, $"is your number {mid}", ".NET + user32.dll", (uint)MB_BTN.YESNO);

                    if (result == (int)RES.YES)
                    {
                       
                        int save = NativeMethods.MessageBox(IntPtr.Zero, "save data?", ".NET + user32.dll", (uint)MB_BTN.YESNO);

                        if (save == (int)RES.YES)
                        {
                            DateTime t = DateTime.Now;
                            File.AppendAllText(path, $"Current datetime:{t}\n" +
                                $" загадане число: {mid}\n" +
                                $" номер спроби: {tries}\n______________________________________\n");
                        }

                        break;
                    }
                    else if (result == (int)RES.NO)
                    {
                        
                        int bigger = NativeMethods.MessageBox(IntPtr.Zero,
                            $"more than {mid}?",
                            ".NET + user32.dll", (uint)MB_BTN.YESNO);

                        if (bigger == (int)RES.YES)
                            low = mid + 1;   
                        else
                            high = mid - 1;  
                    }
                    tries += 1;
                    
                }

                int again = NativeMethods.MessageBox(IntPtr.Zero, "do you want to play again?", ".NET + user32.dll", (uint)MB_BTN.YESNO);

                if (again == (int)RES.NO)
                    break;
            }     
         
        }


    }


    public enum MB_BTN
    {
        OK = 0x00000000,
        OKCANCEL = 0x00000001,
        YESNOCANCEL = 0x00000003,
        YESNO = 0x00000004,
        RETRYCANCEL = 0x00000005,      
    }

    public enum MB_ICON
    {
        HAND = 0x00000010,
        QUESTION = 0x00000020,
        EXCLAMATION = 0x00000040,
        ASTERISK = 0x00000080,
    }

    public enum RES
    {
        OK = 1,
        CANCEL = 2,
        ABORT = 3,
        IGNORE = 4,
        RETRY = 5,
        YES = 6,
        NO = 7,
    }
}
