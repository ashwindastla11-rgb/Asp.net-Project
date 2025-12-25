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
    public partial class Admin : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "select max(reg_id) from Login_tables";
            string maxreg = obj.Fn_Scalar(str);
            int regid = 0;
            if (maxreg == "")
            {
                regid = 1;
            }
            else
            {
                int newreg = Convert.ToInt32(maxreg);
                regid = newreg + 1;
            }
            string k = "insert into Admin_tables values(" + regid + ",'" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "','" + TextBox10.Text + "')";
            int i = obj.Fn_Nonquery(k);
            if (i == 1)
            {
                string ins2 = "insert into Login_tables values(" + regid + ",'" + TextBox11.Text + "','" + TextBox12.Text + "','admin')";
                int j = obj.Fn_Nonquery(ins2);
                if (i == 1 && j == 1)
                {
                    Label1.Text = "Register Successfully";
                }

            }

        }
    }
}