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
    public partial class Editproductaspx : System.Web.UI.Page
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
            string sel = "select * from product_tabless ";
            DataSet ds = obj.Fn_Dataset(sel);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            GridViewRow rw = GridView1.Rows[e.NewSelectedIndex];
            Label1.Text = rw.Cells[5].Text;
            Label2.Text = rw.Cells[6].Text;
            Label3.Text = rw.Cells[7].Text;
            Label4.Text = rw.Cells[8].Text;
            Label5.Text = rw.Cells[9].Text;
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //int i = e.RowIndex;
            //int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            //string del = "delete from product_tabless where Product_id=" + getid;
            //obj.Fn_Nonquery(del);
            //Bind_Grid();
            try
            {
                int i = e.RowIndex;
                int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

                string del = "DELETE FROM product_tabless WHERE Product_id=" + getid;
                obj.Fn_Nonquery(del);

                Response.Write("<script>alert('Product deleted successfully!');</script>");
                Bind_Grid();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error while deleting: " + ex.Message + "');</script>");
            }
        }
    

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            
            try
            {
                int i = e.RowIndex;
                int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

                // Corrected cell indexes
                TextBox txtName = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
                TextBox txtDiscription = (TextBox)GridView1.Rows[i].Cells[7].Controls[0];
                TextBox txtprice = (TextBox)GridView1.Rows[i].Cells[8].Controls[0];
                TextBox txtstock = (TextBox)GridView1.Rows[i].Cells[10].Controls[0];

                FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
                Image imgPreview = (Image)GridView1.Rows[i].FindControl("imgPreview");

                string imagePath = "";

                if (fileUpload != null && fileUpload.HasFile)
                {
                    string fileName = System.IO.Path.GetFileName(fileUpload.FileName);
                    string savePath = Server.MapPath("~/Image/") + fileName;
                    fileUpload.SaveAs(savePath);
                    imagePath = "Image/" + fileName;
                }
                else if (imgPreview != null)
                {
                    imagePath = imgPreview.ImageUrl;
                }

                string s = "UPDATE product_tabless SET " +
                           "Product_name='" + txtName.Text + "', " +
                           "product_description='" + txtDiscription.Text + "', " +
                           "Product_price=" + txtprice.Text + ", " +
                           "Product_image='" + imagePath + "', " +
                           "Product_stock='" + txtstock.Text + "' " +
                           "WHERE Product_id=" + getid;

                obj.Fn_Nonquery(s);

                GridView1.EditIndex = -1;
                Bind_Grid();
                Response.Write("<script>alert('Product updated successfully!');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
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
    }
}
