<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomerDataEntry.aspx.cs" Inherits="CustomerDataEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Customer Data Entry</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Customer Data Entry</h2>

            <asp:Label ID="lblCustomerName" runat="server" Text="Customer Name:"></asp:Label>
            <br />
            <asp:TextBox ID="txtCustomerName" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblCustomerEmail" runat="server" Text="Customer Email:"></asp:Label>
            <br />
            <asp:TextBox ID="txtCustomerEmail" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblCustomerPhone" runat="server" Text="Customer Phone:"></asp:Label>
            <br />
            <asp:TextBox ID="txtCustomerPhone" runat="server" Width="300px"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lblCustomerAddress" runat="server" Text="Customer Address:"></asp:Label>
            <br />
            <asp:TextBox ID="txtCustomerAddress" runat="server" Width="300px"></asp:TextBox>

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