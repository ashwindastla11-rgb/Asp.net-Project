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
    public partial class View_cart1 : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }

       
        public void Bind_Grid()
        {
            if (Session["uid"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string str = @"
                SELECT c.Cart_Id, p.Product_name, p.Product_price, c.Quantity, c.Subtotal, p.Product_image 
                FROM Crt_table c 
                INNER JOIN product_tabless p ON c.Product_Id = p.Product_id 
                WHERE c.User_Id = '" + Session["uid"] + "' AND c.Cardstatus = 'Active'";

            DataSet ds = obj.Fn_Dataset(str);
            GridView1.DataSource = ds;
            GridView1.DataBind();

            
            if (ds.Tables[0].Rows.Count > 0)
            {
                decimal total = 0;
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (dr["Subtotal"] != DBNull.Value)
                        total += Convert.ToDecimal(dr["Subtotal"]);
                }
                Label2.Text = "₹" + total.ToString("N0");
                Label3.Text = "";
            }
            else
            {
                Label2.Text = "₹0.00";
                Label3.Text = "🛍️ Your cart is empty!";
            }
        }

        
        protected void LinkButton1_Command(object sender, CommandEventArgs e)
        {
            int cartid = Convert.ToInt32(e.CommandArgument);
            string del = "DELETE FROM Crt_table WHERE Cart_Id='" + cartid + "'";
            int i = obj.Fn_Nonquery(del);
            if (i == 1)
            {
                Response.Write("<script>alert('Item removed from cart!');</script>");
                Bind_Grid();
            }
        }

        
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Bind_Grid();
        }

        
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Bind_Grid();
        }

        
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int cartid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            TextBox txtQuantity = (TextBox)GridView1.Rows[e.RowIndex].FindControl("txtQuantity");
            Label lblPrice = (Label)GridView1.Rows[e.RowIndex].FindControl("lblPrice");

            int quantity = Convert.ToInt32(txtQuantity.Text);
            int price = Convert.ToInt32(lblPrice.Text);
            int subtotal = price * quantity;

            string update = "UPDATE Crt_table SET Quantity='" + quantity + "', Subtotal='" + subtotal + "' WHERE Cart_Id='" + cartid + "'";
            obj.Fn_Nonquery(update);

            GridView1.EditIndex = -1;
            Bind_Grid();
           
        }

      
        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            GridViewRow row = (GridViewRow)txt.NamingContainer;

            Label lblPrice = (Label)row.FindControl("lblPrice");
            Label lblSubtotal = (Label)row.FindControl("lblSubtotal");

            int quantity = 1;
            int price = 0;

            if (!string.IsNullOrEmpty(txt.Text))
                quantity = Convert.ToInt32(txt.Text);

            if (!string.IsNullOrEmpty(lblPrice.Text))
                price = Convert.ToInt32(lblPrice.Text);

            int subtotal = price * quantity;
            lblSubtotal.Text = subtotal.ToString();

            int cartId = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Value);
            string update = "UPDATE Crt_table SET Quantity=" + quantity + ", Subtotal=" + subtotal + " WHERE Cart_Id=" + cartId;
            obj.Fn_Nonquery(update);

            Bind_Grid();
        }

      
        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["uid"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                string uid = Session["uid"].ToString();

                
                string query = "SELECT Product_id, Quantity, Subtotal FROM Crt_table WHERE User_Id='" + uid + "' AND Cardstatus='Active'";
                SqlDataReader dr = obj.Fn_Reader(query);

                List<(int pid, int qty, decimal sub)> cartItems = new List<(int, int, decimal)>();
                while (dr.Read())
                {
                    cartItems.Add((
                        Convert.ToInt32(dr["Product_id"]),
                        Convert.ToInt32(dr["Quantity"]),
                        Convert.ToDecimal(dr["Subtotal"])
                    ));
                }
                dr.Close();

                if (cartItems.Count == 0)
                {
                    Label3.Text = "🛒 Your cart is empty!";
                    return;
                }



                decimal total = 0;
                foreach (var item in cartItems)
                {
                    total += item.sub;
                }

               
                string insertBill = "INSERT INTO Bill1 (User_Id, TotalAmount, BillDate) OUTPUT INSERTED.Bill_Id VALUES ('" + uid + "', '" + total + "', GETDATE())";
                int billId = Convert.ToInt32(obj.Fn_Scalar(insertBill));

                
                foreach (var item in cartItems)
                {
                    string insertOrder = @"
                        INSERT INTO Order_table (User_Id, Product_Id, Quantity, Sub_total, Order_status, Order_date, Bill_Id)
                        VALUES ('" + uid + "', '" + item.pid + "', '" + item.qty + "', '" + item.sub + "', 'PAID', GETDATE(), '" + billId + "')";
                    obj.Fn_Nonquery(insertOrder);
                }

                
                string updateCart = "UPDATE Crt_table SET Cardstatus='Inactive' WHERE User_Id='" + uid + "'";
                obj.Fn_Nonquery(updateCart);

                Response.Write("<script>alert('✅ Order placed successfully! Total Amount: ₹" + total + "'); window.location='Viewbills.aspx';</script>");
            }
            catch (Exception ex)
            {
                Label3.Text = "❌ Error: " + ex.Message;
            }
        }
    }
}
////           
//    }

//   











