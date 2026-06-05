using System;
using ClassLibrary;

public partial class ProductsDataEntry : System.Web.UI.Page
{
    int ProductId;

    protected void Page_Load(object sender, EventArgs e)
    {
        ProductId = Convert.ToInt32(Session["ProductId"]);

        if (IsPostBack == false)
        {
            if (ProductId != -1)
            {
                DisplayProduct();
            }
            else
            {
                txtDateAdded.Text = DateTime.Now.Date.ToString("yyyy-MM-dd");
                chkActive.Checked = true;
            }
        }
    }

    void DisplayProduct()
    {
        clsProduct Product = new clsProduct();

        Product.Find(ProductId);

        txtProductName.Text = Product.ProductName;
        txtProductDescription.Text = Product.ProductDescription;
        txtProductPrice.Text = Product.ProductPrice.ToString();
        txtProductStock.Text = Product.ProductStock.ToString();
        txtDateAdded.Text = Product.DateAdded.ToString("yyyy-MM-dd");
        chkActive.Checked = Product.Active;
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        clsProduct Product = new clsProduct();

        string ProductName = txtProductName.Text;
        string ProductDescription = txtProductDescription.Text;
        string ProductPrice = txtProductPrice.Text;
        string ProductStock = txtProductStock.Text;
        string DateAdded = txtDateAdded.Text;

        string Error = Product.Valid(ProductName, ProductDescription, ProductPrice, ProductStock, DateAdded);

        if (Error == "")
        {
            Product.ProductId = ProductId;
            Product.ProductName = ProductName;
            Product.ProductDescription = ProductDescription;
            Product.ProductPrice = Convert.ToDecimal(ProductPrice);
            Product.ProductStock = Convert.ToInt32(ProductStock);
            Product.DateAdded = Convert.ToDateTime(DateAdded);
            Product.Active = chkActive.Checked;

            clsProductCollection ProductList = new clsProductCollection();

            if (ProductId == -1)
            {
                ProductList.ThisProduct = Product;
                ProductList.Add();
            }
            else
            {
                ProductList.ThisProduct = Product;
                ProductList.Update();
            }

            Response.Redirect("ProductsList.aspx");
        }
        else
        {
            lblError.Text = Error;
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("ProductsList.aspx");
    }
}