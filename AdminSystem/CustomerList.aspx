<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomerList.aspx.cs" Inherits="CustomerList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Customer Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Customer Management</h2>

            <asp:ListBox ID="lstCustomers" runat="server" Height="220px" Width="550px"></asp:ListBox>

            <br /><br />

            <asp:Label ID="lblFilter" runat="server" Text="Enter customer name:"></asp:Label>
            <br />
            <asp:TextBox ID="txtFilter" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnApply" runat="server" Text="Apply Filter" OnClick="btnApply_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear Filter" OnClick="btnClear_Click" />

            <br /><br />

            <asp:Button ID="btnAdd" runat="server" Text="Add Customer" OnClick="btnAdd_Click" />
            <asp:Button ID="btnEdit" runat="server" Text="Edit Customer" OnClick="btnEdit_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Delete Customer" OnClick="btnDelete_Click" />

            <br /><br />

            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>