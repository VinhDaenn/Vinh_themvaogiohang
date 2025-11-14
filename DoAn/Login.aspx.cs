using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace DoAn
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Session["UserId"] = reader["Id"];
                        Session["Username"] = reader["Username"];
                        Session["Name"] = reader["Name"];
                        Session["IsAdmin"] = reader["IsAdmin"];  

                        if (Convert.ToBoolean(Session["IsAdmin"]))
                        {
                            Response.Redirect("Admin.aspx"); 
                        }
                        else
                        {
                            Response.Redirect("TrangChu.aspx"); 
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Tài khoản hoặc mật khẩu sai.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }
    }
}
