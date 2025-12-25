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
    public partial class Userhomeaspx : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bindcat();
            }
        }
        public void Bindcat()
        {
            string sel = "select * from Category_tables where Category_status='available'";
            DataSet ds = obj.Fn_Dataset(sel);
            DataList1.DataSource = ds;
            DataList1.DataBind();
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int Catergory_id = Convert.ToInt32(e.CommandArgument);
            Session["Cat_id"] = Catergory_id;
            Response.Redirect("ViewAllProduct.aspx");

        }
    }
    }
