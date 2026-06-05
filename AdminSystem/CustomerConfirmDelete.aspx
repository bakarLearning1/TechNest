<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomerConfirmDelete.aspx.cs" Inherits="CustomerConfirmDelete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Confirm Delete Customer</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Confirm Delete Customer</h2>

            <asp:Label ID="lblMessage" runat="server" Text="Are you sure you want to delete this customer?"></asp:Label>

            <br /><br />

            <asp:Button ID="btnYes" runat="server" Text="Yes" OnClick="btnYes_Click" />
            <asp:Button ID="btnNo" runat="server" Text="No" OnClick="btnNo_Click" />
        </div>
    </form>
</body>
</html>