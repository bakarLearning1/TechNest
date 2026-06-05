using ClassLibrary;
using System;
using System.Data.SqlClient;

public partial class _1_List : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack == false)
        {
            DisplayProducts();
        }
    }

    void DisplayProducts()
    {
        clsProductCollection Products = new clsProductCollection();

        lstProducts.Items.Clear();

        for (int i = 0; i < Products.Count; i++)
        {
            string displayText = Products.ProductList[i].ProductId + " - " +
                                 Products.ProductList[i].ProductName + " - £" +
                                 Products.ProductList[i].ProductPrice;

            lstProducts.Items.Add(displayText);
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        Session["ProductId"] = -1;
        Response.Redirect("ProductsDataEntry.aspx");
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (lstProducts.SelectedIndex != -1)
        {
            string selectedItem = lstProducts.SelectedItem.Text;
            int productId = Convert.ToInt32(selectedItem.Split('-')[0].Trim());

            Session["ProductId"] = productId;
            Response.Redirect("ProductsDataEntry.aspx");
        }
        else
        {
            lblError.Text = "Please select a product to edit.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (lstProducts.SelectedIndex != -1)
        {
            string selectedItem = lstProducts.SelectedItem.Text;
            int productId = Convert.ToInt32(selectedItem.Split('-')[0].Trim());

            Session["ProductId"] = productId;
            Response.Redirect("ProductsConfirmDelete.aspx");
        }
        else
        {
            lblError.Text = "Please select a product to delete.";
        }
    }

    protected void btnApply_Click(object sender, EventArgs e)
    {
        clsProductCollection Products = new clsProductCollection();
        Products.ReportByProductName(txtFilter.Text);

        lstProducts.Items.Clear();

        for (int i = 0; i < Products.Count; i++)
        {
            string displayText = Products.ProductList[i].ProductId + " - " +
                                 Products.ProductList[i].ProductName + " - £" +
                                 Products.ProductList[i].ProductPrice;

            lstProducts.Items.Add(displayText);
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtFilter.Text = "";
        lblError.Text = "";
        DisplayProducts();
    }
}