using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace DoAn
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserInfo();
            }
        }

        private void LoadUserInfo()
        {
            string username = Session["Username"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT Name, Phone, Address FROM Users WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblUsername.Text = username;
                        txtName.Text = reader["Name"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();
                        txtAddress.Text = reader["Address"].ToString();
                    }
                }
            }
        }

        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            lblInfo.Text = string.Empty;
            lblError.Text = string.Empty;

            string username = Session["Username"].ToString();
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE Users SET Name = @Name, Phone = @phone, Address = @address WHERE Username = @username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@username", username);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        lblInfo.Text = "Cập nhật thông tin thành công.";
                    else
                        lblError.Text = "Có lỗi xảy ra khi cập nhật.";
                }
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            lblInfo.Text = string.Empty;
            lblError.Text = string.Empty;

            string username = Session["Username"].ToString();
            string oldPassword = txtOldPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username AND Password = @oldPassword";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", username);
                    checkCmd.Parameters.AddWithValue("@oldPassword", oldPassword);

                    int count = (int)checkCmd.ExecuteScalar();
                    if (count == 0)
                    {
                        lblError.Text = "Mật khẩu hiện tại không đúng.";
                        return;
                    }
                }

                string updateQuery = "UPDATE Users SET Password = @newPassword WHERE Username = @username";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCmd.Parameters.AddWithValue("@username", username);

                    int rows = updateCmd.ExecuteNonQuery();
                    if (rows > 0)
                        lblInfo.Text = "Đổi mật khẩu thành công.";
                    else
                        lblError.Text = "Có lỗi xảy ra khi đổi mật khẩu.";
                }
            }
        }
    }
}
