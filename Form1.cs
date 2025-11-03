using QuanLyDatSanBong.DatSan;
using QuanLyDatSanBong.HoaDon;
using QuanLyDatSanBong.QuanLy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDatSanBong
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            pbLogo.Image = Image.FromFile("Logo//Logo.png");
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbDatSan.Image = Image.FromFile("Icons//DatSanIcon.png");
            pbDatSan.SizeMode = PictureBoxSizeMode.Zoom;
            pbNhanSan.Image = Image.FromFile("Icons//NhanSanIcon.png");
            pbNhanSan.SizeMode = PictureBoxSizeMode.Zoom;
            pbDichVuVaThanhToan.Image = Image.FromFile("Icons//DichVuVaThanhToanIcon.png");
            pbDichVuVaThanhToan.SizeMode = PictureBoxSizeMode.Zoom;
            pbThongKeDoanhThu.Image = Image.FromFile("Icons//ThongKeDoanhThuIcon.png");
            pbThongKeDoanhThu.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuanLySan.Image = Image.FromFile("Icons//QuanLySanIcon.jpg");
            pbQuanLySan.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuanLyNhanVien.Image = Image.FromFile("Icons//QuanLyNhanVienIcon.png");
            pbQuanLyNhanVien.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuanLyKhachHang.Image = Image.FromFile("Icons//QuanLyKhachHangIcon.png");
            pbQuanLyKhachHang.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuanLyHoaDon.Image = Image.FromFile("Icons//QuanLyHoaDonIcon.png");
            pbQuanLyHoaDon.SizeMode = PictureBoxSizeMode.Zoom;
            pbQuanLyDichVu.Image = Image.FromFile("Icons//QuanLyDichVuIcon.png");
            pbQuanLyDichVu.SizeMode = PictureBoxSizeMode.Zoom;
            pbThongTinCaNhan.Image = Image.FromFile("Icons//ThongTinCaNhanIcon.png");
            pbThongTinCaNhan.SizeMode = PictureBoxSizeMode.Zoom;
            pbDangXuat.Image = Image.FromFile("Icons//DangXuatIcon.png");
            pbDangXuat.SizeMode = PictureBoxSizeMode.Zoom;
            pbBackGround.Image = Image.FromFile("Background//BackGround.png");
            pbBackGround.SizeMode = PictureBoxSizeMode.Zoom;
            pnDatSan.MouseEnter += panel_MouseEnter;
            lblDatSan.MouseEnter += panel_MouseEnter;
            pbDatSan.MouseEnter += panel_MouseEnter;
            pnDatSan.MouseLeave += panel_MouseLeave;
            lblDatSan.MouseLeave += panel_MouseLeave;
            pbDatSan.MouseLeave += panel_MouseLeave;
            pnNhanSan.MouseEnter += panel_MouseEnter;
            lblNhanSan.MouseEnter += panel_MouseEnter;
            pbNhanSan.MouseEnter += panel_MouseEnter;
            pnNhanSan.MouseLeave += panel_MouseLeave;
            lblNhanSan.MouseLeave += panel_MouseLeave;
            pbNhanSan.MouseLeave += panel_MouseLeave;
            pnDichVuVaThanhToan.MouseEnter += panel_MouseEnter;
            lblDichVuVaThanhToan.MouseEnter += panel_MouseEnter;
            pbDichVuVaThanhToan.MouseEnter += panel_MouseEnter;
            pnDichVuVaThanhToan.MouseLeave += panel_MouseLeave;
            lblDichVuVaThanhToan.MouseLeave += panel_MouseLeave;
            pbDichVuVaThanhToan.MouseLeave += panel_MouseLeave;
            pnThongKeDoanhThu.MouseEnter += panel_MouseEnter;
            lblThongKeDoanhThu.MouseEnter += panel_MouseEnter;
            pbThongKeDoanhThu.MouseEnter += panel_MouseEnter;
            pnThongKeDoanhThu.MouseLeave += panel_MouseLeave;
            lblThongKeDoanhThu.MouseLeave += panel_MouseLeave;
            pbThongKeDoanhThu.MouseLeave += panel_MouseLeave;
            pnQuanLySan.MouseEnter += panel_MouseEnter;
            lblQuanLySan.MouseEnter += panel_MouseEnter;
            pbQuanLySan.MouseEnter += panel_MouseEnter;
            pnQuanLySan.MouseLeave += panel_MouseLeave;
            lblQuanLySan.MouseLeave += panel_MouseLeave;
            pbQuanLySan.MouseLeave += panel_MouseLeave;
            pnQuanLyNhanVien.MouseEnter += panel_MouseEnter;
            lblQuanLyNhanVien.MouseEnter += panel_MouseEnter;
            pbQuanLyNhanVien.MouseEnter += panel_MouseEnter;
            pnQuanLyNhanVien.MouseLeave += panel_MouseLeave;
            lblQuanLyNhanVien.MouseLeave += panel_MouseLeave;
            pbQuanLyNhanVien.MouseLeave += panel_MouseLeave;
            pnQuanLyKhachHang.MouseEnter += panel_MouseEnter;
            lblQuanLyKhachHang.MouseEnter += panel_MouseEnter;
            pbQuanLyKhachHang.MouseEnter += panel_MouseEnter;
            pnQuanLyKhachHang.MouseLeave += panel_MouseLeave;
            lblQuanLyKhachHang.MouseLeave += panel_MouseLeave;
            pbQuanLyKhachHang.MouseLeave += panel_MouseLeave;
            pnQuanLyHoaDon.MouseEnter += panel_MouseEnter;
            lblQuanLyHoaDon.MouseEnter += panel_MouseEnter;
            pbQuanLyHoaDon.MouseEnter += panel_MouseEnter;
            pnQuanLyHoaDon.MouseLeave += panel_MouseLeave;
            lblQuanLyHoaDon.MouseLeave += panel_MouseLeave;
            pbQuanLyHoaDon.MouseLeave += panel_MouseLeave;
            pnQuanLyDichVu.MouseEnter += panel_MouseEnter;
            lblQuanLyDichVu.MouseEnter += panel_MouseEnter;
            pbQuanLyDichVu.MouseEnter += panel_MouseEnter;
            pnQuanLyDichVu.MouseLeave += panel_MouseLeave;
            lblQuanLyDichVu.MouseLeave += panel_MouseLeave;
            pbQuanLyDichVu.MouseLeave += panel_MouseLeave;
            pbThongTinCaNhan.MouseEnter += pnThongTinCaNhan_MouseEnter;
            lblThongTinCaNhan.MouseEnter += pnThongTinCaNhan_MouseEnter;
           
            pbThongTinCaNhan.MouseLeave += pnThongTinCaNhan_MouseLeave;
            lblThongTinCaNhan.MouseLeave += pnThongTinCaNhan_MouseLeave;
           
            lblDangXuat.MouseEnter += pnDangXuat_MouseEnter;
            pbDangXuat.MouseEnter += pnDangXuat_MouseEnter;

            pbDangXuat.MouseLeave += pnDangXuat_MouseLeave;
            lblDangXuat.MouseLeave += pnDangXuat_MouseLeave;
            
            pbQuanLyHoaDon.Click += pnQuanLyHoaDon_Click;
            lblQuanLyHoaDon.Click += pnQuanLyHoaDon_Click;

            pbDatSan.Click += pnDatSan_Click;
            lblDatSan.Click += pnDatSan_Click;

            pbQuanLySan.Click += pnQuanLySan_Click;
            lblQuanLySan.Click += pnQuanLySan_Click;

        }
        private void panel_MouseEnter(object sender, EventArgs e)
        {
            Panel pn = null;
            if(sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if(pn != null)
            {
                pn.BackColor = Color.Green;
            }
        } 
        private void panel_MouseLeave(object sender, EventArgs e)
        {
            Panel pn = null;
            if(sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if(pn != null)
            {
                pn.BackColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void pbQuanLyKhachHang_Click(object sender, EventArgs e)
        {

        }

        private void pnThongTinCaNhan_MouseEnter(object sender, EventArgs e)
        {
            Panel pn = null;
            if(sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if(pn != null)
            {
                pn.BackColor = Color.Green;
            }
        }

        private void pnThongTinCaNhan_MouseLeave(object sender, EventArgs e)
        {
            Panel pn = null;
            if (sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if (pn != null)
            {
                pn.BackColor = Color.DarkGreen;
            }
        }

        private void pnDangXuat_MouseEnter(object sender, EventArgs e)
        {
            Panel pn = null;
            if (sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if (pn != null)
            {
                pn.BackColor = Color.Green;
            }
        }

        private void pnDangXuat_MouseLeave(object sender, EventArgs e)
        {
            Panel pn = null;
            if (sender is Panel)
            {
                pn = (Panel)sender;
            }
            else
            {
                pn = (Panel)((Control)sender).Parent;
            }
            if (pn != null)
            {
                pn.BackColor = Color.DarkGreen;
            }
        }

        private void pnQuanLyHoaDon_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnQuanLyHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon hoaDon = new frmHoaDon();
            hoaDon.ShowDialog();
        }

        private void pnDatSan_Click(object sender, EventArgs e)
        {
            frmDatSan datSan = new frmDatSan();
            datSan.ShowDialog();
        }

        private void pnQuanLySan_Click(object sender, EventArgs e)
        {
            frmQuanLySan quanLySan = new frmQuanLySan(); 
            quanLySan.ShowDialog();
        }
    }
}
