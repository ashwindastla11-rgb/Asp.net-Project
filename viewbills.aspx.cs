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
    public partial class viewbills : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind_Bill();
            }
        }
        void Bind_Bill()
        {
            try
            {
              
                if (Session["uid"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                string uid = Session["uid"].ToString();

                
                string str = @"
                    SELECT TOP 1 
                        b.Bill_Id,
                        b.BillDate,
                        b.TotalAmount,
                        u.Name AS User_Name,
                        u.Email AS User_Email,
                        u.Phone AS User_Phone,
                        u.Address AS User_Address
                    FROM Bill1 b
                    INNER JOIN User_tables u ON b.User_Id = u.User_id
                    WHERE b.User_Id = '" + uid + @"'
                    ORDER BY b.Bill_Id DESC";

                SqlDataReader dr = obj.Fn_Reader(str);

                if (dr.Read())
                {
                    Label1.Text = dr["User_Name"].ToString();
                    Label2.Text = dr["User_Email"].ToString();
                    Label3.Text = dr["User_Phone"].ToString();
                    Label4.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
                    Label5.Text = dr["Bill_Id"].ToString();
                    Label6.Text = "Paid"; 
                }
                else
                {
                    Label7.Text = "No recent bill found!";
                    dr.Close();
                    return;
                }

                dr.Close();

                
                string query = @"
SELECT 
    b.Bill_Id AS [Bill Number],
    b.BillDate AS [Bill Date],
    p.Product_name AS [Product Name],
    o.Quantity,
    o.Sub_total AS [Subtotal]
FROM Bill1 b
INNER JOIN Order_table o ON b.Bill_Id = o.Bill_Id
INNER JOIN product_tabless p ON o.Product_Id = p.Product_id
WHERE b.User_Id = '" + uid + @"'
ORDER BY b.Bill_Id DESC";



                DataSet ds = obj.Fn_Dataset(query);
                GridView1.DataSource = ds;
                GridView1.DataBind();

                
                decimal total = 0;
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    total += Convert.ToDecimal(row["Subtotal"]);
                }
                Label7.Text = "₹" + total.ToString("0.00");


            }
            catch (Exception ex)
            {
                Label7.Text = "⚠️ Error: " + ex.Message;
            }
        }
    }
}


////            if (Session["uid"] == null)
////            {
////                Response.Redirect("login.aspx"); // avoid null session crash
////                return;
////            }

////            // 🧾 Get latest bill details for user
////            string str = @"
////                SELECT TOP 1 
////                    b.Bill_Id,
////                    b.BillDate,
////                    b.TotalAmount,
////                    u.Name AS User_Name,
////                    u.Email AS User_Email,
////                    u.Phone AS User_Phone,
////                    u.Address AS User_Address
////                FROM Bill1 b
////                INNER JOIN User_tables u ON b.User_Id = u.User_id
////                WHERE b.User_Id = '" + Session["uid"] + @"'
////                ORDER BY b.Bill_Id DESC";

////            SqlDataReader dr = obj.Fn_Reader(str);

////            if (dr.Read())
////            {
////                Label1.Text = dr["User_Name"].ToString();
////                Label2.Text = dr["User_Email"].ToString();
////                Label3.Text = dr["User_Phone"].ToString();
////                Label4.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
////                Label5.Text = dr["Bill_Id"].ToString();
////                Label6.Text = "Paid"; // or fetch from DB if available
////                Label7.Text = "₹" + dr["TotalAmount"].ToString();
////            }
////            dr.Close();

////            // 🛒 Order details
////            string query = @"
////                SELECT 
////                    p.Product_name AS [Product Name], 
////                    o.Quantity, 
////                    o.Sub_total AS [Subtotal]
////                FROM Order_table o 
////                INNER JOIN product_tabless p ON o.Product_Id = p.Product_id 
////                WHERE o.User_Id = '" + Session["uid"] + "'";

////            DataSet ds = obj.Fn_Dataset(query);
////            GridView1.DataSource = ds;
////            GridView1.DataBind();
////        }
////    }
////}






////       


//            


