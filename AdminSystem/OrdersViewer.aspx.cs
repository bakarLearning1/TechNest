using System;
using System.Web.UI;

public partial class OrdersViewer : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DisplayOrder(GetSampleOrder());
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersList.aspx");
    }

    private void DisplayOrder(clsOrder order)
    {
        lblOrderId.Text = order.OrderId.ToString();
        lblCustomerId.Text = order.CustomerId.ToString();
        lblProductId.Text = order.ProductId.ToString();
        lblOrderDate.Text = order.OrderDate.ToShortDateString();
        lblQuantity.Text = order.Quantity.ToString();
        lblOrderStatus.Text = order.OrderStatus;
        lblIsPaid.Text = order.IsPaid ? "Yes" : "No";
    }

    private clsOrder GetSampleOrder()
    {
        clsOrder order = new clsOrder();

        order.OrderId = 1;
        order.CustomerId = 14;
        order.ProductId = 3;
        order.OrderDate = DateTime.Now.Date;
        order.Quantity = 2;
        order.OrderStatus = "Processing";
        order.IsPaid = true;

        return order;
    }
}
