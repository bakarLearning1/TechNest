<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersViewer.aspx.cs" Inherits="OrdersViewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Viewer</title>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            margin: 32px;
        }

        .detail-row {
            margin-bottom: 10px;
        }

        .detail-label {
            display: inline-block;
            font-weight: bold;
            width: 120px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Order Details</h1>
            <div class="detail-row">
                <span class="detail-label">Order ID:</span>
                <asp:Label ID="lblOrderId" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Customer ID:</span>
                <asp:Label ID="lblCustomerId" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Product ID:</span>
                <asp:Label ID="lblProductId" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Order Date:</span>
                <asp:Label ID="lblOrderDate" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Quantity:</span>
                <asp:Label ID="lblQuantity" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Status:</span>
                <asp:Label ID="lblOrderStatus" runat="server"></asp:Label>
            </div>
            <div class="detail-row">
                <span class="detail-label">Paid:</span>
                <asp:Label ID="lblIsPaid" runat="server"></asp:Label>
            </div>
            <asp:Button ID="btnBack" runat="server" Text="Back to List" OnClick="btnBack_Click" />
        </div>
    </form>
</body>
</html>
