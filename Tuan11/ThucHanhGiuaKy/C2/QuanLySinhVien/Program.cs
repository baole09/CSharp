using System;
using System.Drawing;
using System.Windows.Forms;
namespace C2.QuanLySinhVien
{
    internal static class Program
    { [STAThread] private static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new ModeForm());} }
    internal sealed class ModeForm : Form
    {
        public ModeForm()
        {
            Text="Quản lý sinh viên · Chọn công nghệ";Width=470;Height=185;StartPosition=FormStartPosition.CenterScreen;
            var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18)};
            var a=new Button{Text="ADO.NET",Width=180,Height=65};a.Click+=(s,e)=>new FrmQuanLySinhVien(new AdoStore()).ShowDialog(this);
            var l=new Button{Text="LINQ to SQL",Width=180,Height=65};l.Click+=(s,e)=>new FrmQuanLySinhVien(new LinqStore()).ShowDialog(this);
            panel.Controls.Add(a);panel.Controls.Add(l);Controls.Add(panel);
        }
    }
    public sealed class FrmQuanLySinhVien : Form
    {
        private readonly ISinhVienStore store;
        private readonly DataGridView gridDanhSachHocSinh=new DataGridView{Name="gridDanhSachHocSinh",Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
        private readonly ComboBox cboLopHoc=new ComboBox{Name="cboLopHoc",DropDownStyle=ComboBoxStyle.DropDownList};
        private readonly RadioButton radNam=new RadioButton{Name="radNam",Text="Nam",AutoSize=true};
        private readonly RadioButton radNu=new RadioButton{Name="radNu",Text="Nữ",AutoSize=true};
        private readonly TextBox txtHoTen=new TextBox{Name="txtHoTen"};
        private readonly TextBox txtKhoa=new TextBox{Name="txtKhoa"};
        private readonly TextBox txtDiaChi=new TextBox{Name="txtDiaChi"};
        private readonly DateTimePicker datNgaySinh=new DateTimePicker{Name="datNgaySinh",Format=DateTimePickerFormat.Short};
        private readonly Button btnThem=new Button{Name="btnThem",Text="Thêm"};
        private readonly Button btnCapNhat=new Button{Name="btnCapNhat",Text="Cập nhật"};
        private readonly Button btnXoa=new Button{Name="btnXoa",Text="Xóa"};
        private readonly Button btnThoat=new Button{Name="btnThoat",Text="Thoát"};
        private int? selectedId;
        private bool loading;
        internal FrmQuanLySinhVien(ISinhVienStore store)
        {
            this.store=store;Text="Quản lý sinh viên";Size=new Size(1100,680);MinimumSize=new Size(840,540);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",10);
            var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(15),RowCount=3};
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,160));root.RowStyles.Add(new RowStyle(SizeType.Absolute,55));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var info=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=4,RowCount=4};for(int i=0;i<4;i++)info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            Add(info,0,0,"Họ tên",txtHoTen);Add(info,2,0,"Khoa",txtKhoa);
            Add(info,0,1,"Lớp học",cboLopHoc);Add(info,2,1,"Ngày sinh",datNgaySinh);
            Add(info,0,2,"Địa chỉ",txtDiaChi);info.Controls.Add(new Label{Text="Giới tính",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},2,2);
            var gender=new FlowLayoutPanel{Dock=DockStyle.Fill};gender.Controls.Add(radNam);gender.Controls.Add(radNu);info.Controls.Add(gender,3,2);
            var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};foreach(var b in new[]{btnThem,btnCapNhat,btnXoa,btnThoat}){b.Width=120;actions.Controls.Add(b);}
            root.Controls.Add(info,0,0);root.Controls.Add(actions,0,1);root.Controls.Add(gridDanhSachHocSinh,0,2);Controls.Add(root);
            gridDanhSachHocSinh.AutoGenerateColumns=false;
            AddColumn("MaSV","Mã SV",70);AddColumn("HoTen","Họ tên",180);AddColumn("Khoa","Khoa",120);AddColumn("TenLop","Lớp",135);
            AddColumn("GioiTinhText","Giới tính",85);AddColumn("NgaySinh","Ngày sinh",110,"dd/MM/yyyy");AddColumn("DiaChi","Địa chỉ",180);
            Load+=(s,e)=>LoadData();gridDanhSachHocSinh.SelectionChanged+=(s,e)=>GridChanged();
            btnThem.Click+=(s,e)=>AddStudent();btnCapNhat.Click+=(s,e)=>UpdateStudent();btnXoa.Click+=(s,e)=>DeleteStudent();
            btnThoat.Click+=(s,e)=>Close();FormClosing+=(s,e)=>{if(MessageBox.Show("Bạn muốn thoát?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)e.Cancel=true;};
        }
        private static void Add(TableLayoutPanel g,int col,int row,string label,Control input)
        {g.Controls.Add(new Label{Text=label,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},col,row);input.Dock=DockStyle.Fill;g.Controls.Add(input,col+1,row);}
        private void AddColumn(string property,string header,int width,string format=null)
        {var c=new DataGridViewTextBoxColumn{DataPropertyName=property,HeaderText=header,Width=width};if(format!=null)c.DefaultCellStyle.Format=format;gridDanhSachHocSinh.Columns.Add(c);}
        private void LoadData()
        {
            try
            {
                loading=true;cboLopHoc.DataSource=store.GetClasses();cboLopHoc.DisplayMember="TenLop";cboLopHoc.ValueMember="MaLop";
                RefreshGrid();ResetInput();
            }
            catch(Exception ex){MessageBox.Show("Không thể đọc QuanLySinhVien. Chạy Setup.sql và kiểm tra SQLEXPRESS.\n"+ex.Message);}
            finally{loading=false;}
        }
        private void RefreshGrid(int? selectId=null)
        {
            loading=true;try
            {gridDanhSachHocSinh.DataSource=store.GetStudents();gridDanhSachHocSinh.ClearSelection();selectedId=null;
             if(selectId.HasValue)foreach(DataGridViewRow row in gridDanhSachHocSinh.Rows)
                 if(((SinhVienInfo)row.DataBoundItem).MaSV==selectId.Value){row.Selected=true;gridDanhSachHocSinh.CurrentCell=row.Cells[0];selectedId=selectId;break;}}
            finally{loading=false;}
            if(selectedId.HasValue)GridChanged();
        }
        private void ResetInput()
        {selectedId=null;txtHoTen.Clear();txtKhoa.Clear();txtDiaChi.Clear();radNam.Checked=false;radNu.Checked=false;datNgaySinh.Value=DateTime.Today;
         if(cboLopHoc.Items.Count>0)cboLopHoc.SelectedIndex=0;gridDanhSachHocSinh.ClearSelection();}
        private void GridChanged()
        {
            if(loading || gridDanhSachHocSinh.SelectedRows.Count==0)return;
            var s=gridDanhSachHocSinh.SelectedRows[0].DataBoundItem as SinhVienInfo;if(s==null)return;
            selectedId=s.MaSV;txtHoTen.Text=s.HoTen;txtKhoa.Text=s.Khoa;txtDiaChi.Text=s.DiaChi;
            cboLopHoc.SelectedValue=s.MaLop;radNam.Checked=s.GioiTinh;radNu.Checked=!s.GioiTinh;datNgaySinh.Value=s.NgaySinh;
        }
        private SinhVienInfo ReadInput()
        {
            if(string.IsNullOrWhiteSpace(txtHoTen.Text)||string.IsNullOrWhiteSpace(txtKhoa.Text)||string.IsNullOrWhiteSpace(txtDiaChi.Text))
                throw new InvalidOperationException("Họ tên, khoa và địa chỉ không được trống.");
            if(cboLopHoc.SelectedItem is null)throw new InvalidOperationException("Chọn lớp.");
            if(!radNam.Checked && !radNu.Checked)throw new InvalidOperationException("Chọn giới tính.");
            if(datNgaySinh.Value.Date>=DateTime.Today.AddYears(-18))throw new InvalidOperationException("Sinh viên phải lớn hơn 18 tuổi (không tính vừa tròn 18).");
            if(txtHoTen.Text.Trim().Length>100||txtKhoa.Text.Trim().Length>100||txtDiaChi.Text.Trim().Length>255)
                throw new InvalidOperationException("Một trường vượt quá độ dài cho phép.");
            return new SinhVienInfo{MaSV=selectedId??0,HoTen=txtHoTen.Text.Trim(),Khoa=txtKhoa.Text.Trim(),DiaChi=txtDiaChi.Text.Trim(),
                MaLop=((LopInfo)cboLopHoc.SelectedItem).MaLop,GioiTinh=radNam.Checked,NgaySinh=datNgaySinh.Value.Date};
        }
        private void AddStudent()
        {try{var s=ReadInput();int id=store.Add(s);RefreshGrid();ResetInput();MessageBox.Show("Đã thêm sinh viên #"+id);}
         catch(Exception ex){MessageBox.Show(ex.Message,"Không thể thêm");}}
        private void UpdateStudent()
        {if(!selectedId.HasValue){MessageBox.Show("Chọn dòng cần cập nhật.");return;}
         try{var s=ReadInput();if(!store.Update(s))throw new InvalidOperationException("Dòng không còn tồn tại.");RefreshGrid(s.MaSV);}
         catch(Exception ex){MessageBox.Show(ex.Message,"Không thể cập nhật");}}
        private void DeleteStudent()
        {if(!selectedId.HasValue){MessageBox.Show("Chọn dòng cần xóa.");return;}
         if(MessageBox.Show("Xóa sinh viên đang chọn?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
         try{store.Delete(selectedId.Value);RefreshGrid();ResetInput();}
         catch(Exception ex){MessageBox.Show(ex.Message,"Không thể xóa");}}
    }
}
