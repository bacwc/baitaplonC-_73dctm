using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitaplon
{
    public class DataProvider
    {
        const string constr = @"Data Source=DESKTOP-A3A9FCP\BAC02;Initial Catalog=banhang;Integrated Security=True";
        private static SqlConnection conn;
        public static List<dangnhap> dangnhaps = new List<dangnhap>();

        public static void OpenConnection()
        {
            conn = new SqlConnection(constr);
            conn.Open();
        }
        public static void CloseConnection()
        {
            conn.Close();
        }
        public static void getDangnhap()
        {
            try
            {
                dangnhaps.Clear();
                OpenConnection();
                string query = "SELECT * FROM TaiKhoan";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dangnhap dn = new dangnhap();
                    dn.tendangnhap = reader["TenDangNhap"].ToString();
                    dn.matkhau = reader["matkhau"].ToString();
                    dn.quyen = reader["quyen"].ToString();
                    dangnhaps.Add(dn);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
        }
        public static DataTable LoadCSDL(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnection();
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }
        public static int ThaotacCSDL(string query)
        {
            int kq = 0;
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                kq = cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
            return kq;
        }

        public static bool ktradangnhap(string tendangnhap, string matkhau, out string quyen)
        {
            quyen = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(constr))
                {
                    connection.Open();
                    string query = "SELECT quyen FROM TaiKhoan WHERE TenDangNhap = @tendangnhap AND matkhau = @matkhau";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@tendangnhap", tendangnhap);
                        command.Parameters.AddWithValue("@matkhau", matkhau);
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            quyen = result.ToString();
                            return true;
                        }
                        else
                        {
                            quyen = "";
                            return false;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
                quyen = "";
                return false;
            }
        }
    }
}
