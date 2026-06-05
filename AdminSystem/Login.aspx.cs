using System;
using ClassLibrary;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (txtUserName.Text == "" || txtPassword.Text == "")
        {
            lblError.Text = "Please enter both username and password.";
        }
        else
        {
            clsUser User = new clsUser();

            bool Found = User.FindUser(txtUserName.Text, txtPassword.Text);

            if (Found == true)
            {
                Session["UserName"] = User.UserName;
                Session["Department"] = User.Department;

                Response.Redirect("TeamMainMenu.aspx");
            }
            else
            {
                lblError.Text = "Invalid username or password.";
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("TeamMainMenu.aspx");
    }
}