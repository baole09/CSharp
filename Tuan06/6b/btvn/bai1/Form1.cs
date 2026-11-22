using System;
using System.Data;
using System.Windows.Forms;

namespace Lab06
{
    public class Form1 : LabForm
    {
        private readonly Label status = new Label();
        private readonly DataGridView stock = new DataGridView();
        public Form1() : base("6b Về nhà Quản lý cửa hàng")
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem create = new ToolStripMenuItem("Tạo tồn kho hôm nay");
            create.Click += delegate
            {
                Guard(delegate
                {
                    int added = StoreService.CreateStock(DateTime.Today);
                    LoadData();
                    status.Text = "Đã tạo " + added + " dòng tồn kho. Chạy lại không làm mất số đã bán.";
                });
            };
            ToolStripMenuItem product = new ToolStripMenuItem("Thêm sản phẩm mới");
            product.Click += delegate
            {
                new ProductForm(LoadData).ShowDialog(this);
            };
            ToolStripMenuItem sale = new ToolStripMenuItem("Bán hàng");
            sale.Click += delegate
            {
                new SaleForm(LoadData).ShowDialog(this);
            };
            menu.Items.Add(create);
            menu.Items.Add(product);
            menu.Items.Add(sale);
            ContentPanel.Controls.Add(menu);
            status.AutoSize = true;
            status.Text = "Tạo tồn kho trước khi bán hàng. Có thể chạy lại an toàn trong cùng ngày.";
            ContentPanel.Controls.Add(status);
            stock.Width = 865;
            stock.Height = 400;
            stock.ReadOnly = true;
            stock.AllowUserToAddRows = false;
            stock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ContentPanel.Controls.Add(stock);
            Shown += delegate
            {
                Guard(LoadData);
            };
        }

        public override void LoadData()
        {
            stock.DataSource = StoreService.Stock(DateTime.Today);
        }
    }

    public class ProductForm : LabForm
    {
        public ProductForm(Action refresh) : base("Thêm sản phẩm mới")
        {
            ClientSize = new System.Drawing.Size(650, 190);
            TextBox name = new TextBox();
            name.MaxLength = 100;
            Field("Tên sản phẩm", name);
            FlowLayoutPanel buttons = Row();
            Button(buttons, "Thêm", delegate
            {
                int id = StoreService.AddProduct(name.Text, DateTime.Today);
                refresh();
                MessageBox.Show("Đã thêm sản phẩm " + id + " và tồn đầu bằng 0.");
                name.Clear();
            });
            Button(buttons, "Thoát", Close);
        }
    }

    public class SaleForm : LabForm
    {
        private readonly TextBox invoiceBox = new TextBox();
        private readonly ComboBox product = new ComboBox();
        private readonly TextBox quantity = new TextBox();
        private readonly DataGridView details = new DataGridView();
        private readonly Button create;
        private readonly Button add;
        private readonly Button cancel;
        private readonly Button pay;
        private readonly Label status = new Label();
        private int invoice;
        private readonly Action refresh;
        public SaleForm(Action refreshStock) : base("Bán hàng")
        {
            refresh = refreshStock;
            FlowLayoutPanel top = Row();
            create = Button(top, "Tạo hóa đơn mới", NewInvoice);
            invoiceBox.ReadOnly = true;
            Field("Mã hóa đơn tự tăng", invoiceBox);
            product.DropDownStyle = ComboBoxStyle.DropDownList;
            Field("Mã sản phẩm", product);
            Field("Số lượng", quantity);
            FlowLayoutPanel buttons = Row();
            add = Button(buttons, "Thêm", AddLine);
            cancel = Button(buttons, "Hủy hóa đơn", CancelInvoice);
            pay = Button(buttons, "Thanh toán", PayInvoice);
            status.AutoSize = true;
            ContentPanel.Controls.Add(status);
            details.Width = 860;
            details.Height = 280;
            details.ReadOnly = true;
            details.AllowUserToAddRows = false;
            details.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ContentPanel.Controls.Add(details);
            SetActive(false);
            Shown += delegate
            {
                Guard(delegate
                {
                    DataTable products = Database.Read("QLCuaHang", "SELECT MaSP FROM SANPHAM ORDER BY MaSP");
                    foreach (DataRow row in products.Rows)
                    {
                        product.Items.Add(row[0].ToString());
                    }
                });
            };
            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                if (invoice == 0)
                {
                    return;
                }

                if (MessageBox.Show("Hủy hóa đơn chưa thanh toán và hoàn tồn trước khi đóng?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                try
                {
                    CancelInvoice();
                }
                catch (Exception error)
                {
                    e.Cancel = true;
                    MessageBox.Show(error.Message);
                }
            };
        }

        // Chạy thao tác thật để chụp minh họa, sau đó hoàn tồn bằng FinishCapture.
        public void PrepareCapture()
        {
            NewInvoice();
            product.SelectedIndex = 0;
            quantity.Text = "3";
            AddLine();
        }

        public void FinishCapture()
        {
            CancelInvoice();
        }

        private void SetActive(bool active)
        {
            invoiceBox.Enabled = active;
            product.Enabled = active;
            quantity.Enabled = active;
            add.Enabled = active;
            cancel.Enabled = active;
            pay.Enabled = active;
            create.Enabled = !active;
        }

        private void NewInvoice()
        {
            invoice = StoreService.NewInvoice(DateTime.Today);
            invoiceBox.Text = invoice.ToString();
            status.Text = "Hóa đơn chưa thanh toán; nhập sản phẩm và số lượng.";
            SetActive(true);
        }

        private void AddLine()
        {
            int selected;
            int count;
            if (!int.TryParse(product.Text, out selected) || !int.TryParse(quantity.Text, out count))
            {
                throw new ArgumentException("Chọn sản phẩm và nhập số lượng nguyên.");
            }

            StoreService.AddLine(invoice, selected, count, DateTime.Today);
            details.DataSource = Database.Read("QLCuaHang", "SELECT d.MaSP,p.TenSP,d.SoLuong FROM CHITIET_HOADON d JOIN SANPHAM p ON p.MaSP=d.MaSP WHERE MaHD=@id", Database.Param("@id", invoice));
            refresh();
            status.Text = "Đã thêm chi tiết và cập nhật tồn kho trong cùng giao dịch.";
        }

        private void CancelInvoice()
        {
            StoreService.Cancel(invoice, DateTime.Today);
            invoice = 0;
            invoiceBox.Clear();
            details.DataSource = null;
            SetActive(false);
            refresh();
            status.Text = "Đã hủy hóa đơn và hoàn lại tồn kho.";
        }

        private void PayInvoice()
        {
            StoreService.Pay(invoice, DateTime.Today);
            status.Text = "Đã thanh toán hóa đơn " + invoice + ".";
            invoice = 0;
            SetActive(false);
            refresh();
        }
    }
}
