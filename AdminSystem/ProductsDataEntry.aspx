<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductsDataEntry.aspx.cs" Inherits="ProductsDataEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product Data Entry</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Product Data Entry</h2>

            <asp:Label ID="lblProductName" runat="server" Text="Product Name:"></asp:Label>
            <br />
            <asp:TextBox ID="txtProductName" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblProductDescription" runat="server" Text="Product Description:"></asp:Label>
            <br />
            <asp:TextBox ID="txtProductDescription" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblProductPrice" runat="server" Text="Product Price:"></asp:Label>
            <br />
            <asp:TextBox ID="txtProductPrice" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblProductStock" runat="server" Text="Product Stock:"></asp:Label>
            <br />
            <asp:TextBox ID="txtProductStock" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblDateAdded" runat="server" Text="Date Added:"></asp:Label>
            <br />
            <asp:TextBox ID="txtDateAdded" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />

            <br /><br />

            <asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />

            <br /><br />

            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>