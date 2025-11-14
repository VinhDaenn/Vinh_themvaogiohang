using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace DoAn
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {

        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        void Session_End(object sender, EventArgs e)
        {
            // Kiểm tra nếu CartId tồn tại trong Session và User chưa đăng nhập
            if (Session["CartId"] != null && Session["UserId"] == null)
            {
                int cartId = (int)Session["CartId"];

                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Xóa các sản phẩm trong giỏ hàng
                    string deleteItemsQuery = "DELETE FROM CartItems WHERE CartId = @cartId";
                    SqlCommand deleteItemsCmd = new SqlCommand(deleteItemsQuery, conn);
                    deleteItemsCmd.Parameters.AddWithValue("@cartId", cartId);
                    deleteItemsCmd.ExecuteNonQuery();

                    // Xóa giỏ hàng
                    string deleteCartQuery = "DELETE FROM Carts WHERE Id = @cartId";
                    SqlCommand deleteCartCmd = new SqlCommand(deleteCartQuery, conn);
                    deleteCartCmd.Parameters.AddWithValue("@cartId", cartId);
                    deleteCartCmd.ExecuteNonQuery();
                }
            }
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}