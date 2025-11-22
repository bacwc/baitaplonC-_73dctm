using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaplon
{
    public partial class Sanphamfrm : Form
    {
        DataTable dt = new DataTable();
        public Sanphamfrm()
        {
            InitializeComponent();
        }

        private void bttThoatsp_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bttHienthitatca_Click(object sender, EventArgs e)
        {
            LoadSanpham();
        }

        private void LoadSanpham()
        {
            string query = "SELECT * FROM SanPham";
            dt.Clear();
            dt = DataProvider.LoadCSDL(query);
            dgvSanpham.DataSource = dt;
        }
        public  void enableControls(List<Control> controls)
        {
            foreach (Control control in controls)
            {
                control.Enabled = true;
            }
        }
        public void disableControls(List<Control> controls)
        {
            foreach (Control control in controls)
            {
                control.Enabled = false;
            }
        }
        public void clearText(List<Control> controls)
        {
            foreach (Control control in controls)
            {
                control.Text = "";
            }
        }
        private void bttThemmoi_Click(object sender, EventArgs e)
        {
            enableControls(new List<Control> { txtMasp, txtTensp, txtGia, txtTonkho, txtMancc , bttGhi });
            disableControls(new List<Control> { bttXoa , bttSua , bttThemmoi });
            clearText(new List<Control> { txtMasp, txtTensp, txtGia, txtTonkho ,txtMancc});
            txtMasp.Focus();
        }
        private void bttGhi_Click(object sender, EventArgs e)
        {
            string masp = txtMasp.Text.Trim();
            string tensp = txtTensp.Text.Trim();
            decimal gia = decimal.Parse(txtGia.Text.Trim());
            int tonkho = int.Parse(txtTonkho.Text.Trim());
            string mancc = txtMancc.Text.Trim();
            if (string.IsNullOrEmpty(masp) || string.IsNullOrEmpty(tensp) || string.IsNullOrEmpty(mancc) )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtGia.Text) || !decimal.TryParse(txtGia.Text ,out  gia )|| gia <0 )
            {
                MessageBox.Show("Vui lòng nhập giá hợp lệ !");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtTonkho.Text) || !int.TryParse(txtTonkho.Text, out tonkho) || tonkho < 0)
            {
                MessageBox.Show("Vui lòng nhập tồn kho hợp lệ !");
                return;
            }
            if(mancc.Length > 10)
            {
                MessageBox.Show("Mã nhà cung cấp không được vượt quá 10 ký tự !");
                return;
            } // QUY ĐỊNH SỐ LƯỢNG KÍ TỰ ĐỐI VỚI MÃ NHÀ CUNG CẤP
            string query = $"INSERT INTO SanPham (MaSP, TenSP, Gia, TonKho, MaNCC) VALUES ('{masp}', '{tensp}', {gia}, {tonkho}, '{mancc}')";
            int kq = DataProvider.ThaotacCSDL(query);
            if (kq > 0)
            {
                MessageBox.Show("Thêm môn học thành công ");
                LoadSanpham();
                disableControls(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho, bttGhi });
                clearText(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho });
            }
            else
            {
                MessageBox.Show("Lỗi ! Không thể thêm sản phẩm vì đã tồn tại  !");
            }

        }

        private void bttXoa_Click(object sender, EventArgs e)
        {
            string masp = txtMasp.Text.Trim();
            string query = $"DELETE FROM SanPham WHERE MaSP = '{masp}'";
            int kq = DataProvider.ThaotacCSDL(query);
            if(kq > 0)
            {
                MessageBox.Show("Xóa sản phẩm thành công !");
                LoadSanpham();
                disableControls(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho, bttGhi , bttSua  });
                clearText(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho });
            }
            else
            {
                MessageBox.Show("Lỗi ! Không thể xóa sản phẩm !");
            }
        }

        private void bttSua_Click(object sender, EventArgs e)
        {
            string masp = txtMasp.Text.Trim();
            string tensp = txtTensp.Text.Trim();
            decimal gia = decimal.Parse(txtGia.Text.Trim());
            int tonkho = int.Parse(txtTonkho.Text.Trim());
            string mancc = txtMancc.Text.Trim();
            string query = $"UPDATE SanPham SET TenSP = N'{tensp}', Gia = {gia}, TonKho = {tonkho}, MaNCC = N'{mancc}' WHERE MaSP = '{masp}'";
            int kq = DataProvider.ThaotacCSDL(query);
            if (kq > 0)
            {
                MessageBox.Show("Sửa sản phẩm thành công !");
                LoadSanpham();
                disableControls(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho, bttGhi, bttXoa });
                clearText(new List<Control> { txtMasp, txtTensp, txtGia, txtMancc, txtTonkho });
            }
            else
            {
                MessageBox.Show("Lỗi ! Không thể xóa sản phẩm !");
            }
        }

        private void dgvSanpham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvSanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSanpham.SelectedRows.Count > 0)
            {
                var rowselect = dgvSanpham.SelectedRows[0];
                // TRUYỀN DỮ LIỆU LÊN TEXTBOX
                txtMasp.Text = rowselect.Cells["MaSp"].Value.ToString();
                txtTensp.Text = rowselect.Cells["TenSp"].Value.ToString();
                txtGia.Text = rowselect.Cells["Gia"].Value.ToString();
                txtTonkho.Text = rowselect.Cells["TonKho"].Value.ToString();
                txtMancc.Text = rowselect.Cells["MaNCC"].Value.ToString();

                enableControls(new List<Control> { txtTensp, txtGia, txtMancc, txtTonkho, bttSua, bttXoa });
                txtMasp.Enabled = false;
            }
        }
    }
}
