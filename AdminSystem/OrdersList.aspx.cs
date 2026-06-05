using System;
using System.Collections.Generic;
using System.Web.UI;

public partial class OrdersList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DisplayOrders(GetSampleOrders());
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersDataEntry.aspx");
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        lblError.Text = "Select an order from the list before editing. Database selection will be added later.";
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblError.Text = "Select an order from the list before deleting. Database selection will be added later.";
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        clsOrderCollection orders = new clsOrderCollection();

        orders.OrdersList = GetSampleOrders();
        orders.FilterByStatus(txtFilter.Text);
        DisplayOrders(orders.OrdersList);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtFilter.Text = "";
        lblError.Text = "";
        DisplayOrders(GetSampleOrders());
    }

    private void DisplayOrders(List<clsOrder> orders)
    {
        grdOrders.DataSource = orders;
        grdOrders.DataBind();
    }

    private List<clsOrder> GetSampleOrders()
    {
        List<clsOrder> orders = new List<clsOrder>();

        orders.Add(MakeOrder(1, 14, 3, 2, "Pending", false));
        orders.Add(MakeOrder(2, 15, 4, 1, "Processing", true));
        orders.Add(MakeOrder(3, 16, 5, 3, "Dispatched", true));

        return orders;
    }

    private clsOrder MakeOrder(int orderId, int customerId, int productId, int quantity, string orderStatus, bool isPaid)
    {
        clsOrder order = new clsOrder();

        order.OrderId = orderId;
        order.CustomerId = customerId;
        order.ProductId = productId;
        order.OrderDate = DateTime.Now.Date;
        order.Quantity = quantity;
        order.OrderStatus = orderStatus;
        order.IsPaid = isPaid;

        return order;
    }
}
