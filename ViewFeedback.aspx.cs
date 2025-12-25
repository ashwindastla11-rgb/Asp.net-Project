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
    public partial class ViewFeedback : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeedback();
            }
        }

        private void LoadFeedback()
        {
            string query = @"
    SELECT  
        F.Fb_id,
        F.Fb_msg,
        F.Fb_status,
        U.Name AS User_Name
    FROM Feedback_table F
    JOIN User_tables U ON F.User_Id = U.User_Id
    ORDER BY F.Fb_status ASC
";

           

            DataSet ds = obj.Fn_Dataset(query);

            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Reply")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                
                string fid = GridView1.DataKeys[rowIndex].Value.ToString();

                Session["fid"] = fid;   

                Response.Redirect("SendFeedback.aspx");
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int fbstatus = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Fb_status"));
                Button replyBtn = (Button)e.Row.FindControl("btnReply");

                
                replyBtn.Enabled = fbstatus == 0;
                replyBtn.Text = fbstatus == 0 ? "Reply" : "Replied";
            }
        }
    }
}