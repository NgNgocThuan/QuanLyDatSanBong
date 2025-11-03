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

namespace QuanLyDatSanBong.DatSan
{
    public partial class frmDatSan : Form
    {
        DataProcessor dtBase = new DataProcessor();
        Function ft = new Function();
        public frmDatSan()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtDienThoai.Text == "")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại khách hàng");
                txtDienThoai.Focus();
                return;
            }
            if (cbMaSan.Text == "")
            {
                MessageBox.Show("Bạn phải chọn mã sân");
                cbMaSan.Focus();
                return;
            }
            if (cbMaDichVu.Text == "")
            {
                MessageBox.Show("Bạn phải chọn mã dịch vụ");
                cbMaDichVu.Focus();
                return;
            }
            if (txtSoLuong.Text == "")
            {
                MessageBox.Show("Bạn phải nhập số lượng dịch vụ");
                txtSoLuong.Focus();
                return;
            }
            string ngay = dtpNgayDa.Value.ToString("yyyy-MM-dd");
            string gioBatDau = dtpGioBatDau.Value.ToString("HH:mm:ss");
            string gioKetThuc = dtpGioKetThuc.Value.ToString("HH:mm:ss");
            DataTable dtPhieu = dtBase.ReadData($@"select * from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieu.Text}'
                                                   and MASAN = '{cbMaSan.Text}'");
            if (dtPhieu.Rows.Count == 0)
            {
                string sql = $@"
                            select count(*) 
                            from CHITIETPHIEUDAT ct
                            join PHIEUDATSAN pd on ct.MAPHIEU = pd.MAPHIEU
                            where ct.MASAN = '{cbMaSan.Text}'
                            and pd.NGAYDA = '{ngay}'
                            and (
                                 pd.GIOBATDAU < '{gioKetThuc}' 
                                 and pd.GIOKETTHUC > '{gioBatDau}'
                            )";

                DataTable dtCheck = dtBase.ReadData(sql);
                int soLuong = Convert.ToInt32(dtCheck.Rows[0][0]);
                if (soLuong > 0)
                {
                    MessageBox.Show("Sân đã được đặt vào khung giờ này. Vui lòng chọn sân hoặc khung giờ khác.");
                    return;
                }
            }
            else
            {
                DataTable dtCheck2 = dtBase.ReadData($@"select * from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieu.Text}' and MASAN = '{cbMaSan.Text}' and MADICHVU = '{cbMaDichVu.Text}'");
                if (dtCheck2.Rows.Count > 0)
                {
                    MessageBox.Show("Dịch vụ đã được thêm vào phiếu đặt sân này cho sân đã chọn.");
                    return;
                }
            }
            DataTable dt1 = dtBase.ReadData("select * from PHIEUDATSAN where MAPHIEU = '" + cbMaPhieu.Text + "'");
            if (dt1.Rows.Count == 0)
            {
                string sql2 = $@"insert into PHIEUDATSAN(MAPHIEU, MAKHACHHANG, NGAYDAT, GIOBATDAU, GIOKETTHUC, NGAYDA)
                            values('{cbMaPhieu.Text}', '{cbMaKhachHang.Text}', '{dtpNgayDat.Value:yyyy-MM-dd}', '{dtpGioBatDau.Value:HH:mm}', '{dtpGioKetThuc.Value:HH:mm}', '{dtpNgayDa.Value:yyyy-MM-dd}')";
                dtBase.UpdateData(sql2);
            }
            int thnhTien = 0;
            DataTable dtDV = dtBase.ReadData("select GIA from DICHVU where MADICHVU = '" + cbMaDichVu.Text + "'");
            if (dtDV.Rows.Count > 0)
            {
                thnhTien = Convert.ToInt32(dtDV.Rows[0]["GIA"]) * Convert.ToInt32(txtSoLuong.Text);
            }
            string sqlCT = $@"insert into CHITIETPHIEUDAT(MAPHIEU, MASAN, MADICHVU, SLDICHVU, THANHTIEN)
                              values('{cbMaPhieu.Text}', '{cbMaSan.Text}', '{cbMaDichVu.Text}', {txtSoLuong.Text}, {thnhTien})";
            dtBase.UpdateData(sqlCT);
            DataTable dt3 = dtBase.ReadData(@"select pd.MAPHIEU, sum(GIA * 0.3) as TienCoc
                                               from PHIEUDATSAN pd
                                               JOIN (
                                                   SELECT DISTINCT MAPHIEU, MASAN
                                                   FROM CHITIETPHIEUDAT
                                               ) AS ct ON ct.MAPHIEU = pd.MAPHIEU
                                               join SANBONG sb on sb.MASAN = ct.MASAN
                                               where pd.MAPHIEU = '" + cbMaPhieu.Text.Trim() + "'" +
                                             "group by pd.MAPHIEU");
            if (dt3.Rows.Count > 0)
            {
                txtTienCoc.Text = dt3.Rows[0]["TienCoc"].ToString();
                dtBase.UpdateData("update PHIEUDATSAN set TIENCOC = " + txtTienCoc.Text + " where MAPHIEU = '" + cbMaPhieu.Text + "'");
            }
            DataTable dt4 = dtBase.ReadData("select * from PHIEUDATSAN where MAPHIEU = '" + cbMaPhieu.Text + "'");
            dgvPhieuDat.DataSource = dt4;
            DataTable dt5 = dtBase.ReadData("select * from CHITIETPHIEUDAT where MAPHIEU = '" + cbMaPhieu.Text + "'");
            dgvChiTiet.DataSource = dt5;
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void txtDienThoai_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt = dtBase.ReadData("select * from KHACHHANG where SODIENTHOAI = '" + txtDienThoai.Text + "'");
                if (dt.Rows.Count > 0)
                {
                    cbMaKhachHang.Text = dt.Rows[0]["MAKHACHHANG"].ToString();
                    txtTenKhachHang.Text = dt.Rows[0]["TENKHACHHANG"].ToString();
                    txtDiaChi.Text = dt.Rows[0]["DIACHI"].ToString();
                }
                else
                {
                    string maKhach = TienIch.SinhMaTuDong("KHACHHANG", "KH", "MAKHACHHANG");
                    cbMaKhachHang.Text = maKhach;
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
                    string sql = $@"insert into KHACHHANG(MAKHACHHANG, TENKHACHHANG, SODIENTHOAI, DIACHI)
                                    values('{cbMaKhachHang.Text}', N'{txtTenKhachHang.Text}', '{txtDienThoai.Text}', N'{txtDiaChi.Text}')";
                    dtBase.UpdateData(sql);
                    MessageBox.Show("Đã thêm khách hàng mới");
                }
            }
        }

        private void frmDatSan_Load(object sender, EventArgs e)
        {
            DataTable dt = dtBase.ReadData("select * from PHIEUDATSAN");
            dgvPhieuDat.DataSource = dt;
            ft.FillCombox(dt, cbMaPhieu, "MAPHIEU", "MAPHIEU");
            cbMaPhieu.SelectedIndex = -1;
            DataTable dtSan = dtBase.ReadData("select * from SANBONG");
            ft.FillCombox(dtSan, cbMaSan, "MASAN", "MASAN");
            cbMaSan.SelectedIndex = -1;
            DataTable dtDichVu = dtBase.ReadData("select * from DICHVU");
            ft.FillCombox(dtDichVu, cbMaDichVu, "MADICHVU", "MADICHVU");
            cbMaDichVu.SelectedIndex = -1;
            dtpGioBatDau.Format = DateTimePickerFormat.Custom;
            dtpGioBatDau.CustomFormat = "HH:mm";
            dtpGioBatDau.ShowUpDown = true;
            dtpGioKetThuc.Format = DateTimePickerFormat.Custom;
            dtpGioKetThuc.CustomFormat = "HH:mm";
            dtpGioKetThuc.Enabled = false;
            btnSua.Enabled = false;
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
        private void reset()
        {
            cbMaKhachHang.Text = "";
            txtTenKhachHang.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            cbMaPhieu.Text = "";
            dgvPhieuDat.DataSource = null;
            dgvChiTiet.DataSource = null;
            cbMaSan.Text = "";
            cbMaDichVu.Text = "";
            txtTenDichVu.Text = "";
            txtSoLuong.Text = "";
        }

        private void cbMaPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*if(cbMaPhieu.SelectedValue != null)
            {
                DataTable dt = dtBase.ReadData("select * from PHIEUDATSAN where MAPHIEU = '" + cbMaPhieu.Text + "'");
                if (dt.Rows.Count > 0)
                {
                    cbMaKhachHang.Text = dt.Rows[0]["MAKHACHHANG"].ToString();
                    dtpNgayDat.Value = Convert.ToDateTime(dt.Rows[0]["NGAYDAT"]);
                    dtpGioBatDau.Value = DateTime.Today.Add((TimeSpan)dt.Rows[0]["GIOBATDAU"]);
                    dtpGioKetThuc.Value = DateTime.Today.Add((TimeSpan)dt.Rows[0]["GIOKETTHUC"]);
                    DataTable dtCT = dtBase.ReadData("select * from CHITIETPHIEUDAT where MAPHIEU = '" + cbMaPhieu.Text + "'");
                    dgvPhieuDat.DataSource = dtCT;
                    txtTienCoc.Text = dt.Rows[0]["TIENCOC"].ToString();
                }
            }*/
        }

        private void dgvPhieuDat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua.Enabled = true;
            cbMaPhieu.Text = dgvPhieuDat.CurrentRow.Cells["MAPHIEU"].Value.ToString();
            dtpNgayDat.Value = Convert.ToDateTime(dgvPhieuDat.CurrentRow.Cells["NGAYDAT"].Value);
            dtpGioBatDau.Value = DateTime.Today.Add((TimeSpan)dgvPhieuDat.CurrentRow.Cells["GIOBATDAU"].Value);
            dtpGioKetThuc.Value = DateTime.Today.Add((TimeSpan)dgvPhieuDat.CurrentRow.Cells["GIOKETTHUC"].Value);
            dtpNgayDa.Value = Convert.ToDateTime(dgvPhieuDat.CurrentRow.Cells["NGAYDA"].Value);
            txtTienCoc.Text = dgvPhieuDat.CurrentRow.Cells["TIENCOC"].Value.ToString();
            cbMaKhachHang.Text = dgvPhieuDat.CurrentRow.Cells["MAKHACHHANG"].Value.ToString();
            DataTable dtKH = dtBase.ReadData("select * from KHACHHANG where MAKHACHHANG = '" + cbMaKhachHang.Text + "'");
            txtTenKhachHang.Text = dtKH.Rows[0]["TENKHACHHANG"].ToString();
            txtDiaChi.Text = dtKH.Rows[0]["DIACHI"].ToString();
            txtDienThoai.Text = dtKH.Rows[0]["SODIENTHOAI"].ToString();
            DataTable dtCT = dtBase.ReadData("select * from CHITIETPHIEUDAT where MAPHIEU = '" + cbMaPhieu.Text + "'");
            dgvChiTiet.DataSource = dtCT;
        }

        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua.Enabled = true;
            cbMaSan.Text = dgvChiTiet.CurrentRow.Cells["MASAN"].Value.ToString();
            cbMaDichVu.Text = dgvChiTiet.CurrentRow.Cells["MADICHVU"].Value.ToString();
            txtSoLuong.Text = dgvChiTiet.CurrentRow.Cells["SLDICHVU"].Value.ToString();
            DataTable dtDV = dtBase.ReadData("select TENDICHVU from DICHVU where MADICHVU = '" + cbMaDichVu.Text + "'");
            if (dtDV.Rows.Count > 0)
            {
                txtTenDichVu.Text = dtDV.Rows[0][0].ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            reset();
            cbMaPhieu.Text = TienIch.SinhMaTuDong("PHIEUDATSAN", "P", "MAPHIEU");
            cbMaPhieu.Enabled = false;
        }

        private void cbMaDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dtDV = dtBase.ReadData("select TENDICHVU from DICHVU where MADICHVU = '" + cbMaDichVu.Text + "'");
            if (dtDV.Rows.Count > 0)
                txtTenDichVu.Text = dtDV.Rows[0]["TENDICHVU"].ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            dtBase.UpdateData($@"update PHIEUDATSAN 
                                 set MAKHACHHANG = '{cbMaKhachHang.Text}'
                                    , NGAYDAT = '{dtpNgayDat.Value:yyyy-MM-dd}'
                                    , GIOBATDAU = '{dtpGioBatDau.Value:HH:mm}'
                                    , GIOKETTHUC = '{dtpGioKetThuc.Value:HH:mm}'
                                    , NGAYDA = '{dtpNgayDa.Value:yyyy-MM-dd}'
                                    ,TIENCOC = {txtTienCoc.Text}
                                    where MAPHIEU = '{cbMaPhieu.Text}'");
            dtBase.UpdateData($@"update CHITIETPHIEUDAT
                                    set MASAN = '{cbMaSan.Text}'
                                        , MADICHVU = '{cbMaDichVu.Text}'
                                        , SLDICHVU = {txtSoLuong.Text}
                                        , THANHTIEN = (select GIA from DICHVU where MADICHVU = '{cbMaDichVu.Text}') * {txtSoLuong.Text}
                                        where MAPHIEU = '{cbMaPhieu.Text}' and MASAN = '{cbMaSan.Text}'");
            DataTable dt4 = dtBase.ReadData("select * from PHIEUDATSAN");
            dgvPhieuDat.DataSource = dt4;
            DataTable dt5 = dtBase.ReadData("select * from CHITIETPHIEUDAT where MAPHIEU = '" + cbMaPhieu.Text + "'");
            dgvChiTiet.DataSource = dt5;
        }

        private void dgvChiTiet_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiết phiếu đặt sân này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                dtBase.UpdateData($@"delete from CHITIETPHIEUDAT 
                                 where MAPHIEU = '{cbMaPhieu.Text}' and MASAN = '{cbMaSan.Text}' and MADICHVU = '{cbMaDichVu.Text}'");
                DataTable dt = dtBase.ReadData($@"select * from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieu.Text}'");
                if (dt.Rows.Count == 0)
                {
                    dtBase.UpdateData($@"delete from PHIEUDATSAN where MAPHIEU = '{cbMaPhieu.Text}'");
                    dgvChiTiet.DataSource = null;
                    DataTable dt2 = dtBase.ReadData("select * from PHIEUDATSAN");
                    dgvPhieuDat.DataSource = dt2;
                    return;
                }
                DataTable dt3 = dtBase.ReadData("select * from CHITIETPHIEUDAT where MAPHIEU = '" + cbMaPhieu.Text + "'");
                dgvChiTiet.DataSource = dt3;
            }
        }

        private void dgvPhieuDat_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu đặt sân này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                dtBase.UpdateData($@"delete from CHITIETPHIEUDAT where MAPHIEU = '{cbMaPhieu.Text}'");
                dtBase.UpdateData($@"delete from PHIEUDATSAN where MAPHIEU = '{cbMaPhieu.Text}'");
                DataTable dt2 = dtBase.ReadData("select * from PHIEUDATSAN");
                dgvPhieuDat.DataSource = dt2;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ngay = dtpTimKiem.Value.ToString("yyyy-MM-dd");
            DataTable dt = dtBase.ReadData($@"select * from PHIEUDATSAN 
                                             where NGAYDA = '{ngay}'");
            dgvPhieuDat.DataSource = dt;
        }
    }
}
