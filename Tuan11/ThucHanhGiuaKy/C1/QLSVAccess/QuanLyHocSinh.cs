using System;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
namespace C1.QLSVAccess
{
    public sealed class QuanLyHocSinh : Form
    {
        private readonly OleDbConnection conn=new OleDbConnection(ConfigurationManager.ConnectionStrings["QLSV"].ConnectionString);
        private readonly BindingSource bs=new BindingSource();
        private readonly TextBox txtMaSV=new TextBox{Name="txtMaSV"};
        private readonly TextBox txtHoTen=new TextBox{Name="txtHoTen"};
        private readonly TextBox txtKhoa=new TextBox{Name="txtKhoa"};
        private readonly TextBox txtDiem=new TextBox{Name="txtDiem"};
        private readonly TextBox txtDiaChi=new TextBox{Name="txtDiaChi"};
        private readonly ComboBox cboLop=new ComboBox{Name="cboLop",DropDownStyle=ComboBoxStyle.DropDownList};
        private readonly RadioButton radNam=new RadioButton{Name="radNam",Text="Nam",AutoSize=true};
        private readonly RadioButton radNu=new RadioButton{Name="radNu",Text="Nữ",AutoSize=true};
        private readonly DateTimePicker datNgaySinh=new DateTimePicker{Name="datNgaySinh",Format=DateTimePickerFormat.Short};
        private readonly DataGridView grid=new DataGridView{Name="gridSinhVien",Dock=DockStyle.Fill,ReadOnly=true,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AllowUserToAddRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
        private readonly TextBox txtSearch=new TextBox{Name="txtSearch",Width=190};
        private readonly ComboBox cboSearch=new ComboBox{Name="cboSearch",DropDownStyle=ComboBoxStyle.DropDownList,Width=115};
        private readonly Label lblPosition=new Label{Name="lblPosition",Text="0 / 0",AutoSize=true,Padding=new Padding(5,8,5,0)};
        private readonly Button btnLoad=new Button{Name="btnLoad",Text="Load"};
        private readonly Button btnPrevious=new Button{Name="btnPrevious",Text="◀"};
        private readonly Button btnNext=new Button{Name="btnNext",Text="▶"};
        private readonly Button btnUpdate=new Button{Name="btnUpdate",Text="Update"};
        private readonly Button btnDelete=new Button{Name="btnDelete",Text="Delete"};
        private readonly Button btnAdd=new Button{Name="btnAdd",Text="Add"};
        private readonly Button btnSearch=new Button{Name="btnSearch",Text="Search"};
        private bool adding;
        private bool initialized;
        public QuanLyHocSinh()
        {
            Text="Quản lý sinh viên · Microsoft Access";Size=new Size(1000,720);MinimumSize=new Size(800,600);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;
            var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(12),RowCount=4};
            root.RowStyles.Add(new RowStyle(SizeType.Absolute,156));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            var info=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=4,RowCount=4};for(int i=0;i<4;i++)info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            Add(info,0,0,"Mã SV",txtMaSV);Add(info,2,0,"Họ tên",txtHoTen);
            Add(info,0,1,"Khoa",txtKhoa);Add(info,2,1,"Lớp",cboLop);
            Add(info,0,2,"Điểm",txtDiem);Add(info,2,2,"Địa chỉ",txtDiaChi);
            info.Controls.Add(new Label{Text="Giới tính",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,3);
            var gender=new FlowLayoutPanel{Dock=DockStyle.Fill};gender.Controls.Add(radNam);gender.Controls.Add(radNu);info.Controls.Add(gender,1,3);
            Add(info,2,3,"Ngày sinh",datNgaySinh);
            var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};foreach(var b in new[]{btnPrevious,btnNext,btnAdd,btnDelete,btnUpdate}){b.Width=102;actions.Controls.Add(b);}actions.Controls.Add(lblPosition);
            var footer=new FlowLayoutPanel{Dock=DockStyle.Fill};foreach(var c in new Control[]{btnLoad,txtSearch,cboSearch,btnSearch})footer.Controls.Add(c);
            cboSearch.Items.AddRange(new object[]{"Họ tên","Lớp","Khoa"});cboSearch.SelectedIndex=0;
            root.Controls.Add(info,0,0);root.Controls.Add(actions,0,1);root.Controls.Add(grid,0,2);root.Controls.Add(footer,0,3);Controls.Add(root);
            grid.AutoGenerateColumns=false;Col("MaSV","Mã SV");Col("HoTen","Họ tên");Col("Khoa","Khoa");Col("TenLop","Lớp");Col("Diem","Điểm");Col("DiaChi","Địa chỉ");Col("GioiTinh","Nam?");Col("NgaySinh","Ngày sinh");
            grid.DataSource=bs;bs.PositionChanged+=(s,e)=>BindCurrent();
            btnLoad.Click+=(s,e)=>LoadDb();btnPrevious.Click+=(s,e)=>bs.MovePrevious();btnNext.Click+=(s,e)=>bs.MoveNext();
            btnAdd.Click+=(s,e)=>ToggleAdd();btnUpdate.Click+=(s,e)=>Save();btnDelete.Click+=(s,e)=>Delete();btnSearch.Click+=(s,e)=>Search();
            SetState(false);
            FormClosed+=(s,e)=>{if(conn.State!=ConnectionState.Closed)conn.Close();conn.Dispose();bs.Dispose();};
        }
        private static void Add(TableLayoutPanel g,int col,int row,string label,Control c)
        {g.Controls.Add(new Label{Text=label,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},col,row);c.Dock=DockStyle.Fill;g.Controls.Add(c,col+1,row);}
        private void Col(string name,string header)=>grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=name,HeaderText=header});
        private void SetState(bool loaded)
        {
            initialized=loaded;btnLoad.Enabled=!loaded;
            foreach(var b in new[]{btnPrevious,btnNext,btnUpdate,btnDelete,btnAdd,btnSearch})b.Enabled=loaded;
            grid.Enabled=loaded;txtMaSV.ReadOnly=loaded && !adding;
        }
        private void Open(){if(conn.State!=ConnectionState.Open)conn.Open();}
        private DataTable Query(string sql,params OleDbParameter[] args)
        {using(var cmd=new OleDbCommand(sql,conn))using(var da=new OleDbDataAdapter(cmd))
         {foreach(var p in args)cmd.Parameters.Add(p);var dt=new DataTable();da.Fill(dt);return dt;}}
        private static OleDbParameter P(OleDbType type,object value)=>new OleDbParameter{OleDbType=type,Value=value??DBNull.Value};
        private const string SelectSql="SELECT s.MaSV,s.HoTen,s.Khoa,s.MaLop,l.TenLop,s.Diem,s.DiaChi,s.GioiTinh,s.NgaySinh FROM SinhVien AS s INNER JOIN Lop AS l ON s.MaLop=l.MaLop";
        private void LoadDb()
        {
            try
            {
                Open();var classes=Query("SELECT MaLop,TenLop FROM Lop ORDER BY MaLop");
                cboLop.DataSource=classes;cboLop.DisplayMember="TenLop";cboLop.ValueMember="MaLop";
                Reload();BindTextControls();SetState(true);
            }
            catch(Exception ex){MessageBox.Show("Không mở được QLSV.accdb. Chạy CreateDb.ps1 và cài ACE phù hợp.\n"+ex.Message);}
        }
        private void BindTextControls()
        {
            // Binding một chiều: hiển thị record hiện tại, chỉ ghi CSDL sau khi bấm Update.
            foreach(var pair in new[]{new {Control=txtMaSV,Field="MaSV"},new {Control=txtHoTen,Field="HoTen"},
                new {Control=txtKhoa,Field="Khoa"},new {Control=txtDiem,Field="Diem"},new {Control=txtDiaChi,Field="DiaChi"}})
                pair.Control.DataBindings.Add("Text",bs,pair.Field,true,DataSourceUpdateMode.Never);
        }
        private void Reload(string where="",OleDbParameter[] parameters=null,int pos=0)
        {
            bs.DataSource=Query(SelectSql+where+" ORDER BY s.MaSV",parameters??Array.Empty<OleDbParameter>());
            bs.Position=bs.Count>0?Math.Max(0,Math.Min(pos,bs.Count-1)):-1;
            BindCurrent();
        }
        private void BindCurrent()
        {
            lblPosition.Text=bs.Count==0?"0 / 0":$"{bs.Position+1} / {bs.Count}";
            if(adding)return;
            var r=bs.Current as DataRowView;
            if(r==null){ClearFields();return;}
            txtMaSV.Text=r["MaSV"].ToString();txtHoTen.Text=r["HoTen"].ToString();txtKhoa.Text=r["Khoa"].ToString();txtDiem.Text=r["Diem"].ToString();txtDiaChi.Text=r["DiaChi"].ToString();
            cboLop.SelectedValue=r["MaLop"].ToString();radNam.Checked=Convert.ToBoolean(r["GioiTinh"]);radNu.Checked=!radNam.Checked;
            datNgaySinh.Value=r["NgaySinh"]==DBNull.Value?DateTime.Today:Convert.ToDateTime(r["NgaySinh"]);
        }
        private void ClearFields()
        {foreach(var t in new[]{txtMaSV,txtHoTen,txtKhoa,txtDiem,txtDiaChi})t.Clear();radNam.Checked=false;radNu.Checked=false;
         datNgaySinh.Value=DateTime.Today;if(cboLop.Items.Count>0)cboLop.SelectedIndex=0;}
        private void ToggleAdd()
        {
            if(!adding)
            {adding=true;ClearFields();txtMaSV.ReadOnly=false;btnAdd.Text="Cancel";
             foreach(var b in new[]{btnPrevious,btnNext,btnDelete,btnSearch})b.Enabled=false;grid.Enabled=false;btnUpdate.Enabled=true;}
            else
            {adding=false;btnAdd.Text="Add";SetState(true);BindCurrent();}
        }
        private (string Ma,string Ho,string Khoa,string Lop,double Diem,string Dia,bool Nam,DateTime Ngay) Read()
        {
            string ma=txtMaSV.Text.Trim(),ho=txtHoTen.Text.Trim(),khoa=txtKhoa.Text.Trim(),dia=txtDiaChi.Text.Trim();
            if(ma.Length==0||ma.Length>10||ho.Length==0||ho.Length>100||khoa.Length==0||khoa.Length>50||dia.Length>255)throw new InvalidOperationException("Kiểm tra mã SV, họ tên, khoa và độ dài dữ liệu.");
            if(cboLop.SelectedValue==null)throw new InvalidOperationException("Chọn lớp.");
            if(!radNam.Checked&&!radNu.Checked)throw new InvalidOperationException("Chọn giới tính.");
            if(!double.TryParse(txtDiem.Text,NumberStyles.Number,CultureInfo.CurrentCulture,out double diem)||diem<0||diem>10)throw new InvalidOperationException("Điểm phải từ 0 đến 10.");
            return (ma,ho,khoa,cboLop.SelectedValue.ToString(),diem,dia,radNam.Checked,datNgaySinh.Value.Date);
        }
        private void Save()
        {
            try
            {
                var v=Read();
                using(var cmd=conn.CreateCommand())
                {
                    if(adding)cmd.CommandText="INSERT INTO SinhVien (MaSV,HoTen,Khoa,MaLop,Diem,DiaChi,GioiTinh,NgaySinh) VALUES (?,?,?,?,?,?,?,?)";
                    else cmd.CommandText="UPDATE SinhVien SET HoTen=?,Khoa=?,MaLop=?,Diem=?,DiaChi=?,GioiTinh=?,NgaySinh=? WHERE MaSV=?";
                    if(adding)cmd.Parameters.Add(P(OleDbType.VarWChar,v.Ma));
                    cmd.Parameters.Add(P(OleDbType.VarWChar,v.Ho));cmd.Parameters.Add(P(OleDbType.VarWChar,v.Khoa));cmd.Parameters.Add(P(OleDbType.VarWChar,v.Lop));
                    cmd.Parameters.Add(P(OleDbType.Double,v.Diem));cmd.Parameters.Add(P(OleDbType.VarWChar,v.Dia));cmd.Parameters.Add(P(OleDbType.Boolean,v.Nam));cmd.Parameters.Add(P(OleDbType.Date,v.Ngay));
                    if(!adding)cmd.Parameters.Add(P(OleDbType.VarWChar,v.Ma));
                    if(cmd.ExecuteNonQuery()==0)throw new InvalidOperationException("Không tìm thấy record để cập nhật.");
                }
                adding=false;btnAdd.Text="Add";SetState(true);Reload();FindById(v.Ma);
            }
            catch(Exception ex){MessageBox.Show(ex.Message,"Không thể lưu");}
        }
        private void FindById(string id)
        {for(int i=0;i<bs.Count;i++)if(((DataRowView)bs[i])["MaSV"].ToString()==id){bs.Position=i;break;}}
        private void Delete()
        {
            var r=bs.Current as DataRowView;if(r==null)return;
            if(MessageBox.Show("Xóa sinh viên đang chọn?","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            try
            {using(var cmd=new OleDbCommand("DELETE FROM SinhVien WHERE MaSV=?",conn))
             {cmd.Parameters.Add(P(OleDbType.VarWChar,r["MaSV"].ToString()));cmd.ExecuteNonQuery();}
             int pos=bs.Position;Reload(pos:pos);}
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
        private void Search()
        {
            try
            {
                string field=cboSearch.Text;string value=txtSearch.Text.Trim();
                if(value.Length==0){Reload();return;}
                if(field=="Họ tên")Reload(" WHERE s.HoTen LIKE ?",new[]{P(OleDbType.VarWChar,"%"+value+"%")});
                else if(field=="Lớp")Reload(" WHERE (s.MaLop=? OR l.TenLop=?)",new[]{P(OleDbType.VarWChar,value),P(OleDbType.VarWChar,value)});
                else Reload(" WHERE s.Khoa=?",new[]{P(OleDbType.VarWChar,value)});
            }
            catch(Exception ex){MessageBox.Show(ex.Message);}
        }
    }
}
