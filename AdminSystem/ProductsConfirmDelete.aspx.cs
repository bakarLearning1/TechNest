using System;
using ClassLibrary;

public partial class ProductsConfirmDelete : System.Web.UI.Page
{
    int ProductId;

    protected void Page_Load(object sender, EventArgs e)
    {
        ProductId = Convert.ToInt32(Session["ProductId"]);
    }

    protected void btnYes_Click(object sender, EventArgs e)
    {
        clsProductCollection Products = new clsProductCollection();

        Products.ThisProduct.Find(ProductId);
        Products.Delete();

        Response.Redirect("ProductsList.aspx");
    }

    protected void btnNo_Click(object sender, EventArgs e)
    {
        Response.Redirect("ProductsList.aspx");
    }
}