<%@ Page Title="Quản lý Đơn hàng" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="admin.aspx.cs" Inherits="DoAn.admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
            font-size: 14px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
            border-radius: 8px;
            overflow: hidden;
        }

        .table th, .table td {
            padding: 12px 15px;
            text-align: left;
        }

        .table th {
            background-color: darkblue;
            color: white;
            font-weight: bold;
            border-bottom: 2px solid #00796b;
        }

        .table tr:nth-child(even) {
            background-color: #f9f9f9;
        }

        .table tr:hover {
            background-color: #e0f2f1;
            cursor: pointer;
        }

        .btn {
            background-color: dodgerblue;
            color: white;
            border: none;
            padding: 6px 12px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 13px;
            transition: background-color 0.2s ease;
        }

        .btn:hover {
            background-color: #00796b;
        }

        .modal {
            display: block;
            position: fixed;
            z-index: 1;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            overflow: auto;
            background-color: rgba(0, 0, 0, 0.4);
        }

        .modal-content {
            background-color: #fefefe;
            margin: 5% auto;
            padding: 20px;
            border: 1px solid #888;
            width: 80%;
            border-radius: 8px;
        }

        .btn-close {
            background-color: #f44336;
            color: white;
            border: none;
            padding: 10px;
            cursor: pointer;
            margin-top: 10px;
        }

        .btn-close:hover {
            background-color: #d32f2f;
        }
    </style>

    <!-- ================= DANH SÁCH ĐƠN HÀNG ================= -->
    <h2 style="margin: 20px 0;">🧾 Danh sách đơn hàng</h2>
    <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="False" CssClass="table"
        OnRowCommand="gvOrders_RowCommand" GridLines="None" BorderStyle="None" Width="100%">
        <Columns>
            <asp:BoundField DataField="OrderID" HeaderText="Mã Đơn" />
            <asp:BoundField DataField="CustomerName" HeaderText="Khách hàng" />
            <asp:BoundField DataField="Phone" HeaderText="SĐT" />
            <asp:BoundField DataField="PaymentMethod" HeaderText="Phương thức" />
            <asp:BoundField DataField="OrderDate" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:BoundField DataField="TotalAmount" HeaderText="Tổng tiền" DataFormatString="{0:N0}" />
            <asp:TemplateField HeaderText="Thanh toán">
                <ItemTemplate>
                    <%# Eval("PaymentStatus") != DBNull.Value && Convert.ToBoolean(Eval("PaymentStatus")) ? "Đã thanh toán" : "Chưa thanh toán" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="btnViewDetails" runat="server" Text="Xem chi tiết"
                        CommandName="ViewDetails" CommandArgument='<%# Eval("OrderID") %>' CssClass="btn" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <!-- ================= QUẢN LÝ SẢN PHẨM ================= -->
    <h2 style="margin: 20px 0;">📦 Quản lý sản phẩm
        <asp:HyperLink ID="hlAddProduct" runat="server" NavigateUrl="~/AddProduct.aspx">➕ Thêm sản phẩm mới</asp:HyperLink>
    </h2>
    <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="table"
        DataKeyNames="Id"
        OnRowEditing="gvProducts_RowEditing"
        OnRowUpdating="gvProducts_RowUpdating"
        OnRowCancelingEdit="gvProducts_RowCancelingEdit"
        OnRowDeleting="gvProducts_RowDeleting">
        <Columns>
            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="Name" HeaderText="Tên sản phẩm" />
            <asp:BoundField DataField="Price" HeaderText="Giá" DataFormatString="{0:N0} đ" />
            <asp:BoundField DataField="CategoryID" HeaderText="Danh mục" />

            <%-- Hiển thị mô tả --%>
            <asp:BoundField DataField="Description" HeaderText="Mô tả" />

            <%-- Hiển thị và chỉnh sửa ảnh --%>
            <asp:TemplateField HeaderText="Ảnh">
                <ItemTemplate>
                    <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Ảnh" width="60" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:FileUpload ID="fuEditImage" runat="server" />
                    <br />
                    Ảnh cũ: <img src='<%# ResolveUrl(Eval("ImageUrl").ToString()) %>' alt="Ảnh" width="60" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
    

    <!-- ================= CHI TIẾT ĐƠN HÀNG ================= -->
    <asp:Panel ID="pnlOrderDetails" runat="server" CssClass="modal" Visible="false">
        <div class="modal-content">
            <h3>Chi tiết đơn hàng</h3>
            <asp:Label ID="lblOrderID" runat="server" /><br />
            <asp:Label ID="lblCustomerName" runat="server" /><br />
            <asp:Label ID="lblPhone" runat="server" /><br />
            <asp:Label ID="lblPaymentMethod" runat="server" /><br />
            <asp:Label ID="lblOrderDate" runat="server" /><br />
            <asp:Label ID="lblTotalAmount" runat="server" /><br />
            <asp:Label ID="lblUserName" runat="server" /><br />
            <asp:Label ID="lblOrderAddress" runat="server" /><br />
            <asp:Label ID="lblUserPhone" runat="server" /><br />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" /><br />

            <h4 style="margin-top: 20px;">🛒 Sản phẩm trong đơn hàng</h4>
            <asp:GridView ID="gvOrderDetails" runat="server" AutoGenerateColumns="False" CssClass="table" GridLines="None" BorderStyle="None">
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Sản phẩm" />
                    <asp:BoundField DataField="Quantity" HeaderText="Số lượng" />
                    <asp:BoundField DataField="Price" HeaderText="Giá (đ)" DataFormatString="{0:N0}" />
                    <asp:BoundField DataField="TotalPrice" HeaderText="Thành tiền (đ)" DataFormatString="{0:N0}" />
                </Columns>
            </asp:GridView>

            <asp:Button ID="btnConfirmPayment" runat="server" Text="Xác nhận thanh toán"
                OnClick="btnConfirmPayment_Click" CssClass="btn" Style="margin-top: 10px;" />
            <asp:Button ID="btnCloseDetails" runat="server" Text="Đóng" OnClick="CloseDetails" CssClass="btn-close" />
        </div>
    </asp:Panel>
</asp:Content>
