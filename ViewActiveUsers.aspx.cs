using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace project1
{
    public partial class ViewActiveUsers : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }

        public void Bind_Grid()
        {
            
            string s = "SELECT * FROM User_tables WHERE Status = '1' OR Status = 'Active'";
            DataSet ds = obj.Fn_Dataset(s);

            if (ds.Tables[0].Rows.Count > 0)
            {
                GridView1.Visible = true;
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
            else
            {
                GridView1.Visible = false;
                Label1.Visible = true;
                Label1.Text = "No Active Users Found!!";
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_Grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getId = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtStatus = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
            string newSts = txtStatus.Text.Trim().Replace("'", "''");

            
            string s = "UPDATE User_tables SET Status = '" + newSts + "' WHERE User_id = " + getId;
            obj.Fn_Nonquery(s);

            GridView1.EditIndex = -1;
            Bind_Grid();
        }
    }
}
        
    
