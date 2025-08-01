using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Data;

public partial class booking : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DBConnection con = new DBConnection();

        con.SelectCombo("Select * from manage_room", DropDownList2, 3);
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DBConnection con = new DBConnection();
        string query = "INSERT INTO `booking`(`ID`, `cust_name`, `mob_no`, `adhar_no`, `date_from`, `date_to`, `room`, `no_of_person`) VALUES (NULL, '" + TextBox1.Text + "', '" + TextBox2.Text + "', '" + TextBox3.Text + "', '" + TextBox5.Text + "', '" + TextBox6.Text + "', '" + DropDownList2.Text + "', '" + DropDownList1.Text + "')";

        con.InsertRecord(query);
       
        TextBox1.Text = "";
        TextBox2.Text = "";
        TextBox3.Text = "";
        TextBox5.Text = "";
        TextBox6.Text = "";

        DropDownList1.SelectedIndex = -1;
        ClientScript.RegisterStartupScript(this.GetType(), "BookingSuccess", "alert('Booking successfully!');", true);

    }
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
    }



    protected void TextBox2_TextChanged(object sender, EventArgs e)
    {
       
    }

    protected bool IsValidPhoneNumber(string phoneNumber)
    {
        // Check if the phone number contains only numeric characters and has a length of 10
        return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\d{10}$");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
    }

}