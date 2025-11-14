<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="DoAn.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .login-container {
            max-width: 400px;
            margin: 50px auto;
            background: #fff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

            .login-container h2 {
                text-align: center;
                margin-bottom: 20px;
            }

            .login-container input[type="text"],
            .login-container input[type="password"] {
                width: 100%;
                padding: 10px;
                margin: 10px 0 20px;
                border: 1px solid #ccc;
                border-radius: 5px;
            }

            .login-container input[type="submit"] {
                width: 100%;
                background: dodgerblue;
                color: #fff;
                padding: 10px;
                border: none;
                border-radius: 5px;
                font-weight: bold;
                cursor: pointer;
            }

                .login-container input[type="submit"]:hover {
                    background: #00796b;
                }

        .register-link {
            display: block;
            text-align: center;
            margin-top: 15px;
        }

        .error {
            color: red;
            text-align: center;
        }
    </style>

    <asp:Panel runat="server" DefaultButton="btnLogin" CssClass="login-container">
        <h2>Đăng nhập</h2>
        <asp:Label ID="lblError" runat="server" CssClass="error" />

        <asp:TextBox ID="txtUsername" runat="server" Placeholder="Tên đăng nhập" />
        <asp:TextBox ID="txtPassword" runat="server" Placeholder="Mật khẩu" TextMode="Password" />
        <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" OnClick="btnLogin_Click" />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

        <asp:HyperLink ID="hlRegister" runat="server" NavigateUrl="Register.aspx" CssClass="register-link">
        Chưa có tài khoản? Đăng ký ngay
        </asp:HyperLink>
    </asp:Panel>

</asp:Content>


