using System;
using System.Web.UI;

public partial class OrdersDataEntry : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtOrderDate.Text = DateTime.Now.Date.ToShortDateString();
        }
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        clsOrder order = new clsOrder();

        string error = order.Valid(
            txtCustomerId.Text,
            txtProductId.Text,
            txtOrderDate.Text,
            txtQuantity.Text,
            ddlOrderStatus.SelectedValue);

        if (error == "")
        {
            lblError.Text = "Order details are valid. Database save will be added when the shared database is ready.";
        }
        else
        {
            lblError.Text = error;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersList.aspx");
    }
}
