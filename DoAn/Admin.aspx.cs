using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace DoAn
{
    public partial class admin : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/login.aspx");
            }

            if (!IsPostBack)
            {
                LoadOrders();
                LoadProducts();   // Load danh sách sản phẩm
            }
        }

        // ===========================
        // QUẢN LÝ ĐƠN HÀNG
        // ===========================
        private void LoadOrders()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Orders ORDER BY OrderDate DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvOrders.DataSource = dt;
                gvOrders.DataBind();
            }
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                int orderId = Convert.ToInt32(e.CommandArgument);

                ShowOrderDetails(orderId);

                btnConfirmPayment.CommandArgument = orderId.ToString();

                pnlOrderDetails.Visible = true;
            }
        }

        private void ShowOrderDetails(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"
                SELECT 
                    o.OrderID, 
                    o.CustomerName, 
                    o.Phone AS OrderPhone, 
                    o.PaymentMethod, 
                    o.OrderDate, 
                    o.TotalAmount, 
                    o.Address AS OrderAddress,
                    u.Name AS UserName, 
                    u.Phone AS UserPhone,
                    o.CartId
                FROM Orders o
                LEFT JOIN Users u ON o.UserId = u.Id
                WHERE o.OrderID = @OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                SqlDataReader reader = cmd.ExecuteReader();

                int cartId = -1;

                if (reader.Read())
                {
                    lblOrderID.Text = "Mã đơn hàng: " + reader["OrderID"].ToString();
                    lblCustomerName.Text = reader["CustomerName"] != DBNull.Value ? "Tên khách hàng: " + reader["CustomerName"].ToString() : "Tên khách hàng: Không có dữ liệu";
                    lblPhone.Text = reader["OrderPhone"] != DBNull.Value ? "Số điện thoại: " + reader["OrderPhone"].ToString() : "Số điện thoại: Không có dữ liệu";
                    lblPaymentMethod.Text = reader["PaymentMethod"] != DBNull.Value ? "Phương thức thanh toán: " + reader["PaymentMethod"].ToString() : "Phương thức thanh toán: Không có dữ liệu";
                    lblOrderDate.Text = reader["OrderDate"] != DBNull.Value ? "Ngày đặt: " + Convert.ToDateTime(reader["OrderDate"]).ToString("dd/MM/yyyy") : "Ngày đặt: Không có dữ liệu";
                    lblTotalAmount.Text = reader["TotalAmount"] != DBNull.Value ? "Tổng tiền: " + Convert.ToDecimal(reader["TotalAmount"]).ToString("N0") + " đ" : "Tổng tiền: Không có dữ liệu";

                    lblUserName.Text = reader["UserName"] != DBNull.Value ? "Tên người dùng: " + reader["UserName"].ToString() : "Tên người dùng: Không có dữ liệu";
                    lblOrderAddress.Text = reader["OrderAddress"] != DBNull.Value ? "Địa chỉ: " + reader["OrderAddress"].ToString() : "Địa chỉ: Không có dữ liệu";
                    lblUserPhone.Text = reader["UserPhone"] != DBNull.Value ? "Số điện thoại người dùng: " + reader["UserPhone"].ToString() : "Số điện thoại người dùng: Không có dữ liệu";

                    if (reader["CartId"] != DBNull.Value)
                    {
                        cartId = Convert.ToInt32(reader["CartId"]);
                    }
                }

                reader.Close();

                if (cartId == -1)
                {
                    lblMessage.Text = "Không tìm thấy giỏ hàng cho đơn hàng này.";
                    gvOrderDetails.DataSource = null;
                    gvOrderDetails.DataBind();
                    return;
                }

                string productQuery = @"
                SELECT 
                    p.Name, 
                    ci.Quantity, 
                    p.Price, 
                    (ci.Quantity * p.Price) AS TotalPrice
                FROM CartItems ci
                JOIN Products p ON ci.ProductId = p.Id
                WHERE ci.CartId = @CartId";

                SqlDataAdapter da = new SqlDataAdapter(productQuery, conn);
                da.SelectCommand.Parameters.AddWithValue("@CartId", cartId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvOrderDetails.DataSource = dt;
                gvOrderDetails.DataBind();
            }

            pnlOrderDetails.Visible = true;
        }

        protected void CloseDetails(object sender, EventArgs e)
        {
            pnlOrderDetails.Visible = false;
        }

        protected void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(btnConfirmPayment.CommandArgument))
            {
                int orderId;
                bool isNumber = int.TryParse(btnConfirmPayment.CommandArgument, out orderId);

                if (isNumber)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        string updateQuery = "UPDATE Orders SET PaymentStatus = 1 WHERE OrderID = @OrderID";
                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        cmd.ExecuteNonQuery();
                    }

                    LoadOrders();
                    pnlOrderDetails.Visible = false;
                }
                else
                {
                    Response.Write("<script>alert('Không thể xác nhận thanh toán. Mã đơn hàng không hợp lệ.');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Không thể xác nhận thanh toán. Mã đơn hàng bị thiếu.');</script>");
            }
        }

        // ===========================
        // QUẢN LÝ SẢN PHẨM
        // ===========================
        private void LoadProducts()
        {
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT Id, Name, Price, CategoryID, Description, ImageUrl FROM Products";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                gvProducts.DataSource = reader;
                gvProducts.DataBind();
            }
        }


        protected void gvProducts_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvProducts.EditIndex = e.NewEditIndex;
            LoadProducts();
        }

        protected void gvProducts_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvProducts.EditIndex = -1;
            LoadProducts();
        }

        protected void gvProducts_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);

            string name = (gvProducts.Rows[e.RowIndex].Cells[1].Controls[0] as TextBox).Text;
            string priceText = (gvProducts.Rows[e.RowIndex].Cells[2].Controls[0] as TextBox).Text;
            decimal price = decimal.Parse(priceText);
            int categoryId = int.Parse((gvProducts.Rows[e.RowIndex].Cells[3].Controls[0] as TextBox).Text);
            string description = (gvProducts.Rows[e.RowIndex].Cells[4].Controls[0] as TextBox).Text;

            FileUpload fuEditImage = (FileUpload)gvProducts.Rows[e.RowIndex].FindControl("fuEditImage");

            string imageUrl = "";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string getOldImageQuery = "SELECT ImageUrl FROM Products WHERE Id=@Id";
                SqlCommand getCmd = new SqlCommand(getOldImageQuery, conn);
                getCmd.Parameters.AddWithValue("@Id", id);
                object oldImage = getCmd.ExecuteScalar();
                if (oldImage != DBNull.Value)
                    imageUrl = oldImage.ToString();

                if (fuEditImage != null && fuEditImage.HasFile)
                {
                    string fileName = System.IO.Path.GetFileName(fuEditImage.FileName);
                    string savePath = Server.MapPath("~/Images/") + fileName;
                    fuEditImage.SaveAs(savePath);

                    imageUrl = "~/Images/" + fileName;
                }

                string query = "UPDATE Products SET Name=@Name, Price=@Price, CategoryID=@CategoryID, Description=@Description, ImageUrl=@ImageUrl WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }

            gvProducts.EditIndex = -1;
            LoadProducts();
        }

        protected void gvProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvProducts.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM Products WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            LoadProducts();
        }
    }
}
