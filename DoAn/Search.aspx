<%@ Page Title="Tìm kiếm sản phẩm" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="DoAn.Search" %>

<%@ Register TagPrefix="uc" TagName="DanhMuc" Src="~/DanhMuc.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .product-grid {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 24px;
            max-width: 1000px;
            margin: 0 auto;
        }

        .product-item {
            width: 200px;
            padding: 15px;
            border: 1px solid #ccc;
            border-radius: 10px;
            text-align: center;
            background-color: #fff;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            transition: transform 0.3s;
        }

            .product-item:hover {
                transform: scale(1.02);
            }

            .product-item img {
                width: 100%;
                height: 200px;
                object-fit: cover;
                margin-bottom: 12px;
            }

            .product-item h3 {
                font-size: 16px;
                margin: 8px 0;
            }

        .pagination {
            display: flex;
            justify-content: center;
            gap: 10px;
            margin-top: 30px;
        }

        .page-link, .active-page {
            padding: 6px 12px;
            border: 1px solid #ccc;
            border-radius: 4px;
            color: #009688;
            cursor: pointer;
            text-decoration: none;
        }

        .active-page {
            background-color: #009688;
            color: white;
        }

        .main-content {
            display: flex;
            justify-content: center;
            padding: 20px;
        }

        .layout {
            display: flex;
            gap: 30px;
            max-width: 1200px;
            width: 100%;
            margin: 0 auto;
        }

        .sidebar {
            width: 220px;
            background-color: #f5f5f5;
            padding: 15px;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            height: fit-content;
        }

        .category-list {
            list-style: none;
            padding: 0;
            margin: 0;
        }

            .category-list li {
                margin: 10px 0;
            }

            .category-list a {
                text-decoration: none;
                color: #333;
                font-weight: 500;
            }

                .category-list a:hover {
                    color: #009688;
                }

        .product-section {
            flex: 1;
        }
    </style>

    <h2 style="text-align: center;">Các sản phẩm có từ khoá:
        <asp:Label ID="lblKeyword" runat="server" Text=""></asp:Label></h2>

    <div class="layout">
        <uc:DanhMuc ID="DanhMuc1" runat="server" />

        <div class="product-section">
            <asp:DataList ID="DataList1" runat="server" RepeatColumns="4" RepeatDirection="Horizontal" CssClass="product-grid">
                <ItemTemplate>
                    <asp:PlaceHolder runat="server" Visible='<%# Container.DataItem != null %>'>
                        <div class="product-item">
                            <a href='TrangSanPham.aspx?id=<%# Eval("Id") %>'>
                                <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("Name") %>' />
                            </a>
                            <h3><%# Eval("Name") %></h3>
                            <p><strong><%# Eval("Price", "{0:#,##0}đ") %></strong></p>
                            <a href='TrangSanPham.aspx?id=<%# Eval("Id") %>'>Xem chi tiết</a>
                        </div>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder runat="server" Visible='<%# Container.DataItem == null %>'>
                        <div class="product-item empty"></div>
                        s
                    </asp:PlaceHolder>
                </ItemTemplate>
            </asp:DataList>

            <div class="pagination">
                <asp:LinkButton ID="lnkPrev" runat="server" OnClick="lnkPrev_Click">← Trang trước</asp:LinkButton>
                <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton
                            runat="server"
                            CommandName="Page"
                            CommandArgument='<%# ((ListItem)Container.DataItem).Value %>'
                            CssClass='<%# ((ListItem)Container.DataItem).Selected ? "active-page" : "page-link" %>'
                            Text='<%# ((ListItem)Container.DataItem).Text %>' />
                    </ItemTemplate>
                </asp:Repeater>
                <asp:LinkButton ID="lnkNext" runat="server" OnClick="lnkNext_Click">Trang sau →</asp:LinkButton>
            </div>
        </div>
    </div>
</asp:Content>
