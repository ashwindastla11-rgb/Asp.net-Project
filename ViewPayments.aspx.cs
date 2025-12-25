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
    public partial class ViewPayments : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AutoUpdatePaidToDelivered();
                BindGridView();
            }
        }
        private void AutoUpdatePaidToDelivered()
        {
            string upd = @"
                UPDATE Order_table
                SET Order_status = 'DELIVERED'
                WHERE Order_status = 'PAID'
            ";

            obj.Fn_Nonquery(upd);
        }

        // -------------------------------
        // Bind GridView
        // -------------------------------
        private void BindGridView()
        {
            string qry = @"
SELECT 
    O.Order_Id AS OrderID,
    U.Name AS User_Name,
    O.Sub_total AS Amount,
    O.Order_status AS OrderStatus
FROM Order_table O
JOIN User_tables U ON O.User_Id = U.User_id
";


            DataSet ds = obj.Fn_Dataset(qry);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGridView();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGridView();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {

            int orderId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridView1.Rows[e.RowIndex];

            TextBox txtStatus = (TextBox)row.FindControl("Txt_Status");

            string qry = "UPDATE Order_table SET Order_status = '" + txtStatus.Text +
                         "' WHERE Order_Id = " + orderId;

            obj.Fn_Nonquery(qry);

            GridView1.EditIndex = -1;
            BindGridView();
        }
    }
}
    


       