using System;

public partial class TeamMainMenu : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] != null)
        {
            lblWelcome.Text = "Logged in as: " + Session["UserName"].ToString();
        }
        else
        {
            lblWelcome.Text = "Welcome to TechNest.";
        }
    }

    protected void btnProducts_Click(object sender, EventArgs e)
    {
        Response.Redirect("ProductsList.aspx");
    }

    protected void btnCustomers_Click(object sender, EventArgs e)
    {
        Response.Redirect("CustomerList.aspx");
    }

    protected void btnOrders_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdersList.aspx");
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Response.Redirect("Login.aspx");
    }
}