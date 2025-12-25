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
    public partial class User : System.Web.UI.Page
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

            string ins1 = "insert into User_tables values(" + regid + ",'" + TextBox1.Text + "','" + TextBox2.Text + "'," + TextBox3.Text + ",'" + TextBox4.Text + "'," + TextBox5.Text + ",'active')";
            int i = obj.Fn_Nonquery(ins1);
            if (i == 1)
            {
                string ins2 = "insert into Login_tables values(" + regid + ",'" + TextBox1.Text + "','" + TextBox2.Text + "','user')";
                int j = obj.Fn_Nonquery(ins2);
                if (i == 1 && j == 1)
                {
                    Label1.Text = "Registered Successfully";
                }

            }
        }
    }
}