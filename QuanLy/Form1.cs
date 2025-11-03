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

namespace QuanLyDatSanBong.QuanLy
{
    public partial class frmQuanLySan : Form
    {
        public frmQuanLySan()
        {
            InitializeComponent();
        }
        DataProcessor dtBase = new DataProcessor();
        Function ft = new Function();

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable dt = dtBase.ReadData("select * from SANBONG");
            ft.FillCombox(dt, cbMaSan, "MASAN", "MASAN");
            cbMaSan.SelectedIndex = -1;
            DataTable dt1 = dt.Copy();
            dgvDSSan.DataSource = dt1;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;

            dtpGioBatDau.Format = DateTimePickerFormat.Custom;
            dtpGioBatDau.CustomFormat = "HH:mm";
            dtpGioBatDau.ShowUpDown = true;
            dtpGioKetThuc.Format = DateTimePickerFormat.Custom;
            dtpGioKetThuc.CustomFormat = "HH:mm";
            dtpGioKetThuc.Enabled = false;
        }
        private void reset()
        {
            cbMaSan.SelectedIndex = -1;
            txtTenSan.Text = "";
            txtLoaiSan.Text = "";
            txtGiaSan.Text = "";
            txtDiaChi.Text = "";
            dgvDSSan_TimKiem.DataSource = null;
        }
        private void dgvDSSan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            cbMaSan.Text = dgvDSSan.CurrentRow.Cells["MASAN"].Value.ToString();
            txtTenSan.Text = dgvDSSan.CurrentRow.Cells["TENSAN"].Value.ToString();
            txtLoaiSan.Text = dgvDSSan.CurrentRow.Cells["LOAISAN"].Value.ToString();
            txtGiaSan.Text = dgvDSSan.CurrentRow.Cells["GIA"].Value.ToString();
            txtDiaChi.Text = dgvDSSan.CurrentRow.Cells["DIACHI"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            reset();
            cbMaSan.Text = TienIch.SinhMaTuDong("SANBONG", "SB", "MASAN");
            cbMaSan.Enabled = false;
            btnLuu.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            dtBase.UpdateData($"update SANBONG set TENSAN = '{txtTenSan.Text}', DIACHI = N'{txtDiaChi.Text}', LOAISAN = N'{txtLoaiSan.Text}', GIA = {txtGiaSan.Text} where MASAN = '{cbMaSan.Text}'");
            DataTable dt = dtBase.ReadData("select * from SANBONG");
            dgvDSSan.DataSource = dt;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sân này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                dtBase.UpdateData($"delete from SANBONG where MASAN = '{cbMaSan.Text}'");
                DataTable dt = dtBase.ReadData("select * from SANBONG");
                dgvDSSan.DataSource = dt;
                reset();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dtCheck = dtBase.ReadData($"select * from SANBONG where MASAN = '{cbMaSan.Text}'");
            if (dtCheck.Rows.Count > 0)
            {
                MessageBox.Show("Mã sân đã tồn tại, vui lòng chọn mã sân khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtTenSan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập tên sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenSan.Focus();
                return;
            }
            if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Vui lòng nhập địa chỉ sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiaChi.Focus();
                return;
            }
            if (txtLoaiSan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập loại sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLoaiSan.Focus();
                return;
            }
            if (txtGiaSan.Text == "")
            {
                MessageBox.Show("Vui lòng nhập giá sân.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGiaSan.Focus();
                return;
            }
            dtBase.UpdateData($"insert into SANBONG(MASAN, TENSAN, DIACHI, LOAISAN, GIA) values('{cbMaSan.Text}', '{txtTenSan.Text}', N'{txtDiaChi.Text}', N'{txtLoaiSan.Text}', {txtGiaSan.Text})");
            DataTable dt = dtBase.ReadData("select * from SANBONG");
            dgvDSSan.DataSource = dt;
            reset();
        }

        private void btnSanTrong_Click(object sender, EventArgs e)
        {
            string ngay = dtpNgay.Value.ToString("yyyy-MM-dd");
            string gioBatDau = dtpGioBatDau.Value.ToString("HH:mm:ss");
            string gioKetThuc = dtpGioKetThuc.Value.ToString("HH:mm:ss");
            string sql = $@"select * from SANBONG 
                            where MASAN not in(
                                select MASAN from CHITIETPHIEUDAT ct
                                join PHIEUDATSAN pd on pd.MAPHIEU = ct.MAPHIEU
                                where NGAYDA = '{ngay}' and 
                                (GIOBATDAU < '{gioKetThuc}' and GIOKETTHUC > '{gioBatDau}'))
                          ";

            DataTable dtCheck = dtBase.ReadData(sql);
            dgvDSSan_TimKiem.DataSource = dtCheck;
        }

        private void dtpGioBatDau_ValueChanged(object sender, EventArgs e)
        {

            TimeSpan gioMin = new TimeSpan(6, 0, 0);
            TimeSpan gioMax = new TimeSpan(22, 0, 0);
            TimeSpan gioBatDau = dtpGioBatDau.Value.TimeOfDay;

            if (gioBatDau < gioMin)
            {
                MessageBox.Show("Không được đặt sân trước 6:00 sáng!");
                dtpGioBatDau.Value = DateTime.Today.Add(gioMin);
            }
            else if (gioBatDau > gioMax)
            {
                MessageBox.Show("Không được đặt sân sau 22:00!");
                dtpGioBatDau.Value = DateTime.Today.Add(gioMax);
            }

            // Cập nhật giờ kết thúc = giờ bắt đầu + 2 tiếng
            DateTime gioMoi = dtpGioBatDau.Value.AddHours(2);

            // Nếu vượt quá 22:00 thì chỉnh lại
            if (gioMoi.TimeOfDay > gioMax)
                gioMoi = DateTime.Today.Add(gioMax);

            dtpGioKetThuc.Value = gioMoi;
        }

        private void btnSanDuocDat_Click(object sender, EventArgs e)
        {
            string ngay = dtpNgay.Value.ToString("yyyy-MM-dd");
            string gioBatDau = dtpGioBatDau.Value.ToString("HH:mm:ss");
            string gioKetThuc = dtpGioKetThuc.Value.ToString("HH:mm:ss");
            string sql = $@"select * from SANBONG 
                            where MASAN in(
                                select MASAN from CHITIETPHIEUDAT ct
                                join PHIEUDATSAN pd on pd.MAPHIEU = ct.MAPHIEU
                                where NGAYDA = '{ngay}' and 
                                (GIOBATDAU < '{gioKetThuc}' and GIOKETTHUC > '{gioBatDau}'))
                          ";
            DataTable dtCheck = dtBase.ReadData(sql);
            dgvDSSan_TimKiem.DataSource = dtCheck;
        }

        private void dgvDSSan_TimKiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            cbMaSan.Text = dgvDSSan.CurrentRow.Cells["MASAN"].Value.ToString();
            txtTenSan.Text = dgvDSSan.CurrentRow.Cells["TENSAN"].Value.ToString();
            txtLoaiSan.Text = dgvDSSan.CurrentRow.Cells["LOAISAN"].Value.ToString();
            txtGiaSan.Text = dgvDSSan.CurrentRow.Cells["GIA"].Value.ToString();
            txtDiaChi.Text = dgvDSSan.CurrentRow.Cells["DIACHI"].Value.ToString();
        }
    }
}
