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
    public partial class WebForm1 : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string str = "select count(reg_id) from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
            string s = obj.Fn_Scalar(str);
            int s1 = Convert.ToInt32(s);

            if (s1 == 1)
            {
                // Get user ID
                string str1 = "select reg_id from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
                string id = obj.Fn_Scalar(str1);
                Session["uid"] = id;
                Response.Write("<script>alert('Login success! User ID stored = " + Session["uid"] + "');</script>");
                // Get user type
                string str2 = "select log_type from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
                string logtype = obj.Fn_Scalar(str2);

              
                if (logtype == "admin")
                {
                    Response.Redirect("AdminHomeaspx.aspx");
                }
                else if (logtype == "user")
                {
                    Response.Redirect("Userhomeaspx.aspx");
                }
                else
                {
                    Label3.Text = "Invalid login type!";
                }
            }
        }
    }
}

//    string str = "select count(reg_id) from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
//    string s = obj.Fn_Scalar(str);
//    int s1 = Convert.ToInt32(s);

//    if (s1 == 1)
//    {
//        // ✅ Get User ID and store in session
//        string str1 = "select reg_id from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
//        string id = obj.Fn_Scalar(str1);
//        Session["User_id"] = id;
//        // Session["User_id"] = s1;


//        // Optional confirmation
//        Response.Write("<script>alert('Login success! User ID stored = " + Session["User_id"] + "');</script>");

//        // ✅ Get user type to redirect
//        string str2 = "select log_type from Login_tables where username='" + TextBox1.Text + "' and password='" + TextBox2.Text + "'";
//        string logtype = obj.Fn_Scalar(str2);

//        if (logtype == "admin")
//        {
//            Response.Redirect("AdminHomeaspx.aspx");
//        }
//        else if (logtype == "user")
//        {
//            Response.Redirect("User.aspx");
//        }
//    }
//    else
//    {
//        Label3.Text = "Invalid username or password!";
//    }
//}
//string username = TextBox1.Text.Trim();
//            string password = TextBox2.Text.Trim();

//            // ✅ Single query to get user ID and type
//            string str = "select reg_id, log_type from Login_tables where username='" + username + "' and password='" + password + "'";
//            DataSet ds = obj.Fn_Dataset(str);

//            if (ds.Tables[0].Rows.Count > 0)
//            {
//                // ✅ Store session values
//                Session["uid"] = ds.Tables[0].Rows[0]["reg_id"].ToString();
//                Session["log_type"] = ds.Tables[0].Rows[0]["log_type"].ToString();

//                // ✅ Optional confirmation
//                Response.Write("<script>alert('Login success! User ID = " + Session["uid"] + "');</script>");

//                // ✅ Redirect based on user type
//                string logtype = Session["log_type"].ToString();

//                if (logtype == "admin")
//                {
//                    Response.Redirect("AdminHomeaspx.aspx");
//                }
//                else if (logtype == "user")
//                {
//                    Response.Redirect("User.aspx");
//                }
//                else
//                {
//                    Response.Write("<script>alert('Unknown user type');</script>");
//                }
//            }
//            else
//            {
//                Label3.Text = "❌ Invalid username or password!";
//            }
//        }

//    }
//}
