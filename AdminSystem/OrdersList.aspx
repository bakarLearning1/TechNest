<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OrdersList.aspx.cs" Inherits="OrdersList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Orders List</title>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            margin: 32px;
        }

        .page-title {
            margin-bottom: 18px;
        }

        .toolbar {
            margin-bottom: 16px;
        }

        .toolbar input {
            margin-right: 8px;
        }

        .message {
            color: #b00020;
            display: block;
            margin-top: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1 class="page-title">Order Management</h1>
            <div class="toolbar">
                <asp:Label ID="lblFilter" runat="server" Text="Filter by status:" AssociatedControlID="txtFilter"></asp:Label>
                <asp:TextBox ID="txtFilter" runat="server"></asp:TextBox>
                <asp:Button ID="btnFilter" runat="server" Text="Filter" OnClick="btnFilter_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            <asp:GridView ID="grdOrders" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
                    <asp:BoundField DataField="CustomerId" HeaderText="Customer ID" />
                    <asp:BoundField DataField="ProductId" HeaderText="Product ID" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Order Date" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="OrderStatus" HeaderText="Status" />
                    <asp:CheckBoxField DataField="IsPaid" HeaderText="Paid" />
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="btnAdd" runat="server" Text="Add Order" OnClick="btnAdd_Click" />
            <asp:Button ID="btnEdit" runat="server" Text="Edit Order" OnClick="btnEdit_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Delete Order" OnClick="btnDelete_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="message"></asp:Label>
        </div>
    </form>
</body>
</html>
