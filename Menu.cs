using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaplon
{
    public partial class Menufrm : Form
    {
        private string quyen;
        public Menufrm()
        {
            InitializeComponent();
        }
        public Menufrm(string quyen)
        {
            InitializeComponent();
            this.quyen = quyen;
        }

        private void Menufrm_Load(object sender, EventArgs e)
        {
            if (quyen == "Admin")
            {
                bttSanpham.Enabled = true;
                bttKhachHang.Enabled = true;
                bttHoadon.Enabled = true;
                bttChitiethd.Enabled = true;
                bttNhacungcap.Enabled = true;
                bttThoatMenu.Enabled = true;
            }
            else if (quyen == "NhanVien")
            {
                bttSanpham.Enabled = true;
                bttKhachHang.Enabled = false;
                bttHoadon.Enabled = true;
                bttChitiethd.Enabled = true;
                bttNhacungcap.Enabled = false;
                bttThoatMenu.Enabled = true;
            }
        }

        private void bttThoatMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLogin f = new frmLogin();
            f.Show();
        }

        private void bttSanpham_Click(object sender, EventArgs e)
        {
            Sanphamfrm sanphamfrm = new Sanphamfrm();
            sanphamfrm.ShowDialog();
        }

        private void bttNhacungcap_Click(object sender, EventArgs e)
        {
            Nhacungcapfrm frmNCC = new Nhacungcapfrm();
            frmNCC.ShowDialog();
        }
        private void bttKhachHang_Click(object sender, EventArgs e)
        {
            Khachhangfrm frmKH = new Khachhangfrm();
            frmKH.ShowDialog();
        }
        private void bttHoadon_Click(object sender, EventArgs e)
        {
            Hoadonfrm hoadonfrm = new Hoadonfrm();
            hoadonfrm.ShowDialog();
        }

    }
}