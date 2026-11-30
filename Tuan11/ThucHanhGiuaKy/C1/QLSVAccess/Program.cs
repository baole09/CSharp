using System;
using System.IO;
using System.Windows.Forms;
namespace C1.QLSVAccess
{
    internal static class Program
    {
        [STAThread] private static void Main()
        {
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ThucHanhFinal","C1");
            AppDomain.CurrentDomain.SetData("DataDirectory",path);
            Application.Run(new QuanLyHocSinh());
        }
    }
}
