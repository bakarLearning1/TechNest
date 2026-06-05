using System;
using ClassLibrary;

public partial class CustomerList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack == false)
        {
            DisplayCustomers();
        }
    }

    void DisplayCustomers()
    {
        clsCustomerCollection Customers = new clsCustomerCollection();

        lstCustomers.Items.Clear();

        for (int i = 0; i < Customers.Count; i++)
        {
            string displayText = Customers.CustomerList[i].CustomerId + " - " +
                                 Customers.CustomerList[i].CustomerName + " - " +
                                 Customers.CustomerList[i].CustomerEmail;

            lstCustomers.Items.Add(displayText);
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Session["CustomerId"] = -1;
        Response.Redirect("CustomerDataEntry.aspx");
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (lstCustomers.SelectedIndex != -1)
        {
            string selectedItem = lstCustomers.SelectedItem.Text;
            int customerId = Convert.ToInt32(selectedItem.Split('-')[0].Trim());

            Session["CustomerId"] = customerId;
            Response.Redirect("CustomerDataEntry.aspx");
        }
        else
        {
            lblError.Text = "Please select a customer to edit.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (lstCustomers.SelectedIndex != -1)
        {
            string selectedItem = lstCustomers.SelectedItem.Text;
            int customerId = Convert.ToInt32(selectedItem.Split('-')[0].Trim());

            Session["CustomerId"] = customerId;
            Response.Redirect("CustomerConfirmDelete.aspx");
        }
        else
        {
            lblError.Text = "Please select a customer to delete.";
        }
    }

    protected void btnApply_Click(object sender, EventArgs e)
    {
        clsCustomerCollection Customers = new clsCustomerCollection();
        Customers.ReportByCustomerName(txtFilter.Text);

        lstCustomers.Items.Clear();

        for (int i = 0; i < Customers.Count; i++)
        {
            string displayText = Customers.CustomerList[i].CustomerId + " - " +
                                 Customers.CustomerList[i].CustomerName + " - " +
                                 Customers.CustomerList[i].CustomerEmail;

            lstCustomers.Items.Add(displayText);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtFilter.Text = "";
        lblError.Text = "";
        DisplayCustomers();
    }
}