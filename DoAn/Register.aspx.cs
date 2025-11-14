using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace DoAn
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string Name = txtName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(address) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
            {
                lblMessage.CssClass = "error"; 
                lblMessage.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.CssClass = "error"; 
                lblMessage.Text = "Email không hợp lệ.";
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                lblMessage.CssClass = "error"; 
                lblMessage.Text = "Số điện thoại không hợp lệ.";
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int userExists = (int)checkCmd.ExecuteScalar();
                    if (userExists > 0)
                    {
                        lblMessage.CssClass = "error"; 
                        lblMessage.Text = "Tên đăng nhập đã tồn tại.";
                        return;
                    }
                }

                string insertQuery = @"
                    INSERT INTO Users (Username, Password, Name, Address, Phone, Email)
                    VALUES (@Username, @Password, @Name, @Address, @Phone, @Email)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Email", email);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        lblMessage.CssClass = "success"; 
                        lblMessage.Text = "Đăng ký thành công! Bạn có thể đăng nhập.";
                    }
                    else
                    {
                        lblMessage.CssClass = "error"; 
                        lblMessage.Text = "Đăng ký thất bại. Vui lòng thử lại.";
                    }
                }
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
