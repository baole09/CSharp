using System;
using System.Drawing;
using System.Windows.Forms;
namespace C2.HocSinhDB
{
    internal static class Program
    {
        [STAThread] private static void Main()
        {Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new ModeForm());}
    }
    internal sealed class ModeForm : Form
    {
        public ModeForm()
        {
            Text="Danh sách học sinh · Chọn công nghệ";Width=470;Height=190;StartPosition=FormStartPosition.CenterScreen;
            var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(20)};
            var ado=new Button{Text="ADO.NET",Width=180,Height=65};ado.Click+=(s,e)=>new FrmDanhSachHocSinh(new AdoStore()).ShowDialog(this);
            var linq=new Button{Text="LINQ to SQL",Width=180,Height=65};linq.Click+=(s,e)=>new FrmDanhSachHocSinh(new LinqStore()).ShowDialog(this);
            panel.Controls.Add(ado);panel.Controls.Add(linq);Controls.Add(panel);
        }
    }
    public sealed class FrmDanhSachHocSinh : Form
    {
        private readonly IHocSinhStore store;
        private readonly ComboBox cboLopHoc=new ComboBox{Name="cboLopHoc",DropDownStyle=ComboBoxStyle.DropDownList,Width=240};
        private readonly ListView lvDanhSach=new ListView{Name="lvDanhSachHocSinh",Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,GridLines=true};
        private readonly Label lblSiSo=new Label{Name="lblSiSo",AutoSize=true,Text="Sĩ số: 0",Font=new Font("Segoe UI",11,FontStyle.Bold)};
        private readonly Button btnThoat=new Button{Name="btnThoat",Text="Thoát",Width=105};
        internal FrmDanhSachHocSinh(IHocSinhStore store)
        {
            this.store=store;Text="Danh sách học sinh";Size=new Size(860,580);MinimumSize=new Size(670,430);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",10);
            var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(16),RowCount=3};
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,56));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            var header=new FlowLayoutPanel{Dock=DockStyle.Fill};header.Controls.Add(new Label{Text="Lớp học:",AutoSize=true,Padding=new Padding(3,7,8,0)});header.Controls.Add(cboLopHoc);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft};footer.Controls.Add(btnThoat);footer.Controls.Add(lblSiSo);
            root.Controls.Add(header,0,0);root.Controls.Add(lvDanhSach,0,1);root.Controls.Add(footer,0,2);Controls.Add(root);
            lvDanhSach.Columns.Add("Mã HS",100);lvDanhSach.Columns.Add("Họ tên",200);lvDanhSach.Columns.Add("Giới tính",100);lvDanhSach.Columns.Add("Tuổi",75);lvDanhSach.Columns.Add("Tên lớp",150);
            Load+=(s,e)=>LoadData();cboLopHoc.SelectedIndexChanged+=(s,e)=>LoadStudents();
            btnThoat.Click+=(s,e)=>Close();FormClosing+=(s,e)=>{if(MessageBox.Show("Bạn muốn thoát?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)e.Cancel=true;};
        }
        private void LoadData()
        {
            try
            {cboLopHoc.DataSource=store.LopHoc();cboLopHoc.DisplayMember="TenLop";cboLopHoc.ValueMember="MaLop";
             if(cboLopHoc.Items.Count>0)cboLopHoc.SelectedIndex=0;LoadStudents();}
            catch(Exception ex){MessageBox.Show("Không thể đọc HocSinhDB. Chạy Setup.sql và kiểm tra kết nối.\n"+ex.Message);}
        }
        private void LoadStudents()
        {
            var lop=cboLopHoc.SelectedItem as LopInfo;if(lop==null)return;
            try
            {
                lvDanhSach.Items.Clear();var rows=store.HocSinh(lop.MaLop);
                foreach(var h in rows)
                {var item=new ListViewItem(h.MaHS.Trim());item.SubItems.Add(h.HoLot+" "+h.TenHS);item.SubItems.Add(h.GioiTinh?"Nam":"Nữ");
                 item.SubItems.Add((DateTime.Today.Year-h.NamSinh).ToString());item.SubItems.Add(h.TenLop);lvDanhSach.Items.Add(item);}
                lblSiSo.Text="Sĩ số: "+rows.Count;
            }
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}
