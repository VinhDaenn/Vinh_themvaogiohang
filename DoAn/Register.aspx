<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="DoAn.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .register-container {
            max-width: 500px;
            margin: 50px auto;
            background: #fff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

        .register-container h2 {
            text-align: center;
            margin-bottom: 20px;
        }

        .register-container input[type="text"],
        .register-container input[type="password"],
        .register-container input[type="email"] {
            width: 100%;
            padding: 10px;
            margin: 10px 0 20px;
            border: 1px solid #ccc;
            border-radius: 5px;
        }

        .register-container input[type="submit"] {
            width: 100%;
            background: #009688;
            color: #fff;
            padding: 10px;
            border: none;
            border-radius: 5px;
            font-weight: bold;
            cursor: pointer;
        }

        .register-container input[type="submit"]:hover {
            background: #00796b;
        }

        .error {
            color: red;
            text-align: center;
        }

        .success {
            color: green;
            text-align: center;
        }

        .register-link {
            display: block;
            text-align: center;
        }
    </style>

    <div class="register-container">
        <h2>Đăng ký tài khoản</h2>
        <asp:Label ID="lblMessage" runat="server" CssClass="error" />

        <asp:Panel ID="pnlRegister" runat="server" DefaultButton="btnRegister">
            <asp:TextBox ID="txtUsername" runat="server" Placeholder="Tên đăng nhập" />
            <asp:TextBox ID="txtPassword" runat="server" Placeholder="Mật khẩu" TextMode="Password" />
            <asp:TextBox ID="txtName" runat="server" Placeholder="Họ và tên" />
            <asp:TextBox ID="txtAddress" runat="server" Placeholder="Địa chỉ" />
            <asp:TextBox ID="txtPhone" runat="server" Placeholder="Số điện thoại" />
            <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email" TextMode="Email" />
            <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" OnClick="btnRegister_Click" />
        </asp:Panel>

        <asp:HyperLink ID="hlLogin" runat="server" NavigateUrl="Login.aspx" CssClass="login-link">
        Đã có tài khoản? Đăng nhập ngay
        </asp:HyperLink>
    </div>

</asp:Content>
