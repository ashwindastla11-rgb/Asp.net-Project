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
    public partial class ViewAllproduct : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)

        {
            if (!IsPostBack)
            {
                BindDatalist();
            }
        }
        private void BindDatalist()
        {
           
            string sel = "SELECT Product_id, Product_name, Product_description,Product_price, Product_image FROM product_tabless WHERE Product_status='available'";
            DataSet ds = obj.Fn_Dataset(sel);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
            else
            {
                Response.Write("<script>alert('No products found');</script>");
            }
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {

            int Product_id= Convert.ToInt32(e.CommandArgument);
            Session["Product_id"] = Product_id;
            Response.Redirect("ViewOneproduct.aspx");
        }

       



    }
    }


