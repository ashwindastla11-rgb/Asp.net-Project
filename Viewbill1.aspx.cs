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
    public partial class Viewbill1 : System.Web.UI.Page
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
                LoadBillDetails();
            }
        }

        private void LoadBillDetails()
        {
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
        WHERE b.User_Id = '" + Session["uid"] + @"'
        ORDER BY b.Bill_Id DESC";

            SqlDataReader dr = obj.Fn_Reader(str);

            if (dr.Read())
            {
                Label1.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
                Label2.Text = dr["User_Name"].ToString();
                Label3.Text = dr["User_Email"].ToString();
                Label4.Text = dr["User_Phone"].ToString();
                Label5.Text = dr["User_Address"].ToString();
                Label6.Text = dr["TotalAmount"].ToString();
            }
            dr.Close();

            string query = "SELECT o.Order_Id, p.Product_name, o.Quantity, o.Sub_total " +
                           "FROM Order_table o " +
                           "INNER JOIN product_tabless p ON o.Product_Id = p.Product_id " +
                           "WHERE o.User_Id = '" + Session["uid"] + "'";
            DataSet ds = obj.Fn_Dataset(query);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }


            ////if (Session["uid"] == null)
            ////{
            ////    Response.Redirect("Login.aspx");
            ////    return;
            ////}

            //    if (!IsPostBack)
            //    {
            //        LoadBillDetails();
            //    }


            //private void LoadBillDetails()
            //{
            //    string billId = Session["Bill_Id"].ToString();

            //    // 1️⃣ Get Bill details + User info
            //    string str = @"
            //SELECT b.Bill_Id, b.BillDate, b.TotalAmount,
            //       u.Name AS User_Name, u.Email AS User_Email, u.Phone AS User_Phone, u.Address AS User_Address
            //FROM Bill1 b
            //INNER JOIN User_tables u ON b.User_Id = u.User_id
            //WHERE b.Bill_Id = " + billId;

            //    SqlDataReader dr = obj.Fn_Reader(str);
            //    if (dr.Read())
            //    {
            //        Label1.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
            //        Label2.Text = dr["User_Name"].ToString();
            //        Label3.Text = dr["User_Email"].ToString();
            //        Label4.Text = dr["User_Phone"].ToString();
            //        Label5.Text = dr["User_Address"].ToString();
            //        Label6.Text = dr["TotalAmount"].ToString();
            //    }
            //    dr.Close();

            //    // 2️⃣ Get only this bill’s products
            //    string query = @"
            //SELECT o.Order_Id, p.Product_name, o.Quantity, o.Sub_total
            //FROM Order_table o
            //INNER JOIN product_tabless p ON o.Product_Id = p.Product_id
            //WHERE o.Bill_Id = " + billId;
            //    DataSet ds = obj.Fn_Dataset(query);
            //    GridView1.DataSource = ds;
            //    GridView1.DataBind();
            //            string str = @"
            //SELECT TOP 1 
            //    b.Bill_Id,
            //    b.BillDate,
            //    b.TotalAmount,
            //    u.Name AS User_Name,
            //    u.Email AS User_Email,
            //    u.Phone AS User_Phone,
            //    u.Address AS User_Address
            //FROM Bill1 b
            //INNER JOIN User_tables u ON b.User_Id = u.User_id
            //WHERE b.User_Id = '" + Session["uid"] + @"'
            //ORDER BY b.Bill_Id DESC";

            //            SqlDataReader dr = obj.Fn_Reader(str);

            //            if (dr.Read())
            //            {
            //                Label1.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
            //                Label2.Text = dr["User_Name"].ToString();
            //                Label3.Text = dr["User_Email"].ToString();
            //                Label4.Text = dr["User_Phone"].ToString();
            //                Label5.Text = dr["User_Address"].ToString();
            //                Label6.Text = dr["TotalAmount"].ToString();
            //            }
            //            dr.Close();

            //
            // 2️⃣ Show all ordered items for that user




            //string query = @"
            //    SELECT 
            //        o.Order_Id, 
            //        p.Product_name, 
            //        o.Quantity, 
            //        o.Sub_total,
            //        CASE 
            //            WHEN o.Order_date = (
            //                SELECT MAX(Order_date) 
            //                FROM Order_table 
            //                WHERE User_Id = '" + Session["uid"] + @"'
            //            ) THEN 'Latest' 
            //            ELSE 'Previous' 
            //        END AS OrderType
            //    FROM Order_table o
            //    INNER JOIN product_tabless p 
            //        ON o.Product_id = p.Product_id
            //    WHERE o.User_Id = '" + Session["uid"] + @"'
            //    ORDER BY o.Order_Id DESC";

            //DataSet ds = obj.Fn_Dataset(query);
            //GridView1.DataSource = ds;
            //GridView1.DataBind();
            //            string orderQuery = @"
            //SELECT 
            //    o.Order_Id,
            //    p.Product_name,
            //    o.Quantity,
            //    o.Sub_total,
            //    CASE 
            //        WHEN o.Order_date = (
            //            SELECT MAX(Order_date) 
            //            FROM Order_table 
            //            WHERE User_Id = '" + Session["uid"] + @"'
            //        )
            //        THEN 'Latest' 
            //        ELSE 'Previous' 
            //    END AS OrderType
            //FROM Order_table o
            //INNER JOIN product_tabless p ON o.Product_id = p.Product_id
            //WHERE o.User_Id = '" + Session["uid"] + @"'
            //ORDER BY o.Order_Id DESC";

            //            DataSet ds = obj.Fn_Dataset(orderQuery);
            //            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            //            {
            //                GridView1.DataSource = ds;
            //                GridView1.DataBind();
            //            }
            //            else
            //            {
            //                GridView1.DataSource = null;
            //                GridView1.DataBind();
            //            }







            protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
            {
                if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
                {
                    string orderType = DataBinder.Eval(e.Row.DataItem, "OrderType").ToString();
                    if (orderType == "Latest")
                    {
                        e.Row.BackColor = System.Drawing.Color.LightGreen; // highlight latest orders
                    }
                }
            }
        }
    }

    

    

    

