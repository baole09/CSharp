using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace C1.WinForms
{
    public sealed class frmBanHang : Form
    {
        private sealed class MatHang
        {
            public string Ten { get; }
            public decimal DonGia { get; }
            public MatHang(string ten, decimal donGia) { Ten=ten;DonGia=donGia; }
            public override string ToString() => Ten;
        }
        private readonly TextBox txtMaHoaDon=new TextBox { Name="txtMaHoaDon" };
        private readonly DateTimePicker datNgayLap=new DateTimePicker { Name="datNgayLap",Format=DateTimePickerFormat.Short };
        private readonly TextBox txtKhachHang=new TextBox { Name="txtKhachHang" };
        private readonly TextBox txtLienLac=new TextBox { Name="txtLienLac" };
        private readonly ComboBox cboMatHang=new ComboBox { Name="cboMatHang",DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly TextBox txtDonGia=new TextBox { Name="txtDonGia",ReadOnly=true };
        private readonly TextBox txtSoLuong=new TextBox { Name="txtSoLuong" };
        private readonly ListView lvDanhSach=new ListView { Name="lvDanhSach",Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,GridLines=true };
        private readonly Button btnChonMua=new Button { Name="btnChonMua",Text="Chọn mua",Width=115 };
        private readonly Button btnBoChon=new Button { Name="btnBoChon",Text="Bỏ chọn",Width=115 };
        private readonly TextBox txtTongTien=new TextBox { Name="txtTongTien",ReadOnly=true };
        private readonly ErrorProvider errors=new ErrorProvider();
        private readonly CultureInfo vi=new CultureInfo("vi-VN");
        public frmBanHang()
        {
            Text="Bán hàng";Size=new Size(850,640);StartPosition=FormStartPosition.CenterParent;
            MinimumSize=new Size(680,520);Font=new Font("Segoe UI",10);
            var root=new TableLayoutPanel { Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=1,RowCount=4 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,122));
            root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,55));
            var info=new TableLayoutPanel { Dock=DockStyle.Fill,ColumnCount=4,RowCount=2 };
            for(int i=0;i<4;i++)info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            Add(info,0,0,"Mã hóa đơn",txtMaHoaDon);Add(info,2,0,"Ngày lập",datNgayLap);
            Add(info,0,1,"Khách hàng",txtKhachHang);Add(info,2,1,"Liên lạc",txtLienLac);
            var buy=new GroupBox { Dock=DockStyle.Fill,Text="Chọn mua" };
            var grid=new TableLayoutPanel { Dock=DockStyle.Fill,Padding=new Padding(8),ColumnCount=5,RowCount=2 };
            for(int i=0;i<5;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,20));
            grid.Controls.Add(new Label { Text="Mặt hàng",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft },0,0);
            grid.Controls.Add(cboMatHang,1,0);grid.Controls.Add(new Label { Text="Đơn giá",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft },2,0);grid.Controls.Add(txtDonGia,3,0);
            grid.Controls.Add(new Label { Text="Số lượng",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft },0,1);grid.Controls.Add(txtSoLuong,1,1);
            grid.Controls.Add(btnChonMua,3,1);grid.Controls.Add(btnBoChon,4,1);buy.Controls.Add(grid);
            root.Controls.Add(info,0,0);root.Controls.Add(buy,0,1);root.Controls.Add(lvDanhSach,0,2);
            var bottom=new FlowLayoutPanel { Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft };
            txtTongTien.Width=170;bottom.Controls.Add(txtTongTien);bottom.Controls.Add(new Label { Text="Tổng tiền (đồng)",AutoSize=true,Padding=new Padding(5,8,5,0) });
            root.Controls.Add(bottom,0,3);Controls.Add(root);
            lvDanhSach.Columns.Add("Mặt hàng",230);lvDanhSach.Columns.Add("Đơn giá",150);lvDanhSach.Columns.Add("Số lượng",110);lvDanhSach.Columns.Add("Thành tiền",160);
            Load+=(s,e)=>KhoiTao();cboMatHang.SelectedIndexChanged+=(s,e)=>ChonMatHang();btnChonMua.Click+=(s,e)=>ChonMua();btnBoChon.Click+=(s,e)=>BoChon();
            txtMaHoaDon.Validating+=(s,e)=>ValidateInvoice();txtKhachHang.Validating+=(s,e)=>ValidateName();txtSoLuong.Validating+=(s,e)=>ValidateQuantity();
            datNgayLap.Validating+=(s,e)=>ValidateDate();errors.ContainerControl=this;
        }
        private static void Add(TableLayoutPanel g,int col,int row,string label,Control input)
        {g.Controls.Add(new Label { Text=label,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft },col,row);input.Dock=DockStyle.Fill;g.Controls.Add(input,col+1,row);}
        private void KhoiTao()
        { cboMatHang.Items.AddRange(new object[]{new MatHang("Samsung N148",5500000m),new MatHang("Máy bộ",4500000m),new MatHang("Tivi",2300000m)});datNgayLap.Value=DateTime.Today;txtTongTien.Text=0m.ToString("N0",vi);cboMatHang.SelectedIndex=0; }
        private void ChonMatHang()
        { var p=cboMatHang.SelectedItem as MatHang;txtDonGia.Text=p==null?"":p.DonGia.ToString("N0",vi);txtSoLuong.Text="1"; }
        private bool Mark(Control control,bool ok,string message)
        {errors.SetError(control,ok?"":message);return ok;}
        private bool ValidateInvoice()=>Mark(txtMaHoaDon,Regex.IsMatch(txtMaHoaDon.Text.Trim(),@"^HD-[0-9]+$",RegexOptions.IgnoreCase),"Dùng dạng HD-01, HD-2, ...");
        private bool ValidateName()=>Mark(txtKhachHang,!string.IsNullOrWhiteSpace(txtKhachHang.Text),"Nhập tên khách hàng.");
        private bool ValidateDate()=>Mark(datNgayLap,datNgayLap.Value.Date<=DateTime.Today,"Ngày lập không ở tương lai.");
        private bool ValidateQuantity()=>Mark(txtSoLuong,int.TryParse(txtSoLuong.Text,out int n)&&n>0,"Số lượng phải là số nguyên dương.");
        private void ChonMua()
        {
            if(!ValidateInvoice()|!ValidateName()|!ValidateDate()|!ValidateQuantity())return;
            var p=cboMatHang.SelectedItem as MatHang;if(p==null)return;
            int n=int.Parse(txtSoLuong.Text);var item=new ListViewItem(p.Ten) { Tag=p.DonGia*(decimal)n };
            item.SubItems.Add(p.DonGia.ToString("N0",vi));item.SubItems.Add(n.ToString());item.SubItems.Add(((decimal)item.Tag).ToString("N0",vi));
            lvDanhSach.Items.Add(item);TongTien();
        }
        private void BoChon()
        { if(lvDanhSach.SelectedItems.Count==0) { MessageBox.Show("Chọn một mặt hàng trong danh sách.");return; }
          if(MessageBox.Show("Bỏ mặt hàng đang chọn?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
          lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);TongTien(); }
        private void TongTien()=>txtTongTien.Text=lvDanhSach.Items.Cast<ListViewItem>().Sum(i=>(decimal)i.Tag).ToString("N0",vi);
    }
}
