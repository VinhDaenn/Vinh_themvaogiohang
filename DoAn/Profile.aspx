<%@ Page Title="Thông tin cá nhân" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="DoAn.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .profile-container {
            max-width: 600px;
            margin: 50px auto;
            background: #ffffff;
            padding: 30px 40px;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .profile-container h2 {
            text-align: center;
            margin-bottom: 30px;
            color: dodgerblue;
        }

        .profile-container label {
            font-weight: 600;
            margin-top: 10px;
            display: block;
        }

        .profile-container input[type="text"],
        .profile-container input[type="password"] {
            width: 100%;
            padding: 10px;
            margin: 8px 0 20px;
            border: 1px solid #ccc;
            border-radius: 6px;
            box-sizing: border-box;
        }

        .profile-container .profile-field {
            display: inline-block;
            width: 45%;
            vertical-align: middle;
        }

        .profile-container .profile-value {
            font-weight: normal;
            color: #555;
            display: inline-block;
            width: 50%;
            margin-left: 10px;
        }

        .profile-container input[type="submit"] {
            background: dodgerblue;
            color: #fff;
            padding: 12px;
            width: 100%;
            border: none;
            border-radius: 6px;
            font-weight: bold;
            transition: background 0.3s;
        }

        .profile-container input[type="submit"]:hover {
            background: #00796b;
        }

        .status-label {
            text-align: center;
            margin-top: 10px;
            font-weight: 600;
        }

        .success {
            color: green;
        }

        .error {
            color: red;
        }

        hr {
            margin: 30px 0;
            border: none;
            border-top: 1px solid #ddd;
        }
    </style>

    <div class="profile-container">
        <h2>Thông tin cá nhân</h2>

        <asp:Label ID="lblInfo" runat="server" CssClass="success" />
        <asp:Label ID="lblError" runat="server" CssClass="error" />

        <label>Tên đăng nhập:</label>
        <div class="profile-field">
            <asp:Label ID="lblUsername" runat="server" CssClass="profile-value" />
        </div>

        <label>Họ tên:</label>
        <asp:TextBox ID="txtName" runat="server" OnKeyDown="return preventEnter(event, 'updateInfo')" />

        <label>Số điện thoại:</label>
        <asp:TextBox ID="txtPhone" runat="server" OnKeyDown="return preventEnter(event, 'updateInfo')" />

        <label>Địa chỉ:</label>
        <asp:TextBox ID="txtAddress" runat="server" OnKeyDown="return preventEnter(event, 'updateInfo')" />

        <asp:Button ID="btnUpdateInfo" runat="server" Text="Cập nhật thông tin" OnClick="btnUpdateInfo_Click" />

        <hr />

        <label>Mật khẩu hiện tại:</label>
        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" OnKeyDown="return preventEnter(event, 'changePassword')" />

        <label>Mật khẩu mới:</label>
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" OnKeyDown="return preventEnter(event, 'changePassword')" />

        <asp:Button ID="btnChangePassword" runat="server" Text="Đổi mật khẩu" OnClick="btnChangePassword_Click" />
    </div>

    <script type="text/javascript">
        function preventEnter(event, actionType) {
            if (event.key === "Enter") {
                event.preventDefault(); 

                if (actionType === 'updateInfo') {
                    document.getElementById('<%= btnUpdateInfo.ClientID %>').click();
                } else if (actionType === 'changePassword') {
                    document.getElementById('<%= btnChangePassword.ClientID %>').click();
                }
            }
        }
    </script>
</asp:Content>
