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
    public partial class Hoadonfrm : Form
    {
        SqlConnection conn;
        DataTable dtCTHD = new DataTable();
        bool isThemHD = false;


        public Hoadonfrm()
        {
            InitializeComponent();
            conn = new SqlConnection(
               @"Data Source=MSI\Tung;Initial Catalog=QLBanHang;Integrated Security=True");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Hoadonfrm_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
            LoadSanPham();
            LoadHoaDon();
            TaoBangCTHD();
            SetControl(false);
        }
        // ===================== HÀM SETCONTROL ======================
        void SetControl(bool edit)
        {
            txtMaHD.Enabled = edit;
            cbKhachHang.Enabled = edit;
            dtNgayLap.Enabled = edit;

            cbSanPham.Enabled = edit;
            txtDonGia.Enabled = false;
            numSoLuong.Enabled = edit;
            txtThanhTien.Enabled = false;

            btnThemSP.Enabled = edit;
            btnXoaSP.Enabled = edit;

            btnLuuHD.Enabled = edit;
            btnSuaHD.Enabled = !edit;
            btnXoaHD.Enabled = !edit;
            btnThemHD.Enabled = !edit;
        }

        // ===================== LOAD COMBOBOX ======================
        void LoadKhachHang()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cbKhachHang.DataSource = dt;
            cbKhachHang.DisplayMember = "HoTen";
            cbKhachHang.ValueMember = "MaKH";
        }

        void LoadSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SanPham", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cbSanPham.DataSource = dt;
            cbSanPham.DisplayMember = "TenSP";
            cbSanPham.ValueMember = "MaSP";
        }

        // ===================== DANH SÁCH HÓA ĐƠN ======================
        void LoadHoaDon()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM HoaDon", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCTHD.DataSource = dt;
        }

        // ===================== TẠO BẢNG CHI TIẾT HÓA ĐƠN ======================
        void TaoBangCTHD()
        {
            dtCTHD.Columns.Add("MaSP");
            dtCTHD.Columns.Add("TenSP");
            dtCTHD.Columns.Add("DonGia", typeof(decimal));
            dtCTHD.Columns.Add("SoLuong", typeof(int));
            dtCTHD.Columns.Add("ThanhTien", typeof(decimal));

            dgvCTHD.DataSource = dtCTHD;
        }

        private void cbSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbSanPham.SelectedIndex < 0) return;

            DataRowView row = cbSanPham.SelectedItem as DataRowView;

            decimal gia = Convert.ToDecimal(row["Gia"]);
            txtDonGia.Text = gia.ToString("0.##");

            TinhThanhTien();
        }
        void TinhThanhTien()
        {
            if (txtDonGia.Text != "")
            {
                decimal donGia = decimal.Parse(txtDonGia.Text);
                int sl = (int)numSoLuong.Value;
                txtThanhTien.Text = (donGia * sl).ToString();
            }
        }

        private void numSoLuong_ValueChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            dtCTHD.Rows.Add(
                cbSanPham.SelectedValue.ToString(),
                cbSanPham.Text,
                decimal.Parse(txtDonGia.Text),
                (int)numSoLuong.Value,
                decimal.Parse(txtThanhTien.Text)
            );
            TinhTongTien();
        }
        void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtCTHD.Rows)
                tong += (decimal)r["ThanhTien"];
            txtTongTien.Text = tong.ToString();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvCTHD.CurrentRow != null)
            {
                dgvCTHD.Rows.Remove(dgvCTHD.CurrentRow);
                TinhTongTien();
            }
        }

        private void btnThemHD_Click(object sender, EventArgs e)
        {
            isThemHD = true;
            SetControl(true);

            txtMaHD.Clear();
            txtTongTien.Clear();
            dtCTHD.Rows.Clear();
        }

        private void btnLuuHD_Click(object sender, EventArgs e)
        {
            if (isThemHD)
            {
                // Thêm hóa đơn
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO HoaDon VALUES(@MaHD,@MaKH,@Ngay,@Tong)", conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                cmd.Parameters.AddWithValue("@MaKH", cbKhachHang.SelectedValue);
                cmd.Parameters.AddWithValue("@Ngay", dtNgayLap.Value);
                cmd.Parameters.AddWithValue("@Tong", decimal.Parse(txtTongTien.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                // Thêm chi tiết
                foreach (DataRow r in dtCTHD.Rows)
                {
                    SqlCommand cmdCT = new SqlCommand(
                        @"INSERT INTO ChiTietHoaDon(MaHD,MaSP,SoLuong,DonGia)
                          VALUES(@MaHD,@MaSP,@SL,@DG)", conn);

                    cmdCT.Parameters.AddWithValue("@MaHD", txtMaHD.Text);
                    cmdCT.Parameters.AddWithValue("@MaSP", r["MaSP"]);
                    cmdCT.Parameters.AddWithValue("@SL", r["SoLuong"]);
                    cmdCT.Parameters.AddWithValue("@DG", r["DonGia"]);

                    conn.Open();
                    cmdCT.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Thêm hóa đơn thành công!");
            }

            LoadHoaDon();
            SetControl(false);
        }

        private void btnSuaHD_Click(object sender, EventArgs e)
        {
            isThemHD = false;
            SetControl(true);
            txtMaHD.Enabled = false; // khóa sửa mã
        }

        private void btnXoaHD_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Bạn có chắc muốn xoá hoá đơn?", "Xác nhận",
        MessageBoxButtons.YesNo) == DialogResult.No) return;

            conn.Open();

            // Xoá bảng chi tiết
            SqlCommand cmdCT = new SqlCommand(
                "DELETE FROM ChiTietHoaDon WHERE MaHD = @ma", conn);
            cmdCT.Parameters.AddWithValue("@ma", txtMaHD.Text);
            cmdCT.ExecuteNonQuery();

            // Xoá bảng hoá đơn
            SqlCommand cmdHD = new SqlCommand(
                "DELETE FROM HoaDon WHERE MaHD = @ma", conn);
            cmdHD.Parameters.AddWithValue("@ma", txtMaHD.Text);
            cmdHD.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Đã xoá hoá đơn thành công!");

            // Refresh UI
            LoadHoaDon();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter(
               "SELECT * FROM HoaDon WHERE MaHD LIKE '%" + txtTim.Text + "%'", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCTHD.DataSource = dt;
        }
    }
}
