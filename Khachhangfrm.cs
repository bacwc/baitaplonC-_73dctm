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
    public partial class Khachhangfrm : Form
    {
        DataTable dtKH = new DataTable();

        public Khachhangfrm()
        {
            InitializeComponent();
        }

        private void bttThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bttHienthitatca_Click(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void LoadKhachHang()
        {
            string query = "SELECT * FROM KhachHang";
            dtKH.Clear();
            dtKH = DataProvider.LoadCSDL(query);
            dgvKhachHang.DataSource = dtKH;
        }

        public void enableControls(List<Control> controls)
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
            enableControls(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT, bttGhi });
            disableControls(new List<Control> { bttXoa, bttSua, bttThemmoi });
            clearText(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT });
            txtMaKH.Focus();
        }

        private void bttGhi_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string sdt = txtSDT.Text.Trim();

            // Validation
            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã khách hàng và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maKH.Length > 10)
            {
                MessageBox.Show("Mã khách hàng không được vượt quá 10 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(sdt) && !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"INSERT INTO KhachHang (MaKH, HoTen, DiaChi, SDT) VALUES ('{maKH}', N'{hoTen}', N'{diaChi}', '{sdt}')";
            int kq = DataProvider.ThaotacCSDL(query);

            if (kq > 0)
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHang();
                disableControls(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT, bttGhi });
                enableControls(new List<Control> { bttThemmoi });
                clearText(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT });
            }
            else
            {
                MessageBox.Show("Lỗi! Không thể thêm khách hàng (Mã đã tồn tại)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bttXoa_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();

            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = $"DELETE FROM KhachHang WHERE MaKH = '{maKH}'";
                int kq = DataProvider.ThaotacCSDL(query);

                if (kq > 0)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHang();
                    disableControls(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT, bttGhi, bttSua, bttXoa });
                    clearText(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT });
                }
                else
                {
                    MessageBox.Show("Lỗi! Không thể xóa khách hàng (Có thể đang có hóa đơn liên kết)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void bttSua_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string sdt = txtSDT.Text.Trim();

            if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(sdt) && !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"UPDATE KhachHang SET HoTen = N'{hoTen}', DiaChi = N'{diaChi}', SDT = '{sdt}' WHERE MaKH = '{maKH}'";
            int kq = DataProvider.ThaotacCSDL(query);

            if (kq > 0)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHang();
                disableControls(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT, bttGhi, bttXoa, bttSua });
                clearText(new List<Control> { txtMaKH, txtHoTen, txtDiaChi, txtSDT });
            }
            else
            {
                MessageBox.Show("Lỗi! Không thể cập nhật khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvKhachHang.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";

                enableControls(new List<Control> { txtHoTen, txtDiaChi, txtSDT, bttSua, bttXoa });
                disableControls(new List<Control> { txtMaKH, bttGhi });
            }
        }
    }
}