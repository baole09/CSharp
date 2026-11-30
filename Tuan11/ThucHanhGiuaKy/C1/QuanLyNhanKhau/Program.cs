using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace C1.QuanLyNhanKhau
{
    internal static class Program
    { [STAThread] private static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new frmNhanKhau());} }
    public sealed class frmNhanKhau : Form
    {
        private readonly string cs=ConfigurationManager.ConnectionStrings["QLNK"].ConnectionString;
        private readonly TextBox txtMaHoKhau=new TextBox{Name="txtMaHoKhau",ReadOnly=true};
        private readonly TextBox txtDiaChi=new TextBox{Name="txtDiaChi",ReadOnly=true};
        private readonly TextBox txtTenChuHo=new TextBox{Name="txtTenChuHo",ReadOnly=true};
        private readonly TextBox txtMaNhanKhau=new TextBox{Name="txtMaNhanKhau",ReadOnly=true};
        private readonly TextBox txtHoTenNK=new TextBox{Name="txtHoTenNK",ReadOnly=true};
        private readonly TextBox txtNgaySinh=new TextBox{Name="txtNgaySinh",ReadOnly=true};
        private readonly RadioButton rdoNam=new RadioButton{Name="rdoNam",Text="Nam",AutoSize=true,Enabled=false};
        private readonly RadioButton rdoNu=new RadioButton{Name="rdoNu",Text="Nữ",AutoSize=true,Enabled=false};
        private readonly ComboBox cboCuTru=new ComboBox{Name="cboCuTru",DropDownStyle=ComboBoxStyle.DropDownList,Enabled=false};
        private readonly TextBox txtCMND=new TextBox{Name="txtCMND",ReadOnly=true};
        private readonly ListView lvHoKhau=new ListView{Name="lvHoKhau",Dock=DockStyle.Fill,FullRowSelect=true,View=View.Details,GridLines=true};
        private readonly ListView lvNhanKhau=new ListView{Name="lvNhanKhau",Dock=DockStyle.Fill,FullRowSelect=true,View=View.Details,GridLines=true};
        private readonly Button btnDocDuLieu=new Button{Name="btnDocDuLieu",Text="Đọc dữ liệu",Width=125};
        private readonly Button btnThoat=new Button{Name="btnThoat",Text="Thoát",Width=90};
        public frmNhanKhau()
        {
            Text="Quản lý nhân khẩu";Size=new Size(930,650);MinimumSize=new Size(780,500);StartPosition=FormStartPosition.CenterScreen;Font=new Font("Segoe UI",10);
            var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(14),ColumnCount=1,RowCount=3};
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,192));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            var info=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=4,RowCount=5};for(int i=0;i<4;i++)info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            Add(info,0,0,"Mã hộ khẩu",txtMaHoKhau);Add(info,2,0,"Mã nhân khẩu",txtMaNhanKhau);
            Add(info,0,1,"Địa chỉ",txtDiaChi);Add(info,2,1,"Họ tên NK",txtHoTenNK);
            Add(info,0,2,"Tên chủ hộ",txtTenChuHo);Add(info,2,2,"Ngày sinh",txtNgaySinh);
            Add(info,0,3,"Loại cư trú",cboCuTru);Add(info,2,3,"CMND",txtCMND);
            cboCuTru.Items.AddRange(new object[]{"Tạm trú","Thường trú"});
            var genders=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.LeftToRight};genders.Controls.Add(rdoNam);genders.Controls.Add(rdoNu);
            info.Controls.Add(new Label{Text="Giới tính",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},2,4);info.Controls.Add(genders,3,4);
            var lists=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2};lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            var a=new GroupBox{Text="Danh sách hộ khẩu",Dock=DockStyle.Fill};a.Controls.Add(lvHoKhau);
            var b=new GroupBox{Text="Danh sách nhân khẩu",Dock=DockStyle.Fill};b.Controls.Add(lvNhanKhau);
            lists.Controls.Add(a,0,0);lists.Controls.Add(b,1,0);
            var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft};buttons.Controls.Add(btnThoat);buttons.Controls.Add(btnDocDuLieu);
            root.Controls.Add(info,0,0);root.Controls.Add(lists,0,1);root.Controls.Add(buttons,0,2);Controls.Add(root);
            lvHoKhau.Columns.Add("Mã hộ khẩu",110);lvHoKhau.Columns.Add("Chủ hộ",160);lvHoKhau.Columns.Add("Địa chỉ",260);
            lvNhanKhau.Columns.Add("Mã NK",100);lvNhanKhau.Columns.Add("Họ tên",170);lvNhanKhau.Columns.Add("Ngày sinh",120);lvNhanKhau.Columns.Add("CMND",125);
            btnDocDuLieu.Click+=(s,e)=>DocHoKhau();lvHoKhau.SelectedIndexChanged+=(s,e)=>ChonHoKhau();lvNhanKhau.SelectedIndexChanged+=(s,e)=>ChonNhanKhau();
            btnThoat.Click+=(s,e)=>{if(MessageBox.Show("Bạn muốn thoát?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)Close();};
        }
        private static void Add(TableLayoutPanel g,int col,int row,string label,Control input)
        {g.Controls.Add(new Label{Text=label,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},col,row);input.Dock=DockStyle.Fill;g.Controls.Add(input,col+1,row);}
        private DataTable Query(string sql,SqlParameter parameter=null)
        {
            using(var conn=new SqlConnection(cs))using(var cmd=new SqlCommand(sql,conn))using(var da=new SqlDataAdapter(cmd))
            {if(parameter!=null)cmd.Parameters.Add(parameter);var dt=new DataTable();da.Fill(dt);return dt;}
        }
        private void DocHoKhau()
        {
            try
            {
                var dt=Query("SELECT h.MaHoKhau,h.DiaChi,n.TenNK AS TenChuHo FROM dbo.HoKhau h LEFT JOIN dbo.NhanKhau n ON h.ChuHo=n.MaNK ORDER BY h.MaHoKhau");
                lvHoKhau.Items.Clear();lvNhanKhau.Items.Clear();
                foreach(DataRow r in dt.Rows){var i=new ListViewItem(r["MaHoKhau"].ToString());i.SubItems.Add(r["TenChuHo"].ToString());i.SubItems.Add(r["DiaChi"].ToString());lvHoKhau.Items.Add(i);}
                if(lvHoKhau.Items.Count>0)lvHoKhau.Items[0].Selected=true;
            }
            catch(Exception ex){MessageBox.Show("Không đọc được QLNK. Hãy chạy Setup.sql.\n"+ex.Message);}
        }
        private void ChonHoKhau()
        {
            if(lvHoKhau.SelectedItems.Count==0)return;
            var i=lvHoKhau.SelectedItems[0];txtMaHoKhau.Text=i.Text;txtTenChuHo.Text=i.SubItems[1].Text;txtDiaChi.Text=i.SubItems[2].Text;
            lvNhanKhau.Items.Clear();XoaNhanKhau();
            try
            {
                var dt=Query("SELECT MaNK,TenNK,NgaySinh,GioiTinh,LoaiCuTru,CMND FROM dbo.NhanKhau WHERE MaHK=@ma ORDER BY MaNK",new SqlParameter("@ma",SqlDbType.NVarChar,20){Value=i.Text});
                foreach(DataRow r in dt.Rows)
                {var item=new ListViewItem(r["MaNK"].ToString()){Tag=r};item.SubItems.Add(r["TenNK"].ToString());item.SubItems.Add(((DateTime)r["NgaySinh"]).ToString("dd/MM/yyyy"));item.SubItems.Add(r["CMND"].ToString());lvNhanKhau.Items.Add(item);}
            }
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
        private void ChonNhanKhau()
        {
            if(lvNhanKhau.SelectedItems.Count==0)return;
            var r=(DataRow)lvNhanKhau.SelectedItems[0].Tag;
            txtMaNhanKhau.Text=r["MaNK"].ToString();txtHoTenNK.Text=r["TenNK"].ToString();txtNgaySinh.Text=((DateTime)r["NgaySinh"]).ToString("dd/MM/yyyy");
            bool nam=(bool)r["GioiTinh"];rdoNam.Checked=nam;rdoNu.Checked=!nam;cboCuTru.SelectedIndex=(bool)r["LoaiCuTru"]?1:0;txtCMND.Text=r["CMND"].ToString();
        }
        private void XoaNhanKhau(){txtMaNhanKhau.Clear();txtHoTenNK.Clear();txtNgaySinh.Clear();txtCMND.Clear();rdoNam.Checked=false;rdoNu.Checked=false;cboCuTru.SelectedIndex=-1;}
    }
}
