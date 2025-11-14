using System;
using System.Configuration;
using System.Data.SqlClient;

namespace DoAn
{
    public partial class AddProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT CategoryID, CategoryName FROM Categories";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                ddlCategory.DataSource = reader;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string description = txtDescription.Text.Trim();
                decimal price;
                int categoryId = int.Parse(ddlCategory.SelectedValue);

                if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
                {
                    lblMessage.Text = "Giá không hợp lệ!";
                    return;
                }

                string imageUrl = "";
                if (fuImage.HasFile)
                {
                    string fileName = System.IO.Path.GetFileName(fuImage.FileName);

                    // Tạo thư mục con theo danh mục
                    string categoryFolder = "imgtheloai" + ddlCategory.SelectedItem.Text.Replace(" ", "");
                    string folderPath = Server.MapPath("~/Images/" + categoryFolder + "/");

                    if (!System.IO.Directory.Exists(folderPath))
                    {
                        System.IO.Directory.CreateDirectory(folderPath);
                    }

                    string savePath = folderPath + fileName;
                    fuImage.SaveAs(savePath);

                    // Lưu đường dẫn vào DB
                    imageUrl = "/Images/" + categoryFolder + "/" + fileName;
                }
                else
                {
                    lblMessage.Text = "Vui lòng chọn ảnh!";
                    return;
                }

                string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"INSERT INTO Products (Name, ImageUrl, Description, Price, CategoryID)
                                     VALUES (@Name, @ImageUrl, @Description, @Price, @CategoryID)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        //lblMessage.ForeColor = System.Drawing.Color.Green;
                        // lblMessage.Text = "✅ Thêm sản phẩm thành công!";
                        //txtName.Text = txtDescription.Text = txtPrice.Text = "";
                        Response.Redirect("~/Admin.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "❌ Thêm sản phẩm thất bại!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Lỗi hệ thống: " + ex.Message;
            }
        }
    }
}
