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
    public partial class Nhacungcapfrm : Form
    {
        DataTable dtNCC = new DataTable();
        DataTable dtSanPham = new DataTable();

        public Nhacungcapfrm()
        {
            InitializeComponent();
        }

        private void bttThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bttHienthitatca_Click(object sender, EventArgs e)
        {
            LoadNhaCungCap();
        }

        private void LoadNhaCungCap()
        {
            string query = "SELECT * FROM NhaCungCap";
            dtNCC.Clear();
            dtNCC = DataProvider.LoadCSDL(query);
            dgvNhaCungCap.DataSource = dtNCC;
        }

        private void LoadSanPhamTheoNCC(string maNCC)
        {
            string query = $@"SELECT SP.MaSP, SP.TenSP, SP.Gia, SP.TonKho 
                            FROM SanPham SP 
                            WHERE SP.MaNCC = '{maNCC}'";
            dtSanPham.Clear();
            dtSanPham = DataProvider.LoadCSDL(query);
            dgvSanPhamNCC.DataSource = dtSanPham;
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
            enableControls(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi, bttGhi });
            disableControls(new List<Control> { bttXoa, bttSua, bttThemmoi });
            clearText(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi });
            txtMaNCC.Focus();
        }

        private void bttGhi_Click(object sender, EventArgs e)
        {
            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenNCC.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrEmpty(maNCC) || string.IsNullOrEmpty(tenNCC))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maNCC.Length > 10)
            {
                MessageBox.Show("Mã nhà cung cấp không được vượt quá 10 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(sdt) && !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"INSERT INTO NhaCungCap (MaNCC, TenNCC, SDT, DiaChi) VALUES ('{maNCC}', N'{tenNCC}', '{sdt}', N'{diaChi}')";
            int kq = DataProvider.ThaotacCSDL(query);

            if (kq > 0)
            {
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhaCungCap();
                disableControls(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi, bttGhi });
                enableControls(new List<Control> { bttThemmoi });
                clearText(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi });
            }
            else
            {
                MessageBox.Show("Lỗi! Không thể thêm nhà cung cấp (Mã đã tồn tại)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bttXoa_Click(object sender, EventArgs e)
        {
            string maNCC = txtMaNCC.Text.Trim();

            if (string.IsNullOrEmpty(maNCC))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = $"DELETE FROM NhaCungCap WHERE MaNCC = '{maNCC}'";
                int kq = DataProvider.ThaotacCSDL(query);

                if (kq > 0)
                {
                    MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhaCungCap();
                    disableControls(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi, bttGhi, bttSua, bttXoa });
                    clearText(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi });
                    dgvSanPhamNCC.DataSource = null;
                }
                else
                {
                    MessageBox.Show("Lỗi! Không thể xóa nhà cung cấp (Có thể đang có sản phẩm liên kết)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void bttSua_Click(object sender, EventArgs e)
        {
            string maNCC = txtMaNCC.Text.Trim();
            string tenNCC = txtTenNCC.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrEmpty(maNCC) || string.IsNullOrEmpty(tenNCC))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(sdt) && !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"UPDATE NhaCungCap SET TenNCC = N'{tenNCC}', SDT = '{sdt}', DiaChi = N'{diaChi}' WHERE MaNCC = '{maNCC}'";
            int kq = DataProvider.ThaotacCSDL(query);

            if (kq > 0)
            {
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhaCungCap();
                disableControls(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi, bttGhi, bttXoa, bttSua });
                clearText(new List<Control> { txtMaNCC, txtTenNCC, txtSDT, txtDiaChi });
            }
            else
            {
                MessageBox.Show("Lỗi! Không thể cập nhật nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNhaCungCap.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];

                txtMaNCC.Text = row.Cells["MaNCC"].Value?.ToString() ?? "";
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["SDT"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

                LoadSanPhamTheoNCC(txtMaNCC.Text);

                enableControls(new List<Control> { txtTenNCC, txtSDT, txtDiaChi, bttSua, bttXoa });
                disableControls(new List<Control> { txtMaNCC, bttGhi });
            }
        }

        private void bttXuatBaoCao_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    NCC.MaNCC,
                    NCC.TenNCC,
                    NCC.SDT,
                    NCC.DiaChi,
                    COUNT(SP.MaSP) AS SoLuongSanPham,
                    SUM(SP.TonKho) AS TongTonKho,
                    SUM(SP.Gia * SP.TonKho) AS TongGiaTriKho
                FROM NhaCungCap NCC
                LEFT JOIN SanPham SP ON NCC.MaNCC = SP.MaNCC
                GROUP BY NCC.MaNCC, NCC.TenNCC, NCC.SDT, NCC.DiaChi
                ORDER BY TongGiaTriKho DESC";

            DataTable dtBaoCao = DataProvider.LoadCSDL(query);

            if (dtBaoCao.Rows.Count > 0)
            {
                Form frmBaoCao = new Form();
                frmBaoCao.Text = "BÁO CÁO NHẬP HÀNG";
                frmBaoCao.Size = new Size(1000, 600);
                frmBaoCao.StartPosition = FormStartPosition.CenterScreen;

                DataGridView dgvBaoCao = new DataGridView();
                dgvBaoCao.Dock = DockStyle.Fill;
                dgvBaoCao.DataSource = dtBaoCao;
                dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvBaoCao.ReadOnly = true;

                if (dgvBaoCao.Columns.Contains("TongGiaTriKho"))
                {
                    dgvBaoCao.Columns["TongGiaTriKho"].DefaultCellStyle.Format = "N0";
                }

                Label lblTitle = new Label();
                lblTitle.Text = "BÁO CÁO NHẬP HÀNG THEO NHÀ CUNG CẤP";
                lblTitle.Font = new Font("Times New Roman", 16, FontStyle.Bold);
                lblTitle.ForeColor = Color.Blue;
                lblTitle.TextAlign = ContentAlignment.MiddleCenter;
                lblTitle.Dock = DockStyle.Top;
                lblTitle.Height = 50;

                Button btnDong = new Button();
                btnDong.Text = "ĐÓNG";
                btnDong.Size = new Size(120, 40);
                btnDong.Dock = DockStyle.Bottom;
                btnDong.Click += (s, ev) => frmBaoCao.Close();

                frmBaoCao.Controls.Add(dgvBaoCao);
                frmBaoCao.Controls.Add(lblTitle);
                frmBaoCao.Controls.Add(btnDong);

                frmBaoCao.ShowDialog();
            }
            else
            {
                MessageBox.Show("Không có dữ liệu để xuất báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}