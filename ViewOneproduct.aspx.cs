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
    public partial class ViewOneproduct : System.Web.UI.Page
    {
        Class1 obj = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null)
            {
                Response.Redirect("Login.aspx"); 
                return;
            }

            if (!IsPostBack)
            {
                Bindpro();
            }
        }

        public void Bindpro()
        {

            if (Session["Product_id"] == null)
            {
                Response.Write("<script>alert('No product selected!');</script>");
                return;
            }



            string pid = Session["Product_id"].ToString();


            string sel = "select * from product_tabless where Product_status='available' and Product_id='" + pid + "'";
            DataSet ds = obj.Fn_Dataset(sel);


            DataList1.DataSource = ds;
            DataList1.DataBind();


            if (ds.Tables[0].Rows.Count > 0)
            {
                int stock = Convert.ToInt32(ds.Tables[0].Rows[0]["Product_stock"]);

                DropDownList1.Items.Clear();
                for (int i = 1; i <= stock; i++)
                {
                    DropDownList1.Items.Add(i.ToString());
                }
                Label9.Text = ds.Tables[0].Rows[0]["Product_price"].ToString();

                Session["Product_id"] = ds.Tables[0].Rows[0]["Product_id"].ToString();
            }
        }
       

        protected void Button1_Click(object sender, EventArgs e)
        {

           
            Session["quantity"] = DropDownList1.SelectedValue;

           
            Label10.Text = "UID=" + Session["uid"] +
               " PID=" + Session["Product_id"] +
               " QTY=" + Session["quantity"];



            // Get product price
            string sel = "SELECT Product_price FROM product_tabless WHERE Product_status='available' AND Product_id=" + Session["Product_id"];
            string pr = obj.Fn_Scalar(sel);
            int pr1 = Convert.ToInt32(pr);

            // Calculate subtotal
            int sub_total = pr1 * Convert.ToInt32(Session["quantity"]);


       
            {
                if (Session["uid"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                int uid = Convert.ToInt32(Session["uid"]);
                int pid = Convert.ToInt32(Session["Product_id"]);
                int qty = Convert.ToInt32(DropDownList1.SelectedItem.Text);
                int subtotal = Convert.ToInt32(Label9.Text) * qty;

                string ins = "INSERT INTO Crt_table(User_Id, Product_Id, Quantity, Subtotal, Cardstatus) " +
                             "VALUES('" + uid + "','" + pid + "','" + qty + "','" + subtotal + "','Active')";
                obj.Fn_Nonquery(ins);

                Label10.Text = "✅ Successfully Added to Cart!";
            }



        
        }



        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["Product_id"] == null)
            {
                return;
            }

            string pid = Session["Product_id"].ToString();
            string sel = "SELECT Product_price FROM product_tabless WHERE Product_id='" + pid + "'";
            string price = obj.Fn_Scalar(sel);

            int unitPrice = Convert.ToInt32(price);
            int qty = Convert.ToInt32(DropDownList1.SelectedValue);
            int total = unitPrice * qty;

            Label9.Text = "Unit Price: ₹" + unitPrice;
            Label10.Text = "Total Price: ₹" + total;
        }
    }


    }
    
























































