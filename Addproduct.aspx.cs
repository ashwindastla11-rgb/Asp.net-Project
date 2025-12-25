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
    public partial class WebForm5 : System.Web.UI.Page
    {
       SqlConnection con = new SqlConnection(@"server =LENOVO\SQLEXPRESS;database=Project11;Integrated security = true");


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string v = "select Category_id,Category_Name from Category_tables where Category_Status  ='available'";
                SqlDataAdapter da = new SqlDataAdapter(v, con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "category_name";
                DropDownList1.DataValueField = "category_id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-select-");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string g = "~/garden/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(g));
            string s = "insert into product_tabless values(" + DropDownList1.SelectedItem.Value + ",'" + TextBox1.Text + "','" + TextBox2.Text + "', + " + TextBox3.Text + ",'" + g + "'," + TextBox4.Text + ",'available')";
            SqlCommand cmd = new SqlCommand(s,con);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i == 1)
            {
                Label1.Text = "inserted";
            }
            else
            {
                Label1.Text = "invalid";
            }
        }
    }
    }
    