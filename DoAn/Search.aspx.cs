using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAn
{
    public partial class Search : System.Web.UI.Page
    {
        private int PageSize = 8;

        private int currentPage
        {
            get { return ViewState["Page"] != null ? (int)ViewState["Page"] : 0; }
            set { ViewState["Page"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string searchTerm = Request.QueryString["q"];
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    lblKeyword.Text = searchTerm;
                    LoadProducts();
                }
                else
                {
                    lblKeyword.Text = "Không có kết quả tìm kiếm.";
                }
            }
        }

        private List<dynamic> SearchProducts(string searchTerm)
        {
            List<dynamic> products = new List<dynamic>();
            string connStr = ConfigurationManager.ConnectionStrings["PhoneStoreConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT Id, Name, ImageUrl, Price FROM Products WHERE Name LIKE @searchTerm";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        products.Add(new
                        {
                            Id = reader["Id"],  
                            Name = reader["Name"],
                            ImageUrl = reader["ImageUrl"],
                            Price = reader["Price"]
                        });
                    }
                }
            }
            return products;
        }


        private void LoadProducts()
        {
            string searchTerm = Request.QueryString["q"];
            var products = SearchProducts(searchTerm);

            var pagedSource = new PagedDataSource
            {
                DataSource = products,
                AllowPaging = true,
                PageSize = PageSize,
                CurrentPageIndex = currentPage
            };

            lnkPrev.Enabled = !pagedSource.IsFirstPage;
            lnkNext.Enabled = !pagedSource.IsLastPage;

            DataList1.DataSource = pagedSource;
            DataList1.DataBind();

            GeneratePageNumbers(pagedSource.PageCount);
        }

        private void GeneratePageNumbers(int totalPages)
        {
            List<ListItem> pages = new List<ListItem>();
            for (int i = 0; i < totalPages; i++)
            {
                pages.Add(new ListItem((i + 1).ToString(), i.ToString(), i != currentPage));
            }

            rptPages.DataSource = pages;
            rptPages.DataBind();
        }

        protected void lnkPrev_Click(object sender, EventArgs e)
        {
            currentPage--;
            LoadProducts();
        }

        protected void lnkNext_Click(object sender, EventArgs e)
        {
            currentPage++;
            LoadProducts();
        }

        protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            currentPage = int.Parse(e.CommandArgument.ToString());
            LoadProducts();
        }
    }
}
