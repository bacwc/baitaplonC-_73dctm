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
    public partial class frmLogin : Form
    {
        
        public frmLogin()
        {
            InitializeComponent();
        }


        private void bttThoatlogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bttDangnhap_Click(object sender, EventArgs e)
        {
            string tendangnhap = txtTendangnhap.Text;
            string matkhau = txtMatkhau.Text;
            string quyen = "";
            bool kiemtra = false;
            if(DataProvider.ktradangnhap(txtTendangnhap.Text, txtMatkhau.Text, out quyen))
            {
                Menufrm f = new Menufrm(quyen);
                f.Show();
            }
            else
            {
                MessageBox.Show("Đăng nhập không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            DataProvider.getDangnhap();
        }
    }
}