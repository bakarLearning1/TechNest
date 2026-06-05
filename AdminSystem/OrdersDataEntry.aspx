<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersDataEntry.aspx.cs" Inherits="OrdersDataEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Data Entry</title>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            margin: 32px;
        }

        .form-row {
            margin-bottom: 10px;
        }

        .form-row label {
            display: inline-block;
            width: 120px;
        }

        .message {
            color: #b00020;
            display: block;
            margin-top: 12px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Order Data Entry</h1>
            <div class="form-row">
                <asp:Label ID="lblCustomerId" runat="server" Text="Customer ID:" AssociatedControlID="txtCustomerId"></asp:Label>
                <asp:TextBox ID="txtCustomerId" runat="server"></asp:TextBox>
            </div>
            <div class="form-row">
                <asp:Label ID="lblProductId" runat="server" Text="Product ID:" AssociatedControlID="txtProductId"></asp:Label>
                <asp:TextBox ID="txtProductId" runat="server"></asp:TextBox>
            </div>
            <div class="form-row">
                <asp:Label ID="lblOrderDate" runat="server" Text="Order Date:" AssociatedControlID="txtOrderDate"></asp:Label>
                <asp:TextBox ID="txtOrderDate" runat="server"></asp:TextBox>
            </div>
            <div class="form-row">
                <asp:Label ID="lblQuantity" runat="server" Text="Quantity:" AssociatedControlID="txtQuantity"></asp:Label>
                <asp:TextBox ID="txtQuantity" runat="server"></asp:TextBox>
            </div>
            <div class="form-row">
                <asp:Label ID="lblOrderStatus" runat="server" Text="Status:" AssociatedControlID="ddlOrderStatus"></asp:Label>
                <asp:DropDownList ID="ddlOrderStatus" runat="server">
                    <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                    <asp:ListItem Text="Processing" Value="Processing"></asp:ListItem>
                    <asp:ListItem Text="Dispatched" Value="Dispatched"></asp:ListItem>
                    <asp:ListItem Text="Cancelled" Value="Cancelled"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-row">
                <asp:CheckBox ID="chkIsPaid" runat="server" Text="Paid" />
            </div>
            <asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="message"></asp:Label>
        </div>
    </form>
</body>
</html>
