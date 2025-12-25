using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project1
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/garden/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string s = "insert into Category_tables values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + p + "','available')";
            int i = obj.Fn_Nonquery(s);
            if (i == 1)
            {
                Label1.Text = "inserted";
            }
        }
    }
}