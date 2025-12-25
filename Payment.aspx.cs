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
    public partial class Payment : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            //    if (Session["uid"] == null)
            //    {
            //        Response.Redirect("Login.aspx");
            //    }
            //}

            // -------------------------------------------
            // 1️⃣ Account number already exists check
            // -------------------------------------------
            //        protected void TextBox1_TextChanged(object sender, EventArgs e)
            //        {
            //            string s = "SELECT COUNT(Acct_Number) FROM Account_table WHERE Acct_Number='" + TextBox1.Text + "'";
            //            string count = obj.Fn_Scalar(s);
            //            int x = Convert.ToInt32(count);

            //            if (x >= 1)
            //            {
            //                Label6.Visible = true;
            //                Label6.Text = "Account already exists!";
            //                Label6.ForeColor = System.Drawing.Color.Red;
            //            }
            //            else
            //            {
            //                Label6.Visible = true;
            //                Label6.Text = "Account valid.";
            //                Label6.ForeColor = System.Drawing.Color.Green;
            //            }
            //        }


            //        // -------------------------------------------
            //        // 2️⃣ Payment button click
            //        // -------------------------------------------
            //        protected void Button4_Click(object sender, EventArgs e)
            //        {
            //            try
            //            {
            //                Balance_Service.ServiceClient ob = new Balance_Service.ServiceClient();

            //                string result = ob.PayBill(TextBox5.Text, Convert.ToInt32(Session["uid"]));

            //                if (result == "Payment Successful")
            //                {
            //                    // Update order status
            //                    string q = "UPDATE Order_table SET Order_status='paid'  WHERE User_Id = " + Session["uid"] + " AND Order_status = 'pending'";
            //                    obj.Fn_Nonquery(q);

            //                    Label8.Visible = true;
            //                    Label8.Text = "Payment done successfully!";
            //                    Label8.ForeColor = System.Drawing.Color.Green;
            //                }
            //                else
            //                {
            //                    Label8.Visible = true;
            //                    Label8.Text = result;
            //                    Label8.ForeColor = System.Drawing.Color.Red;
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                Label8.Visible = true;
            //                Label8.Text = "Error: " + ex.Message;
            //                Label8.ForeColor = System.Drawing.Color.Red;
            //            }
            //        }
            //    }
            //}
            //            try
            //            {
            //                // WCF service call
            //                //   Bal.ServiceClient ob = new Bal.ServiceClient();
            //                Balance_Service.ServiceClient ob = new Balance_Service.ServiceClient();


            //                string result = ob.PayBill(TextBox5.Text, Convert.ToInt32(Session["uid"]));

            //                if (result == "Payment Successful")
            //                {
            //                    // Order status update
            //                    string q = "UPDATE Order_table SET Order_status=paid WHERE User_Id=" + Session["uid"] + " AND Order_status=paid";
            //                    obj.Fn_Nonquery(q);

            //                    Label8.Visible = true;
            //                    Label8.Text = "Payment done successfully!";
            //                    Label8.ForeColor = System.Drawing.Color.Green;
            //                }
            //                else
            //                {
            //                    Label8.Visible = true;
            //                    Label8.Text = result;
            //                    Label8.ForeColor = System.Drawing.Color.Red;
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                Label8.Visible = true;
            //                Label8.Text = "Error: " + ex.Message;
            //                Label8.ForeColor = System.Drawing.Color.Red;
            //            }
            //        }
            //    }
            //}
        }
    }
}
        