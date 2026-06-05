<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersConfirmDelete.aspx.cs" Inherits="OrdersConfirmDelete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Confirm Delete Order</title>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            margin: 32px;
        }

        .warning {
            color: #b00020;
            font-weight: bold;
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
            <h1>Confirm Delete Order</h1>
            <p class="warning">Are you sure you want to delete this order?</p>
            <p>
                Order ID:
                <asp:Label ID="lblOrderId" runat="server"></asp:Label>
            </p>
            <p>
                Status:
                <asp:Label ID="lblOrderStatus" runat="server"></asp:Label>
            </p>
            <asp:Button ID="btnYes" runat="server" Text="Yes, Delete" OnClick="btnYes_Click" />
            <asp:Button ID="btnNo" runat="server" Text="No, Go Back" OnClick="btnNo_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="message"></asp:Label>
        </div>
    </form>
</body>
</html>
