<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TeamMainMenu.aspx.cs" Inherits="TeamMainMenu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TechNest Main Menu</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>TechNest Team Main Menu</h2>

            <asp:Label ID="lblWelcome" runat="server" Text=""></asp:Label>

            <br /><br />

            <asp:Button ID="btnProducts" runat="server" Text="Product Management" OnClick="btnProducts_Click" />

            <br /><br />

            <asp:Button ID="btnCustomers" runat="server" Text="Customer Management" OnClick="btnCustomers_Click" />

            <br /><br />

            <asp:Button ID="btnOrders" runat="server" Text="Order Management" OnClick="btnOrders_Click" />

            <br /><br />

            <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" />
        </div>
    </form>
</body>
</html>