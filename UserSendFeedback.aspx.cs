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
    public partial class UserSendFeedback : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null)
            {
                Response.Redirect("Login.aspx"); 
            }

        }


        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(txtMsg.Text))
                {
                    ShowMessage("Please enter your feedback message!", System.Drawing.Color.Red);
                    return;
                }

                
                string msg = txtMsg.Text.Trim().Replace("'", "''");
                int userId = Convert.ToInt32(Session["uid"]);

                
                string query = "INSERT INTO Feedback_table (User_Id, Fb_msg, Reply_msg, Date, Fb_status) " +
                              "VALUES (" + userId + ", '" + msg + "', NULL, GETDATE(), 0)";

                
                int result = obj.Fn_Nonquery(query);

                
                if (result > 0)
                {
                    ShowMessage("Feedback submitted successfully!", System.Drawing.Color.Green);
                    txtMsg.Text = ""; 
                }
                else
                {
                    ShowMessage("Feedback submission failed. Please try again.", System.Drawing.Color.Red);
                }
            }
            catch (FormatException)
            {
                ShowMessage("Invalid user session. Please login again.", System.Drawing.Color.Red);
            }
            catch (SqlException)
            {
                ShowMessage("Database error occurred. Please try again later.", System.Drawing.Color.Red);
            }
            catch (Exception)
            {
                ShowMessage("An unexpected error occurred. Please contact support.", System.Drawing.Color.Red);
            }
        }

        
        private void ShowMessage(string message, System.Drawing.Color color)
        {
            lblStatus.Visible = true;
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }
    }
}
//  protected void btnSend_Click(object sender, EventArgs e)
//            try
//            {
//                string msg = txtMsg.Text.Trim().Replace("'", "''");

//                string s = "INSERT INTO Feedback_tables (User_Id, Fb_msg, Reply_msg, Date, Fb_status) " +
//           "VALUES (" + Session["uid"] + ", '" + msg + "', NULL, GETDATE(), 1)";

//                int i = obj.Fn_Nonquery(s);

//                if (i == 1)
//                {
//                    Label1.Visible = true;
//                    Label1.Text = "Successfully Sent!";
//                    txtMsg.Text = "";   // clear textbox
//                }
//                else
//                {
//                    Label1.Visible = true;
//                    Label1.Text = "Failed to send!";
//                }
//            }
//            catch (Exception ex)
//            {
//                Label1.Visible = true;
//                Label1.Text = "Error: " + ex.Message;
//            }
//        }
//    }
//}