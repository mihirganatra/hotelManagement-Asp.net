using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Manageproduct : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["admin"] == null)
        {
            Response.Redirect("Default.aspx");
        }

        if (!Page.IsPostBack)
        {

            DBConnection con = new DBConnection();
            con.SelectRecord("select * from manage_room", GridView1);
        }
    }
    void display()
    {
        DBConnection con = new DBConnection();
        con.SelectRecord("select * from manage_room", GridView1);

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Session["admin"] = null;
        Response.Redirect("Default.aspx");
    }
    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string query = "DELETE FROM manage_room where id=" + GridView1.Rows[e.RowIndex].Cells[1].Text;
        DBConnection con = new DBConnection();
        con.DeleteRecord(query);
        con.SelectRecord("select * from manage_room", GridView1);
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            foreach (DataControlFieldCell cell in e.Row.Cells)
            {

                foreach (Control control in cell.Controls)
                {
                    LinkButton button = control as LinkButton;

                    if (button != null && button.CommandName == "Delete")

                        button.OnClientClick = "return confirm('Are you sure you want to delete this record?');";
                }
            }
        }
    }
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        DBConnection con = new DBConnection();
        con.SelectRecord("select * from manage_room", GridView1);
    }
    protected void GridView1_RowUpdated(object sender, GridViewUpdatedEventArgs e)
    {

    }
    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string id = ((TextBox)GridView1.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
        string room_no = ((TextBox)GridView1.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
        string room_type = ((TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
        string bed_type = ((TextBox)GridView1.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
        string free = ((TextBox)GridView1.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
        string price = ((TextBox)GridView1.Rows[e.RowIndex].Cells[6].Controls[0]).Text;




        DBConnection con = new DBConnection();
        string query = "update manage_room set room_no='" + room_no + "',room_type='" + room_type + "',bed_type='" + bed_type + "',free='" + free + "',price='" + price + "' where id=" + id;
        con.InsertRecord(query);
        GridView1.EditIndex = -1;
        display();
        

    }
    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {

        GridView1.EditIndex = e.NewEditIndex;
        display();
    }
    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        display();
    }
}