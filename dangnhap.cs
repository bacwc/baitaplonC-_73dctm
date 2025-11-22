using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaplon
{
    public class dangnhap
    {
        public dangnhap() { }
        public string tendangnhap { get; set; }
        public string matkhau { get; set; }

        public string quyen { get; set; }
        public dangnhap(string taikhoan, string matkhau)
        {
            this.tendangnhap = tendangnhap;
            this.matkhau = matkhau;
            this.quyen = quyen;
        }
    }
}
