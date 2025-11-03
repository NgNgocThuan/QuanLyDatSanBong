using QuanLyDatSanBong.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDatSanBong.HoaDon
{
    public partial class frmHoaDon : Form
    {
        private Panel panel1;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DateTimePicker dtpNgayThanhToan;
        private ComboBox cbMaNhanVien;
        private ComboBox cbMaKhachHang;
        private TextBox txtDienThoai;
        private TextBox txtDiaChi;
        private TextBox txtTenKhachHang;
        private TextBox txtTenNhanVien;
        private TextBox txtMaHoaDon;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DataGridView dgvSan;
        private Label label14;
        private Label label13;
        private Label label11;
        private Label label10;
        private TextBox txtTenSan;
        private TextBox txtGiaSan;
        private Label label15;
        private ComboBox cbMaSan;
        private TextBox txtTongTienSan;
        private TextBox txtTienCoc;
        private DataGridView dgvDichVu;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label12;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnInHoaDon;
        private Button btnThemHoaDon;
        private Button btnDong;
        private Label label22;
        private Label label21;
        private Label label24;
        private TextBox txtTongTien;
        private Panel panel2;
        private Button btnTimKiem;
        private ComboBox cbMaHoaDon_TimKiem;
        private Label label23;
        private TextBox txtGiaDichVu;
        private ComboBox cbMaSan_DichVu;
        private ComboBox cbMaDichVu;
        private TextBox txtThanhTienDichVu;
        private TextBox txtGiamGia;
        private TextBox txtTenDichVu;
        private GroupBox groupBox1;
        DataProcessor dtBase = new DataProcessor();
        private ComboBox cbMaPhieuDat;
        private Label label25;
        Function ft = new Function();
        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbMaPhieuDat = new System.Windows.Forms.ComboBox();
            this.label25 = new System.Windows.Forms.Label();
            this.dtpNgayThanhToan = new System.Windows.Forms.DateTimePicker();
            this.cbMaNhanVien = new System.Windows.Forms.ComboBox();
            this.cbMaKhachHang = new System.Windows.Forms.ComboBox();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtTenKhachHang = new System.Windows.Forms.TextBox();
            this.txtTenNhanVien = new System.Windows.Forms.TextBox();
            this.txtMaHoaDon = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtTongTienSan = new System.Windows.Forms.TextBox();
            this.txtTienCoc = new System.Windows.Forms.TextBox();
            this.cbMaSan = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTenSan = new System.Windows.Forms.TextBox();
            this.txtGiaSan = new System.Windows.Forms.TextBox();
            this.dgvSan = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbMaDichVu = new System.Windows.Forms.ComboBox();
            this.txtThanhTienDichVu = new System.Windows.Forms.TextBox();
            this.txtGiamGia = new System.Windows.Forms.TextBox();
            this.txtTenDichVu = new System.Windows.Forms.TextBox();
            this.txtGiaDichVu = new System.Windows.Forms.TextBox();
            this.cbMaSan_DichVu = new System.Windows.Forms.ComboBox();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.btnThemHoaDon = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.label22 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.dgvDichVu = new System.Windows.Forms.DataGridView();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cbMaHoaDon_TimKiem = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSan)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbMaPhieuDat);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.dtpNgayThanhToan);
            this.groupBox1.Controls.Add(this.cbMaNhanVien);
            this.groupBox1.Controls.Add(this.cbMaKhachHang);
            this.groupBox1.Controls.Add(this.txtDienThoai);
            this.groupBox1.Controls.Add(this.txtDiaChi);
            this.groupBox1.Controls.Add(this.txtTenKhachHang);
            this.groupBox1.Controls.Add(this.txtTenNhanVien);
            this.groupBox1.Controls.Add(this.txtMaHoaDon);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(498, 348);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = " ";
            // 
            // cbMaPhieuDat
            // 
            this.cbMaPhieuDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaPhieuDat.FormattingEnabled = true;
            this.cbMaPhieuDat.Location = new System.Drawing.Point(203, 306);
            this.cbMaPhieuDat.Name = "cbMaPhieuDat";
            this.cbMaPhieuDat.Size = new System.Drawing.Size(231, 28);
            this.cbMaPhieuDat.TabIndex = 19;
            this.cbMaPhieuDat.SelectedIndexChanged += new System.EventHandler(this.cbMaPhieuDat_SelectedIndexChanged);
            this.cbMaPhieuDat.SelectionChangeCommitted += new System.EventHandler(this.cbMaPhieuDat_SelectionChangeCommitted);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label25.Location = new System.Drawing.Point(32, 309);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(105, 20);
            this.label25.TabIndex = 18;
            this.label25.Text = "Mã phiếu đặt";
            // 
            // dtpNgayThanhToan
            // 
            this.dtpNgayThanhToan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpNgayThanhToan.Location = new System.Drawing.Point(203, 61);
            this.dtpNgayThanhToan.Name = "dtpNgayThanhToan";
            this.dtpNgayThanhToan.Size = new System.Drawing.Size(276, 27);
            this.dtpNgayThanhToan.TabIndex = 17;
            // 
            // cbMaNhanVien
            // 
            this.cbMaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaNhanVien.FormattingEnabled = true;
            this.cbMaNhanVien.Location = new System.Drawing.Point(203, 94);
            this.cbMaNhanVien.Name = "cbMaNhanVien";
            this.cbMaNhanVien.Size = new System.Drawing.Size(276, 28);
            this.cbMaNhanVien.TabIndex = 16;
            // 
            // cbMaKhachHang
            // 
            this.cbMaKhachHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaKhachHang.FormattingEnabled = true;
            this.cbMaKhachHang.Location = new System.Drawing.Point(203, 161);
            this.cbMaKhachHang.Name = "cbMaKhachHang";
            this.cbMaKhachHang.Size = new System.Drawing.Size(231, 28);
            this.cbMaKhachHang.TabIndex = 15;
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDienThoai.Location = new System.Drawing.Point(203, 273);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(231, 27);
            this.txtDienThoai.TabIndex = 14;
            this.txtDienThoai.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDienThoai_KeyDown);
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDiaChi.Location = new System.Drawing.Point(203, 228);
            this.txtDiaChi.Multiline = true;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(231, 39);
            this.txtDiaChi.TabIndex = 13;
            // 
            // txtTenKhachHang
            // 
            this.txtTenKhachHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTenKhachHang.Location = new System.Drawing.Point(203, 195);
            this.txtTenKhachHang.Name = "txtTenKhachHang";
            this.txtTenKhachHang.Size = new System.Drawing.Size(231, 27);
            this.txtTenKhachHang.TabIndex = 12;
            // 
            // txtTenNhanVien
            // 
            this.txtTenNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTenNhanVien.Location = new System.Drawing.Point(203, 128);
            this.txtTenNhanVien.Name = "txtTenNhanVien";
            this.txtTenNhanVien.Size = new System.Drawing.Size(276, 27);
            this.txtTenNhanVien.TabIndex = 11;
            // 
            // txtMaHoaDon
            // 
            this.txtMaHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtMaHoaDon.Location = new System.Drawing.Point(203, 28);
            this.txtMaHoaDon.Name = "txtMaHoaDon";
            this.txtMaHoaDon.Size = new System.Drawing.Size(276, 27);
            this.txtMaHoaDon.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label9.Location = new System.Drawing.Point(32, 231);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 20);
            this.label9.TabIndex = 7;
            this.label9.Text = "Địa chỉ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(30, 276);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 20);
            this.label8.TabIndex = 6;
            this.label8.Text = "Điện thoại";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(30, 198);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 20);
            this.label7.TabIndex = 5;
            this.label7.Text = "Tên khách hàng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(32, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Mã khách hàng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(32, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Tên nhân viên";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(30, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Mã nhân viên";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(30, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Ngày thanh toán";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(30, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã hóa đơn";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.txtTongTienSan);
            this.groupBox2.Controls.Add(this.txtTienCoc);
            this.groupBox2.Controls.Add(this.cbMaSan);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.txtTenSan);
            this.groupBox2.Controls.Add(this.txtGiaSan);
            this.groupBox2.Controls.Add(this.dgvSan);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox2.Location = new System.Drawing.Point(504, 43);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(770, 348);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin các sân bóng";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label24.Location = new System.Drawing.Point(6, 243);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(233, 20);
            this.label24.TabIndex = 12;
            this.label24.Text = "Kích đúp vào một dòng để xóa";
            // 
            // txtTongTienSan
            // 
            this.txtTongTienSan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTongTienSan.Location = new System.Drawing.Point(352, 302);
            this.txtTongTienSan.Name = "txtTongTienSan";
            this.txtTongTienSan.Size = new System.Drawing.Size(179, 27);
            this.txtTongTienSan.TabIndex = 11;
            // 
            // txtTienCoc
            // 
            this.txtTienCoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTienCoc.Location = new System.Drawing.Point(561, 240);
            this.txtTienCoc.Name = "txtTienCoc";
            this.txtTienCoc.Size = new System.Drawing.Size(179, 27);
            this.txtTienCoc.TabIndex = 10;
            // 
            // cbMaSan
            // 
            this.cbMaSan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaSan.FormattingEnabled = true;
            this.cbMaSan.Location = new System.Drawing.Point(148, 31);
            this.cbMaSan.Name = "cbMaSan";
            this.cbMaSan.Size = new System.Drawing.Size(179, 28);
            this.cbMaSan.TabIndex = 9;
            this.cbMaSan.SelectedIndexChanged += new System.EventHandler(this.cbMaSan_SelectedIndexChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label15.Location = new System.Drawing.Point(206, 305);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 20);
            this.label15.TabIndex = 8;
            this.label15.Text = "Tổng tiền sân";
            // 
            // txtTenSan
            // 
            this.txtTenSan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTenSan.Location = new System.Drawing.Point(148, 68);
            this.txtTenSan.Name = "txtTenSan";
            this.txtTenSan.Size = new System.Drawing.Size(179, 27);
            this.txtTenSan.TabIndex = 7;
            // 
            // txtGiaSan
            // 
            this.txtGiaSan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGiaSan.Location = new System.Drawing.Point(541, 32);
            this.txtGiaSan.Name = "txtGiaSan";
            this.txtGiaSan.Size = new System.Drawing.Size(179, 27);
            this.txtGiaSan.TabIndex = 6;
            this.txtGiaSan.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // dgvSan
            // 
            this.dgvSan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSan.Location = new System.Drawing.Point(6, 111);
            this.dgvSan.Name = "dgvSan";
            this.dgvSan.RowHeadersWidth = 51;
            this.dgvSan.RowTemplate.Height = 24;
            this.dgvSan.Size = new System.Drawing.Size(758, 121);
            this.dgvSan.TabIndex = 5;
            this.dgvSan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSan_CellClick);
            this.dgvSan.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSan_CellDoubleClick);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label14.Location = new System.Drawing.Point(458, 243);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(73, 20);
            this.label14.TabIndex = 4;
            this.label14.Text = "Tiền cọc";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label13.Location = new System.Drawing.Point(423, 35);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(67, 20);
            this.label13.TabIndex = 3;
            this.label13.Text = "Giá sân";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label11.Location = new System.Drawing.Point(45, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 20);
            this.label11.TabIndex = 1;
            this.label11.Text = "Tên sân";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label10.Location = new System.Drawing.Point(45, 34);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Mã sân";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cbMaDichVu);
            this.groupBox3.Controls.Add(this.txtThanhTienDichVu);
            this.groupBox3.Controls.Add(this.txtGiamGia);
            this.groupBox3.Controls.Add(this.txtTenDichVu);
            this.groupBox3.Controls.Add(this.txtGiaDichVu);
            this.groupBox3.Controls.Add(this.cbMaSan_DichVu);
            this.groupBox3.Controls.Add(this.txtTongTien);
            this.groupBox3.Controls.Add(this.btnLuu);
            this.groupBox3.Controls.Add(this.btnHuy);
            this.groupBox3.Controls.Add(this.btnInHoaDon);
            this.groupBox3.Controls.Add(this.btnThemHoaDon);
            this.groupBox3.Controls.Add(this.btnDong);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.dgvDichVu);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox3.Location = new System.Drawing.Point(0, 391);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1274, 344);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Thông tin các dịch vụ";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // cbMaDichVu
            // 
            this.cbMaDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaDichVu.FormattingEnabled = true;
            this.cbMaDichVu.Location = new System.Drawing.Point(183, 59);
            this.cbMaDichVu.Name = "cbMaDichVu";
            this.cbMaDichVu.Size = new System.Drawing.Size(175, 28);
            this.cbMaDichVu.TabIndex = 20;
            this.cbMaDichVu.SelectedIndexChanged += new System.EventHandler(this.cbMaDichVu_SelectedIndexChanged);
            // 
            // txtThanhTienDichVu
            // 
            this.txtThanhTienDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtThanhTienDichVu.Location = new System.Drawing.Point(1020, 59);
            this.txtThanhTienDichVu.Name = "txtThanhTienDichVu";
            this.txtThanhTienDichVu.Size = new System.Drawing.Size(204, 27);
            this.txtThanhTienDichVu.TabIndex = 19;
            // 
            // txtGiamGia
            // 
            this.txtGiamGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGiamGia.Location = new System.Drawing.Point(1020, 25);
            this.txtGiamGia.Name = "txtGiamGia";
            this.txtGiamGia.Size = new System.Drawing.Size(204, 27);
            this.txtGiamGia.TabIndex = 18;
            // 
            // txtTenDichVu
            // 
            this.txtTenDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTenDichVu.Location = new System.Drawing.Point(586, 61);
            this.txtTenDichVu.Name = "txtTenDichVu";
            this.txtTenDichVu.Size = new System.Drawing.Size(175, 27);
            this.txtTenDichVu.TabIndex = 17;
            // 
            // txtGiaDichVu
            // 
            this.txtGiaDichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGiaDichVu.Location = new System.Drawing.Point(586, 25);
            this.txtGiaDichVu.Name = "txtGiaDichVu";
            this.txtGiaDichVu.Size = new System.Drawing.Size(175, 27);
            this.txtGiaDichVu.TabIndex = 16;
            // 
            // cbMaSan_DichVu
            // 
            this.cbMaSan_DichVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaSan_DichVu.FormattingEnabled = true;
            this.cbMaSan_DichVu.Location = new System.Drawing.Point(183, 25);
            this.cbMaSan_DichVu.Name = "cbMaSan_DichVu";
            this.cbMaSan_DichVu.Size = new System.Drawing.Size(175, 28);
            this.cbMaSan_DichVu.TabIndex = 15;
            this.cbMaSan_DichVu.SelectedIndexChanged += new System.EventHandler(this.cbMaSan_DichVu_SelectedIndexChanged);
            // 
            // txtTongTien
            // 
            this.txtTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTongTien.Location = new System.Drawing.Point(1014, 235);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.Size = new System.Drawing.Size(193, 27);
            this.txtTongTien.TabIndex = 14;
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLuu.Location = new System.Drawing.Point(586, 277);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(104, 33);
            this.btnLuu.TabIndex = 13;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnHuy.Location = new System.Drawing.Point(773, 278);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(104, 31);
            this.btnHuy.TabIndex = 12;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnInHoaDon.Location = new System.Drawing.Point(966, 278);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(102, 33);
            this.btnInHoaDon.TabIndex = 11;
            this.btnInHoaDon.Text = "In hóa đơn";
            this.btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnThemHoaDon
            // 
            this.btnThemHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemHoaDon.Location = new System.Drawing.Point(384, 279);
            this.btnThemHoaDon.Name = "btnThemHoaDon";
            this.btnThemHoaDon.Size = new System.Drawing.Size(126, 31);
            this.btnThemHoaDon.TabIndex = 10;
            this.btnThemHoaDon.Text = "Thêm hóa đơn";
            this.btnThemHoaDon.UseVisualStyleBackColor = true;
            this.btnThemHoaDon.Click += new System.EventHandler(this.btnThemHoaDon_Click);
            // 
            // btnDong
            // 
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDong.Location = new System.Drawing.Point(1140, 279);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(104, 30);
            this.btnDong.TabIndex = 9;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label22.Location = new System.Drawing.Point(41, 242);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(233, 20);
            this.label22.TabIndex = 8;
            this.label22.Text = "Kích đúp vào một dòng để xóa";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label21.Location = new System.Drawing.Point(899, 242);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(78, 20);
            this.label21.TabIndex = 7;
            this.label21.Text = "Tổng tiền";
            // 
            // dgvDichVu
            // 
            this.dgvDichVu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDichVu.Location = new System.Drawing.Point(12, 103);
            this.dgvDichVu.Name = "dgvDichVu";
            this.dgvDichVu.RowHeadersWidth = 51;
            this.dgvDichVu.RowTemplate.Height = 24;
            this.dgvDichVu.Size = new System.Drawing.Size(1250, 126);
            this.dgvDichVu.TabIndex = 6;
            this.dgvDichVu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDichVu_CellClick);
            this.dgvDichVu.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDichVu_CellDoubleClick);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label20.Location = new System.Drawing.Point(871, 64);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(87, 20);
            this.label20.TabIndex = 5;
            this.label20.Text = "Thành tiền";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label19.Location = new System.Drawing.Point(871, 28);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(132, 20);
            this.label19.TabIndex = 4;
            this.label19.Text = "Số lượng dịch vụ";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label18.Location = new System.Drawing.Point(472, 64);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(93, 20);
            this.label18.TabIndex = 3;
            this.label18.Text = "Giá dịch vụ";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label17.Location = new System.Drawing.Point(472, 28);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(95, 20);
            this.label17.TabIndex = 2;
            this.label17.Text = "Tên dịch vụ";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label16.Location = new System.Drawing.Point(55, 64);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(90, 20);
            this.label16.TabIndex = 1;
            this.label16.Text = "Mã dịch vụ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label12.Location = new System.Drawing.Point(55, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "Mã sân";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(459, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hóa đơn thanh toán";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1274, 43);
            this.panel1.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnTimKiem);
            this.panel2.Controls.Add(this.cbMaHoaDon_TimKiem);
            this.panel2.Controls.Add(this.label23);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 735);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1274, 56);
            this.panel2.TabIndex = 4;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTimKiem.Location = new System.Drawing.Point(464, 8);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(103, 34);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // cbMaHoaDon_TimKiem
            // 
            this.cbMaHoaDon_TimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cbMaHoaDon_TimKiem.FormattingEnabled = true;
            this.cbMaHoaDon_TimKiem.Location = new System.Drawing.Point(183, 12);
            this.cbMaHoaDon_TimKiem.Name = "cbMaHoaDon_TimKiem";
            this.cbMaHoaDon_TimKiem.Size = new System.Drawing.Size(247, 28);
            this.cbMaHoaDon_TimKiem.TabIndex = 1;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label23.Location = new System.Drawing.Point(57, 15);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(96, 20);
            this.label23.TabIndex = 0;
            this.label23.Text = "Mã hóa đơn";
            // 
            // frmHoaDon
            // 
            this.ClientSize = new System.Drawing.Size(1274, 791);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmHoaDon_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSan)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDichVu)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            btnTimKiem.Enabled = true;
            btnThemHoaDon.Enabled = true;
            btnLuu.Enabled = false;
            btnHuy.Enabled = false;
            btnInHoaDon.Enabled = false;
            btnDong.Enabled = true;
            DataTable dt = dtBase.ReadData("select * from HOADON");
            ft.FillCombox(dt, cbMaHoaDon_TimKiem, "MAHOADON", "MAHOADON");
            cbMaHoaDon_TimKiem.SelectedIndex = -1;
            DataTable dt1 = dtBase.ReadData("select * from SANBONG");
            DataTable dt4 = dt1.Copy();
            ft.FillCombox(dt1, cbMaSan, "MASAN", "MASAN");
            cbMaSan.SelectedIndex = -1;
            ft.FillCombox(dt4, cbMaSan_DichVu, "MASAN", "MASAN");
            cbMaSan_DichVu.SelectedIndex = -1;
            DataTable dt2 = dtBase.ReadData("select * from DICHVU");
            ft.FillCombox(dt2, cbMaDichVu, "MADICHVU", "MADICHVU");
            cbMaDichVu.SelectedIndex = -1;
            dtpNgayThanhToan.Value = DateTime.Today;
            string ngay = dtpNgayThanhToan.Value.ToString("yyyy-MM-dd");
            DataTable dt3 = dtBase.ReadData(@"select pd.MAPHIEU from PHIEUDATSAN pd
                                             where cast(pd.NgayDa as Date) = '" + ngay + "'" + 
                                             "and MAPHIEU not in (select MAPHIEU from HOADON where cast(NGAYTHANHTOAN as Date) = '" + ngay + "')");
            if (dt3.Rows.Count > 0)
            {
                ft.FillCombox(dt3, cbMaPhieuDat, "MAPHIEU", "MAPHIEU");
                reset();
                cbMaPhieuDat.SelectedIndex = -1;
            }
        }
        private void reset()
        {
            txtMaHoaDon.Text = "";
            dtpNgayThanhToan.Value = DateTime.Now;
            cbMaNhanVien.Text = "";
            txtTenNhanVien.Text = "";
            cbMaKhachHang.Text = "";
            txtTenKhachHang.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            cbMaSan.Text = "";
            txtTenSan.Text = "";
            txtTongTienSan.Text = "";
            txtGiaSan.Text = "";
            txtTienCoc.Text = "";
            dgvSan.DataSource = null;
            cbMaPhieuDat.Text = "";
            cbMaSan_DichVu.Text = "";
            cbMaDichVu.Text = ""; ;
            cbMaKhachHang.Text = "";
            txtTenDichVu.Text = "";
            txtGiaDichVu.Text = "";
            txtGiamGia.Text = "";
            txtThanhTienDichVu.Text = "";
            dgvDichVu.DataSource = null;
            txtTongTien.Text = "";
            cbMaHoaDon_TimKiem.Text = "";
            btnTimKiem.Enabled = true;
            btnThemHoaDon.Enabled = true;
            btnHuy.Enabled = false;
            btnLuu.Enabled = false;
            btnInHoaDon.Enabled = false;
            DataTable dt = dtBase.ReadData("select * from HOADON");
            ft.FillCombox(dt, cbMaHoaDon_TimKiem, "MAHOADON", "MAHOADON");
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            btnHuy.Enabled = true;
            DataTable dt = dtBase.ReadData(@"select * from HOADON hd
                                             join NHANVIEN nv on nv.MANHANVIEN = hd.MANHANVIEN
                                             where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
            if(dt.Rows.Count > 0)
            {
                txtMaHoaDon.Text = dt.Rows[0]["MAHOADON"].ToString();
                cbMaPhieuDat.Text = dt.Rows[0]["MAPHIEU"].ToString();
                dtpNgayThanhToan.Value = Convert.ToDateTime(dt.Rows[0]["NGAYTHANHTOAN"]).Date;
                cbMaNhanVien.Text = dt.Rows[0]["MANHANVIEN"].ToString();
                txtTenNhanVien.Text = dt.Rows[0]["TENNHANVIEN"].ToString();
            }
   
            DataTable dt1 = dtBase.ReadData(@"select * from HOADON hd
                                             join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                             join KHACHHANG kh on kh.MAKHACHHANG = pd.MAKHACHHANG
                                             where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
            if(dt1.Rows.Count > 0)
            {
                cbMaKhachHang.Text = dt1.Rows[0]["MAKHACHHANG"].ToString();
                txtTenKhachHang.Text = dt1.Rows[0]["TENKHACHHANG"].ToString();
                txtDiaChi.Text = dt1.Rows[0]["DIACHI"].ToString();
                txtDienThoai.Text = dt1.Rows[0]["SODIENTHOAI"].ToString();
            }
           
            DataTable dt2 = dtBase.ReadData(@"select distinct sb.MASAN, TENSAN, GIA
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
           
            dgvSan.DataSource = dt2;
            DataTable dt3 = dtBase.ReadData(@"select TIENCOC from HOADON hd
                                               join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                               where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
            if(dt3.Rows.Count > 0)
                txtTienCoc.Text = dt3.Rows[0][0].ToString();
            DataTable dt4 = dtBase.ReadData(@"select hd.MAHOADON, sum(GIA) as TongTien
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              JOIN (
                                                    SELECT DISTINCT MAPHIEU, MASAN
                                                    FROM CHITIETPHIEUDAT
                                              ) AS ct ON ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                              "group by hd.MAHOADON");
            if(dt4.Rows.Count > 0)
                txtTongTienSan.Text = dt4.Rows[0]["TongTien"].ToString();
            DataTable dt5 = dtBase.ReadData(@"select ct.MASAN, dv.MADICHVU, TENDICHVU, GIA, SLDICHVU, THANHTIEN
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
           
            dgvDichVu.DataSource = dt5;
            DataTable dt6 = dtBase.ReadData(@"select hd.MAHOADON, sum(THANHTIEN) as TongTienDichVu
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                              "group by hd.MAHOADON");
            /*if(dt6.Rows.Count > 0)
                txtTongTien.Text = (int.Parse(txtTongTienSan.Text) - int.Parse(txtTienCoc.Text) + int.Parse(dt6.Rows[0]["TongTienDichVu"].ToString())).ToString();*/
            int tongSan = int.TryParse(txtTongTienSan.Text, out var tSan) ? tSan : 0;
            int tienCoc = int.TryParse(txtTienCoc.Text, out var tCoc) ? tCoc : 0;
            int tongDV = 0;
            if (dt6.Rows.Count > 0 && dt6.Rows[0]["TongTienDichVu"] != DBNull.Value)
                tongDV = Convert.ToInt32(dt6.Rows[0]["TongTienDichVu"]);

            // === 6. Tính tổng tiền cuối cùng ===
            txtTongTien.Text = (tongSan + tongDV - tienCoc).ToString();
        }

        /*public string SinhMaTuDong(string TenBang, string prefix, string TruongMa)
        {
            string sql = $"select max({TruongMa}) from {TenBang} where {TruongMa} like '{prefix}%'";
            DataTable dt = dtBase.ReadData(sql);
            string maCu = dt.Rows[0][0].ToString();
            int so = 1;
            if (!string.IsNullOrEmpty(maCu))
            {
                string num = maCu.Substring(prefix.Length);
                int.TryParse(num, out so);
                so++;
            }
            string maMoi = prefix + so.ToString("000");
            return maMoi;
        }*/
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dgvSan_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtDienThoai_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                DataTable dt = dtBase.ReadData("select * from KHACHHANG where SODIENTHOAI = '" + txtDienThoai.Text + "'");
                if(dt.Rows.Count > 0)
                {
                    cbMaKhachHang.Text = dt.Rows[0]["MAKHACHHANG"].ToString();
                    txtTenKhachHang.Text = dt.Rows[0]["TENKHACHHANG"].ToString();
                    txtDiaChi.Text = dt.Rows[0]["DIACHI"].ToString();
                }
                else
                {
                    string maKhach = TienIch.SinhMaTuDong("KHACHHANG", "KH", "MAKHACHHANG");
                    cbMaKhachHang.Text = maKhach;
                    if(txtTenKhachHang.Text == "")
                    {
                        MessageBox.Show("Bạn phải nhập tên khách hàng");
                        txtTenKhachHang.Focus();
                        return;
                    }
                    if(txtDiaChi.Text == "")
                    {
                        MessageBox.Show("Bạn phải nhập địa chỉ khách hàng");
                        txtDiaChi.Focus();
                        return;
                    }
                    string sql = $@"insert into KHACHHANG(MAKHACHHANG, TENKHACHHANG, SODIENTHOAI, DIACHI)
                                    values('{cbMaKhachHang.Text}', N'{txtTenKhachHang.Text}', '{txtDienThoai.Text}', N'{txtDiaChi.Text}')";
                    dtBase.UpdateData(sql);
                    MessageBox.Show("Đã thêm khách hàng mới");
                }
            }
        }

        private void btnThemHoaDon_Click(object sender, EventArgs e)
        {
            reset();
            string maHoaDon = TienIch.SinhMaTuDong("HOADON", "HD", "MAHOADON");
            txtMaHoaDon.Text = maHoaDon;
            btnLuu.Enabled = true;

            
        }

        private void cbMaPhieuDat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMaPhieuDat.SelectedValue != null)
            {
                DataTable dt = dtBase.ReadData(@"select distinct sb.MASAN, TENSAN, GIA from CHITIETPHIEUDAT ct
                                                 join SANBONG sb on ct.MASAN = sb.MASAN
                                                 where ct.MAPHIEU = '" + cbMaPhieuDat.Text + "'");
                if(dt.Rows.Count > 0)
                    dgvSan.DataSource = dt;
                DataTable dt2 = dtBase.ReadData(@"select TIENCOC from PHIEUDATSAN where MAPHIEU = '" + cbMaPhieuDat.Text + "'");
                if (dt2.Rows.Count > 0)
                {
                    txtTienCoc.Text = dt2.Rows[0][0].ToString();
                }
                DataTable dt3 = dtBase.ReadData(@"select pd.MAPHIEU, sum(GIA) as TongTien
                                               from PHIEUDATSAN pd
                                               JOIN (
                                                   SELECT DISTINCT MAPHIEU, MASAN
                                                   FROM CHITIETPHIEUDAT
                                               ) AS ct ON ct.MAPHIEU = pd.MAPHIEU
                                               join SANBONG sb on sb.MASAN = ct.MASAN
                                               where pd.MAPHIEU = '" + cbMaPhieuDat.Text.Trim() + "'" +
                                              "group by pd.MAPHIEU");
                if(dt3.Rows.Count > 0)
                    txtTongTienSan.Text = dt3.Rows[0]["TongTien"].ToString();
                /*DataTable dt4 = dtBase.ReadData(@"select sb.MASAN, TENSAN, GIA
                                              from PHIEUDATSAN pd
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where pd.MAPHIEU = '" + cbMaPhieuDat.Text.Trim() + "'");
                dgvSan.DataSource = dt4;*/
                DataTable dt5 = dtBase.ReadData(@"select ct.MASAN, dv.MADICHVU, TENDICHVU, GIA, SLDICHVU, THANHTIEN
                                              from PHIEUDATSAN pd
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where pd.MAPHIEU = '" + cbMaPhieuDat.Text.Trim() + "'");
                if(dt5.Rows.Count > 0)
                    dgvDichVu.DataSource = dt5;
                DataTable dt6 = dtBase.ReadData(@"select sum(Gia*SLDICHVU) as TongTienDichVu
                                              from PHIEUDATSAN pd
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where pd.MAPHIEU = '" + cbMaPhieuDat.Text.Trim() + "'");
                int tongSan = int.TryParse(txtTongTienSan.Text, out var tSan) ? tSan : 0;
                int tienCoc = int.TryParse(txtTienCoc.Text, out var tCoc) ? tCoc : 0;
                int tongDV = 0;
                if (dt6.Rows.Count > 0 && dt6.Rows[0]["TongTienDichVu"] != DBNull.Value)
                    tongDV = Convert.ToInt32(dt6.Rows[0]["TongTienDichVu"]);

                // === 6. Tính tổng tiền cuối cùng ===
                txtTongTien.Text = (tongSan + tongDV - tienCoc).ToString();
                //txtTongTien.Text = (int.Parse(txtTongTienSan.Text) - int.Parse(txtTienCoc.Text) + int.Parse(dt6.Rows[0]["TongTienDichVu"].ToString())).ToString();
                }
            }

        private void cbMaPhieuDat_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
        }

        private void cbMaSan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbMaSan.SelectedValue != null)
            {
                DataTable dt = dtBase.ReadData("select * from SANBONG where MASAN = '" + cbMaSan.Text + "'");
                if(dt.Rows.Count > 0)
                {
                    txtTenSan.Text = dt.Rows[0]["TENSAN"].ToString();
                    txtGiaSan.Text = dt.Rows[0]["Gia"].ToString();
                }
            }
        }

        private void cbMaSan_DichVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbMaDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbMaDichVu.SelectedValue != null)
            {
                DataTable dt = dtBase.ReadData("select * from DICHVU where MADICHVU = '" + cbMaDichVu.Text + "'");
                if(dt.Rows.Count > 0)
                {
                    txtTenDichVu.Text = dt.Rows[0]["TENDICHVU"].ToString();
                    txtGiaDichVu.Text = dt.Rows[0]["GIA"].ToString();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if(txtDienThoai.Text == "")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại khách hàng");
                txtDienThoai.Focus();
                return;
            }
            if (txtTenKhachHang.Text == "")
            {
                MessageBox.Show("Bạn phải nhập tên khách hàng");
                txtTenKhachHang.Focus();
                return;
            }
            if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Bạn phải nhập địa chỉ khách hàng");
                txtDiaChi.Focus();
                return;
            }
            if (cbMaPhieuDat.Text == "")
            {
                MessageBox.Show("Bạn phải nhập mã phiếu đặt");
                cbMaPhieuDat.Focus();
                return;
            }
            string ngay = dtpNgayThanhToan.Value.ToString("yyyy-MM-dd");
            string sql = $@"insert into HOADON (MAHOADON, MAPHIEU, MANHANVIEN, NGAYTHANHTOAN, TONGTIEN)
                            values('{txtMaHoaDon.Text}', '{cbMaPhieuDat.Text}', '{cbMaNhanVien.Text}', '{ngay}', {txtTongTien.Text})";
            dtBase.UpdateData(sql);
            MessageBox.Show("Đã lưu hóa đơn");
            DataTable dt = dtBase.ReadData("select * from HOADON");
            ft.FillCombox(dt, cbMaHoaDon_TimKiem, "MAHOADON", "MAHOADON");
            cbMaHoaDon_TimKiem.SelectedIndex = -1;
        }

        private void dgvSan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc sẽ xóa dòng này không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                string sql = $@"delete CHITIETPHIEUDAT
                                where MAPHIEU = '{cbMaPhieuDat.Text}' and MASAN = '{dgvSan.CurrentRow.Cells["MASAN"].Value.ToString().Trim()}'";
                dtBase.UpdateData(sql);
                DataTable dt = dtBase.ReadData($"select MASAN from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieuDat.Text}'");
                if(dt.Rows.Count > 0)
                {
                    DataTable dt2 = dtBase.ReadData(@"select distinct sb.MASAN, TENSAN, GIA
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
                    dgvSan.DataSource = dt2;
                    DataTable dt3 = dtBase.ReadData(@"select hd.MAHOADON, sum(GIA) as TongTien
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              JOIN (
                                                    SELECT DISTINCT MAPHIEU, MASAN
                                                    FROM CHITIETPHIEUDAT
                                              ) AS ct ON ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                             "group by hd.MAHOADON");
                    txtTongTienSan.Text = dt3.Rows[0]["TongTien"].ToString();
                    DataTable dt5 = dtBase.ReadData(@"select ct.MASAN, dv.MADICHVU, TENDICHVU, GIA, SLDICHVU, THANHTIEN
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
                    dgvDichVu.DataSource = dt5;
                    DataTable dt6 = dtBase.ReadData(@"select hd.MAHOADON, sum(THANHTIEN) as TongTienDichVu
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                                      "group by hd.MAHOADON");
                    txtTongTien.Text = (int.Parse(txtTongTienSan.Text) - int.Parse(txtTienCoc.Text) + int.Parse(dt6.Rows[0]["TongTienDichVu"].ToString())).ToString();
                }
                else
                {
                    dtBase.UpdateData($"delete HOADON where MAHOADON = '{txtMaHoaDon.Text}'");
                    dtBase.UpdateData($"delete PHIEUDATSAN where MAPHIEU = '{cbMaPhieuDat.Text}'");

                    reset();
                }
            }
        }

        private void dgvDichVu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc sẽ xóa dòng này không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string sql = $@"delete CHITIETPHIEUDAT
                                where MAPHIEU = '{cbMaPhieuDat.Text}' and MASAN = '{dgvDichVu.CurrentRow.Cells["MASAN"].Value.ToString().Trim()}' and MADICHVU = '{dgvDichVu.CurrentRow.Cells["MADICHVU"].Value.ToString().Trim()}'";
                dtBase.UpdateData(sql);
                DataTable dt = dtBase.ReadData($"select MASAN from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieuDat.Text}'");
                if (dt.Rows.Count > 0)
                {
                    DataTable dt2 = dtBase.ReadData(@"select distinct sb.MASAN, TENSAN, GIA
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
                    dgvSan.DataSource = dt2;
                    DataTable dt3 = dtBase.ReadData(@"select hd.MAHOADON, sum(GIA) as TongTien
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              JOIN (
                                                    SELECT DISTINCT MAPHIEU, MASAN
                                                    FROM CHITIETPHIEUDAT
                                              ) AS ct ON ct.MAPHIEU = pd.MAPHIEU
                                              join SANBONG sb on sb.MASAN = ct.MASAN
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                             "group by hd.MAHOADON");
                    txtTongTienSan.Text = dt3.Rows[0]["TongTien"].ToString();
                    DataTable dt5 = dtBase.ReadData(@"select ct.MASAN, dv.MADICHVU, TENDICHVU, GIA, SLDICHVU, THANHTIEN
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'");
                    dgvDichVu.DataSource = dt5;
                    DataTable dt6 = dtBase.ReadData(@"select hd.MAHOADON, sum(SLDICHVU * GIA) as TongTienDichVu
                                              from HOADON hd
                                              join PHIEUDATSAN pd on pd.MAPHIEU = hd.MAPHIEU
                                              join CHITIETPHIEUDAT ct on ct.MAPHIEU = pd.MAPHIEU
                                              join DICHVU dv on dv.MADICHVU = ct.MADICHVU
                                              where MAHOADON = '" + cbMaHoaDon_TimKiem.Text.Trim() + "'" +
                                                      "group by hd.MAHOADON");
                    txtTongTien.Text = (int.Parse(txtTongTienSan.Text) - int.Parse(txtTienCoc.Text) + int.Parse(dt6.Rows[0]["TongTienDichVu"].ToString())).ToString();
                }
                else
                {
                    dtBase.UpdateData($"delete HOADON where MAHOADON = '{txtMaHoaDon.Text}'");
                    dtBase.UpdateData($"delete PHIEUDATSAN where MAPHIEU = '{cbMaPhieuDat.Text}'");
                    string ngay = dtpNgayThanhToan.Value.ToString("yyyy-MM-dd");
                    DataTable dt3 = dtBase.ReadData(@"select pd.MAPHIEU from PHIEUDATSAN pd
                                             where cast(pd.NgayDa as Date) = '" + ngay + "'" +
                                                    "and MAPHIEU not in (select MAPHIEU from HOADON where cast(NGAYTHANHTOAN as Date) = '" + ngay + "')");
                    if (dt3.Rows.Count > 0)
                    {
                        ft.FillCombox(dt3, cbMaPhieuDat, "MAPHIEU", "MAPHIEU");
                        reset();
                        cbMaPhieuDat.SelectedIndex = -1;
                    }
                    reset();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này không ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                dtBase.UpdateData($"delete HOADON where MAHOADON = '{txtMaHoaDon.Text}'");
                dtBase.UpdateData($"delete CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieuDat.Text}'");
                dtBase.UpdateData($"delete PHIEUDATSAN where MAPHIEU = '{cbMaPhieuDat.Text}'");
                string ngay = dtpNgayThanhToan.Value.ToString("yyyy-MM-dd");
                DataTable dt3 = dtBase.ReadData(@"select pd.MAPHIEU from PHIEUDATSAN pd
                                             where cast(pd.NgayDa as Date) = '" + ngay + "'" +
                                                "and MAPHIEU not in (select MAPHIEU from HOADON where cast(NGAYTHANHTOAN as Date) = '" + ngay + "')");
                if (dt3.Rows.Count > 0)
                {
                    ft.FillCombox(dt3, cbMaPhieuDat, "MAPHIEU", "MAPHIEU");
                    reset();
                    cbMaPhieuDat.SelectedIndex = -1;
                }
                reset();
            }
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
