using System;
using ClassLibrary;

public partial class CustomerDataEntry : System.Web.UI.Page
{
    int CustomerId;

    protected void Page_Load(object sender, EventArgs e)
    {
        CustomerId = Convert.ToInt32(Session["CustomerId"]);

        if (IsPostBack == false)
        {
            if (CustomerId != -1)
            {
                DisplayCustomer();
            }
            else
            {
                txtDateAdded.Text = DateTime.Now.Date.ToString("yyyy-MM-dd");
                chkActive.Checked = true;
            }
        }
    }

    void DisplayCustomer()
    {
        clsCustomer Customer = new clsCustomer();

        Customer.Find(CustomerId);

        txtCustomerName.Text = Customer.CustomerName;
        txtCustomerEmail.Text = Customer.CustomerEmail;
        txtCustomerPhone.Text = Customer.CustomerPhone;
        txtCustomerAddress.Text = Customer.CustomerAddress;
        txtDateAdded.Text = Customer.DateAdded.ToString("yyyy-MM-dd");
        chkActive.Checked = Customer.Active;
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        clsCustomer Customer = new clsCustomer();

        string CustomerName = txtCustomerName.Text;
        string CustomerEmail = txtCustomerEmail.Text;
        string CustomerPhone = txtCustomerPhone.Text;
        string CustomerAddress = txtCustomerAddress.Text;
        string DateAdded = txtDateAdded.Text;

        string Error = Customer.Valid(CustomerName, CustomerEmail, CustomerPhone, CustomerAddress, DateAdded);

        if (Error == "")
        {
            Customer.CustomerId = CustomerId;
            Customer.CustomerName = CustomerName;
            Customer.CustomerEmail = CustomerEmail;
            Customer.CustomerPhone = CustomerPhone;
            Customer.CustomerAddress = CustomerAddress;
            Customer.DateAdded = Convert.ToDateTime(DateAdded);
            Customer.Active = chkActive.Checked;

            clsCustomerCollection CustomerList = new clsCustomerCollection();

            if (CustomerId == -1)
            {
                CustomerList.ThisCustomer = Customer;
                CustomerList.Add();
            }
            else
            {
                CustomerList.ThisCustomer = Customer;
                CustomerList.Update();
            }

            Response.Redirect("CustomerList.aspx");
        }
        else
        {
            lblError.Text = Error;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("CustomerList.aspx");
    }
}