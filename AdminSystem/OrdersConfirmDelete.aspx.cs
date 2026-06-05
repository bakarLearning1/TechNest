using System;
using System.Web.UI;

public partial class OrdersConfirmDelete : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblOrderId.Text = "1";
            lblOrderStatus.Text = "Processing";
        }
    }

    protected void btnYes_Click(object sender, EventArgs e)
    {
        lblError.Text = "Delete confirmed. Database delete will be added when the shared database is ready.";
    }

    protected void btnNo_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersList.aspx");
    }
}
