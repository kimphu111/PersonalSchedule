using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace ScheduleApp
{
    public class DbHelpers
    {
        // Thay đổi thông tin bên dưới cho đúng với máy của bạn
        private static string server = "localhost";
        private static string database = "ScheduleApp";
        private static string uid = "root"; // User mặc định của MySQL
        private static string password = "1234"; // Mật khẩu MySQL của bạn (nếu có)

        public static MySqlConnection GetConnection()
        {
            string connString = $"Server={server};Database={database};Uid={uid};Pwd={password};";
            return new MySqlConnection(connString);

            
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}