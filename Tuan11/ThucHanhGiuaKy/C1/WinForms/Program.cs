using System;
using System.Windows.Forms;
namespace C1.WinForms
{
    internal static class Program
    {
        [STAThread] private static void Main()
        {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MenuForm());
        }
    }
    internal sealed class MenuForm : Form
    {
        public MenuForm()
        {
            Text="C1 – Windows Forms";Width=480;Height=210;StartPosition=FormStartPosition.CenterScreen;
            var layout=new FlowLayoutPanel { Dock=DockStyle.Fill,Padding=new Padding(22),FlowDirection=FlowDirection.TopDown };
            layout.Controls.Add(new Label { Text="Chọn bài tập Windows Forms",AutoSize=true,Font=new System.Drawing.Font("Segoe UI",14,System.Drawing.FontStyle.Bold) });
            var ban=new Button { Text="Bài 1 · Bán hàng",Width=390,Height=40 };ban.Click+=(s,e)=>new frmBanHang().ShowDialog(this);
            var phim=new Button { Text="Bài 2 · Đặt vé phim",Width=390,Height=40 };phim.Click+=(s,e)=>new frmDatVe().ShowDialog(this);
            layout.Controls.Add(ban);layout.Controls.Add(phim);Controls.Add(layout);
        }
    }
}
