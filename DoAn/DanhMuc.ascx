<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DanhMuc.ascx.cs" Inherits="DoAn.DanhMuc" %>

<head>
    <style>
        .sidebar {
            position: fixed;
            left: 0;
            top: 12.2%;
            width: 200px;  
            height: 100%; 
            background-color: #f4f4f4;  
            padding: 20px;  
/*            background-color:burlywood;*/
            box-shadow: 2px 0px 5px rgba(0, 0, 0, 0.1);  
            z-index: 1000;  
        }

        .category-list {
            list-style-type: none;
            padding: 5px;
        }

        .category-list li {
            margin-bottom: 10px;
        }

        .category-list a {
            text-decoration: none;
            color: #333;
            font-size: 16px;
            display: block; 
            padding: 5px 0; 
        }

        .category-list a:hover {
            color: #007bff;
        }
    </style>
</head>


<div class="sidebar">
    <h3>Danh mục sản phẩm</h3>
    <ul class="category-list">
        <asp:Repeater ID="rptDanhMuc" runat="server">
    <ItemTemplate>
        <div>
            <a href='TrangChu.aspx?categoryId=<%# Eval("CategoryID") %>'>
                <%# Eval("CategoryName") %>
            </a>
        </div>
    </ItemTemplate>
</asp:Repeater>

    </ul>
</div>