using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.IO;
namespace project1
{
    public partial class WebForm6 : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        //SqlConnection con = new SqlConnection(@"server =LENOVO\SQLEXPRESS;database=Project11;Integrated security = true");

        protected void Page_Load(object sender, EventArgs e)
        {
            ////            if (!IsPostBack)
            ////            {
            ////                Bind_Grid();
            ////            }
            ////        }

            ////        public void Bind_Grid()
            ////        {
            ////            string sel = "SELECT * FROM Category_tables";
            ////            DataSet ds = obj.Fn_Dataset(sel);
            ////            GridView1.DataSource = ds;
            ////            GridView1.DataBind();
            ////        }

            ////        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
            ////        {
            ////            GridViewRow rw = GridView1.Rows[e.NewSelectedIndex];
            ////            Label3.Text = rw.Cells[3].Text;
            ////            Label4.Text = rw.Cells[4].Text;
            ////        }

            ////        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
            ////        {
            ////            int getid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            ////            string del = "DELETE FROM Category_tables WHERE Category_id=@id";
            ////            SqlParameter p = new SqlParameter("@id", getid);
            ////            obj.Fn_Nonquery(del, p);
            ////            Bind_Grid();
            ////        }

            ////        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
            ////        {
            ////            GridView1.EditIndex = e.NewEditIndex;
            ////            Bind_Grid();
            ////        }

            ////        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
            ////        {
            ////            GridView1.EditIndex = -1;
            ////            Bind_Grid();
            ////        }

            ////        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
            ////        {
            ////            int getid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            ////            // Use FindControl instead of Cell index for safety
            ////            TextBox txtName = (TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0];
            ////            TextBox txtDesc = (TextBox)GridView1.Rows[e.RowIndex].Cells[4].Controls[0];
            ////            FileUpload fileUpload = (FileUpload)GridView1.Rows[e.RowIndex].FindControl("FileUpload1");
            ////            Image imgPreview = (Image)GridView1.Rows[e.RowIndex].FindControl("imgPreview");

            ////            string imagePath = "";

            ////            // Handle image upload
            ////            if (fileUpload != null && fileUpload.HasFile)
            ////            {
            ////                string fileName = Path.GetFileName(fileUpload.FileName);
            ////                string folderPath = Server.MapPath("~/Image/");
            ////                if (!Directory.Exists(folderPath))
            ////                    Directory.CreateDirectory(folderPath);

            ////                string savePath = Path.Combine(folderPath, fileName);
            ////                fileUpload.SaveAs(savePath);

            ////                imagePath = "Image/" + fileName; // Save relative path in DB
            ////            }
            ////            else if (imgPreview != null)
            ////            {
            ////                // Retain old image
            ////                imagePath = imgPreview.ImageUrl;
            ////            }

            ////            // Update record
            ////            string updateQuery = @"
            ////                UPDATE Category_tables 
            ////                SET Category_name=@name, 
            ////                    Category_description=@desc, 
            ////                    Category_image=@img 
            ////                WHERE Category_id=@id";

            ////            SqlParameter[] prms = {
            ////                new SqlParameter("@name", txtName.Text),
            ////                new SqlParameter("@desc", txtDesc.Text),
            ////                new SqlParameter("@img", imagePath),
            ////                new SqlParameter("@id", getid)
            ////            };

            ////            obj.Fn_Nonquery(updateQuery, prms);

            ////            GridView1.EditIndex = -1;
            ////            Bind_Grid();
            ////        }
            ////    }
            ////}
            if (!IsPostBack)
            {
                Bind_Grid();
            }
        }

        public void Bind_Grid()
        {
            string sel = "select * from Category_tables";
            DataSet ds = obj.Fn_Dataset(sel);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            GridViewRow rw = GridView1.Rows[e.NewSelectedIndex];
            Label3.Text = rw.Cells[3].Text;
            Label4.Text = rw.Cells[4].Text;

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string del = "delete from Category_tables where category_id=" + getid;
            obj.Fn_Nonquery(del);
            Bind_Grid();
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
            try
            {
                int i = e.RowIndex;
                int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

                TextBox txtName = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
                TextBox txtDescription = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];

                FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
                Image imgPreview = (Image)GridView1.Rows[i].FindControl("imgPreview");

                string imagePath = "";

                // ✅ Step 1: Make sure Image folder exists
                string folderPath = Server.MapPath("~/Image/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // ✅ Step 2: Handle new image upload
                if (fileUpload != null && fileUpload.HasFile)
                {
                    string fileName = Path.GetFileName(fileUpload.FileName);
                    string savePath = Path.Combine(folderPath, fileName);

                    // Optional: overwrite protection (unique file name)
                    if (File.Exists(savePath))
                    {
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string ext = Path.GetExtension(fileName);
                        fileName = $"{nameWithoutExt}_{DateTime.Now.Ticks}{ext}";
                        savePath = Path.Combine(folderPath, fileName);
                    }

                    fileUpload.SaveAs(savePath);
                    imagePath = "Image/" + fileName; // relative path for DB
                }
                else if (imgPreview != null)
                {
                    // ✅ Keep existing image if no new upload
                    imagePath = imgPreview.ImageUrl;
                }

                // ✅ Step 3: Build SQL query safely
                string s;
                if (!string.IsNullOrEmpty(imagePath))
                {
                    s = "UPDATE Category_tables SET " +
                        "Category_name = '" + txtName.Text + "', " +
                        "Category_description = '" + txtDescription.Text + "', " +
                        "Category_image = '" + imagePath + "' " +
                        "WHERE Category_id = " + getid;
                }
                else
                {
                    s = "UPDATE Category_tables SET " +
                        "Category_name = '" + txtName.Text + "', " +
                        "Category_description = '" + txtDescription.Text + "' " +
                        "WHERE Category_id = " + getid;
                }

                // ✅ Step 4: Execute query
                obj.Fn_Nonquery(s);

                // ✅ Step 5: Exit edit mode & refresh
                GridView1.EditIndex = -1;
                Bind_Grid();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }
    }
}
//            int i = e.RowIndex;
//            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);

//            TextBox txtName = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
//            TextBox txtDiscription = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];

//            FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
//            Image imgPreview = (Image)GridView1.Rows[i].FindControl("imgPreview");

//            string imagePath = "";

//            // Save new image if uploaded
//            if (fileUpload != null && fileUpload.HasFile)
//            {
//                string fileName = System.IO.Path.GetFileName(fileUpload.FileName);
//                string savePath = Server.MapPath("~/Image/") + fileName;
//                fileUpload.SaveAs(savePath);
//                imagePath = "Image/" + fileName; // relative path to save in DB
//            }
//            else if (imgPreview != null)
//            {
//                // Keep old image if no new file
//                imagePath = imgPreview.ImageUrl;
//            }

//            string s;

//            if (imagePath != "")  // if user selected new image
//            {
//                s = "UPDATE Category_tables SET " +
//                    "Category_name = '" + txtName.Text + "', " +
//                    "Category_description = '" + txtDiscription.Text + "', " +
//                    "Category_image = '" + imagePath + "' " +
//                    "WHERE Category_id = " + getid;
//            }
//            else  // keep old image if no new image chosen
//            {
//                s = "UPDATE Category_tables SET " +
//                    "Category_name = '" + txtName.Text + "', " +
//                    "Category_description = '" + txtDiscription.Text + "' " +
//                    "WHERE Category_id = " + getid;
//            }

//            obj.Fn_Nonquery(s);

//            // Refresh GridView after update
//            Bind_Grid();

//            obj.Fn_Nonquery(s);

//            GridView1.EditIndex = -1;
//            Bind_Grid();
//        }

//    }
//}




