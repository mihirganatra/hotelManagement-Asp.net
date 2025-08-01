using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addadmin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        DBConnection con = new DBConnection();
        string query = "INSERT INTO `login`(`ID`, `fullname`, `username`, `password`) VALUES (NULL,'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "')";
        con.InsertRecord(query);
        ClientScript.RegisterStartupScript(this.GetType(), "Add Admin", "alert('Admin Add successfully!');", true);
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
       
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Session["admin"] = null;
        ClientScript.RegisterStartupScript(this.GetType(), "ChangePasswordSuccess", "alert('ChangePassword successfully!');", true);
        Response.Redirect("Default.aspx");
    }
}