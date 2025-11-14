<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="DoAn.AddProduct" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thêm sản phẩm mới</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="max-width:600px;margin:auto;padding:20px;border:1px solid #ddd;border-radius:8px;">
            <h2 style="color:purple;">➕ Thêm sản phẩm mới</h2>

            <asp:Label ID="lblName" runat="server" Text="Tên sản phẩm:" AssociatedControlID="txtName" />
            <asp:TextBox ID="txtName" runat="server" Width="100%" /><br /><br />

            <asp:Label ID="lblImage" runat="server" Text="Ảnh sản phẩm:" AssociatedControlID="fuImage" />
            <asp:FileUpload ID="fuImage" runat="server" /><br /><br />

            <asp:Label ID="lblDesc" runat="server" Text="Mô tả:" AssociatedControlID="txtDescription" />
            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Width="100%" /><br /><br />

            <asp:Label ID="lblPrice" runat="server" Text="Giá:" AssociatedControlID="txtPrice" />
            <asp:TextBox ID="txtPrice" runat="server" Width="100%" /><br /><br />

            <asp:Label ID="lblCat" runat="server" Text="Danh mục:" AssociatedControlID="ddlCategory" />
            <asp:DropDownList ID="ddlCategory" runat="server" Width="100%"></asp:DropDownList><br /><br />

            <asp:Button ID="btnAdd" runat="server" Text="Thêm sản phẩm" OnClick="btnAdd_Click" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        </div>
    </form>
</body>
</html>
