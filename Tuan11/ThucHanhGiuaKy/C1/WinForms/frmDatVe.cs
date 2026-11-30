using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace C1.WinForms
{
    public sealed class frmDatVe : Form
    {
        private readonly TextBox txtTenKH=new TextBox { Name="txtTenKH" };
        private readonly TextBox txtDiaChi=new TextBox { Name="txtDiaChi" };
        private readonly TextBox txtDienThoai=new TextBox { Name="txtDienThoai" };
        private readonly ComboBox cboTenPhim=new ComboBox { Name="cboTenPhim",DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly ComboBox cboGioChieu=new ComboBox { Name="cboGioChieu",DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly NumericUpDown numSoVe=new NumericUpDown { Name="numSoVe",Minimum=1,Maximum=20,Value=1 };
        private readonly DateTimePicker dtpNgayChieu=new DateTimePicker { Name="dtpNgayChieu",Format=DateTimePickerFormat.Short };
        private readonly Button btnDatVe=new Button { Name="btnDatVe",Text="Đặt vé",Width=120 };
        private readonly DataGridView dgvDSDatVe=new DataGridView { Name="dgvDSDatVe",Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill };
        private readonly DataTable dtDSDatVe=new DataTable("DSDatVe");
        private readonly ErrorProvider errors=new ErrorProvider();
        public frmDatVe()
        {
            Text="Đặt vé xem phim";Size=new Size(870,620);MinimumSize=new Size(670,470);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
            var root=new TableLayoutPanel { Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=1,RowCount=2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,185));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var grid=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=4,RowCount=4 };
            for(int i=0;i<4;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            Add(grid,0,0,"Tên khách",txtTenKH);Add(grid,2,0,"Số điện thoại",txtDienThoai);
            Add(grid,0,1,"Địa chỉ",txtDiaChi);Add(grid,2,1,"Tên phim",cboTenPhim);
            Add(grid,0,2,"Giờ chiếu",cboGioChieu);Add(grid,2,2,"Số vé",numSoVe);
            Add(grid,0,3,"Ngày chiếu",dtpNgayChieu);grid.Controls.Add(btnDatVe,3,3);
            root.Controls.Add(grid,0,0);root.Controls.Add(dgvDSDatVe,0,1);Controls.Add(root);
            errors.ContainerControl=this;
            Load+=(s,e)=>KhoiTao();btnDatVe.Click+=(s,e)=>DatVe();
            txtTenKH.Validating+=(s,e)=>Mark(txtTenKH,!string.IsNullOrWhiteSpace(txtTenKH.Text),"Tên khách không được để trống",e);
            txtDiaChi.Validating+=(s,e)=>Mark(txtDiaChi,!string.IsNullOrWhiteSpace(txtDiaChi.Text),"Địa chỉ không được để trống",e);
            txtDienThoai.Validating+=(s,e)=>Mark(txtDienThoai,Regex.IsMatch(txtDienThoai.Text.Trim(),@"^[0-9]+$"),"Điện thoại chỉ gồm chữ số",e);
        }
        private static void Add(TableLayoutPanel g,int col,int row,string label,Control input)
        {g.Controls.Add(new Label { Text=label,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft },col,row);input.Dock=DockStyle.Fill;g.Controls.Add(input,col+1,row);}
        private void KhoiTao()
        {
            cboTenPhim.Items.AddRange(new object[]{"Để mai tính","Bão táp sa mạc","Cô gái đi tìm tình yêu","Cuốn sách của Eli"});
            cboGioChieu.Items.AddRange(new object[]{"14h","16h","18h","20h","22h"});
            cboTenPhim.SelectedIndex=0;cboGioChieu.SelectedIndex=0;dtpNgayChieu.Value=DateTime.Today;
            dtDSDatVe.Columns.Add("TenKH",typeof(string));dtDSDatVe.Columns.Add("DiaChi",typeof(string));dtDSDatVe.Columns.Add("DienThoai",typeof(string));
            dtDSDatVe.Columns.Add("TenPhim",typeof(string));dtDSDatVe.Columns.Add("GioChieu",typeof(string));dtDSDatVe.Columns.Add("NgayChieu",typeof(DateTime));dtDSDatVe.Columns.Add("SoVe",typeof(int));
            dgvDSDatVe.DataSource=dtDSDatVe;
            string[] headers={"Tên KH","Địa chỉ","Số ĐT","Tên phim","Giờ","Ngày chiếu","Số vé"};
            for(int i=0;i<headers.Length;i++)dgvDSDatVe.Columns[i].HeaderText=headers[i];
            dgvDSDatVe.Columns["NgayChieu"].DefaultCellStyle.Format="dd/MM/yyyy";
        }
        private void Mark(Control c,bool valid,string message,System.ComponentModel.CancelEventArgs e)
        { errors.SetError(c,valid?"":message);e.Cancel=!valid; }
        private void DatVe()
        {
            if(!ValidateChildren())return;
            dtDSDatVe.Rows.Add(txtTenKH.Text.Trim(),txtDiaChi.Text.Trim(),txtDienThoai.Text.Trim(),cboTenPhim.Text,cboGioChieu.Text,dtpNgayChieu.Value.Date,(int)numSoVe.Value);
            MessageBox.Show("Đặt vé thành công.","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
