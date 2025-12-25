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
    public partial class Account : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MultiView1.ActiveViewIndex = 0;
            }
        }

        protected void lnkAddAccount_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 0;
        }

        protected void lnkPayment_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 1;
        }

        // ✅ Check if Account Number already exists
        protected void txtAcctNumber_TextChanged(object sender, EventArgs e)
        {
            string check = "SELECT COUNT(*) FROM Account_Table WHERE Acct_Number='" + txtAcctNumber.Text + "'";
            string s = obj.Fn_Scalar(check);

            int count = 0;
            int.TryParse(s, out count);

            if (count > 0)
            {
                lblMsg.Text = "⚠️ Account already added!";
                btnAddAcct.Enabled = false;
            }
            else
            {
                lblMsg.Text = "";
                btnAddAcct.Enabled = true;
            }
        }

        protected void btnAddAcct_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["uid"] == null)
                {
                    lblMsg.Text = "⚠️ Please login first!";
                    return;
                }

                int uid = Convert.ToInt32(Session["uid"]);
                string ins = "INSERT INTO Account_Table(User_Id, Acct_Type, Bank_Name, Acct_Number, Balance_Amount) " +
                             "VALUES('" + uid + "','" + txtAcctType.Text + "','" + txtBankName.Text + "','" + txtAcctNumber.Text + "','" + txtBalance.Text + "')";

                obj.Fn_Nonquery(ins);
                lblMsg.Text = "✅ Account added successfully!";
            }
            catch (Exception ex)
            {
                lblMsg.Text = "❌ Error: " + ex.Message;
            }
        }

        //    try
        //    {
        //        if (Session["uid"] == null)
        //        {
        //            lblPayMsg.Text = "⚠️ Please login first!";
        //            return;
        //        }

        //        int uid = Convert.ToInt32(Session["uid"]);
        //        string acctNum = txtPayAcct.Text;
        //        string amount = txtAmount.Text;

        //        string ins = "INSERT INTO Payment_Tables(User_Id, Account_No, Amount, Pay_Date) " +
        //     "VALUES(" + uid + ", " + acctNum + ", " + amount + ", GETDATE())";

        //        int res = obj.Fn_Nonquery(ins);

        //        if (res > 0)
        //            lblPayMsg.Text = "✅ Payment Successful!";
        //        else
        //            lblPayMsg.Text = "❌ Payment Failed!";
        //    }
        //    catch (Exception ex)
        //    {
        //        lblPayMsg.Text = "❌ Error: " + ex.Message;
        //    }


        protected void txtPayAcct_TextChanged(object sender, EventArgs e)
        {
            string s = "SELECT COUNT(*) FROM Account_table WHERE Acct_Number='" + txtPayAcct.Text + "'";
            int count = Convert.ToInt32(obj.Fn_Scalar(s));

            if (count >= 1)
            {
                lblPayMsg.Text = "✔ Account Number Found";
                lblPayMsg.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblPayMsg.Text = "❌ Account Number Not Found!";
                lblPayMsg.ForeColor = System.Drawing.Color.Red;
                txtPayAcct.Text = "";
                txtPayAcct.Focus();
            }
        }
        protected void btnPay_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["uid"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                int userid = Convert.ToInt32(Session["uid"]);
                string accno = txtPayAcct.Text;

                // Call WCF
                ServiceReference1.ServiceClient obj = new ServiceReference1.ServiceClient();
                string result = obj.PayBill(accno, userid);

                lblPayMsg.Text = result;

                if (result == "Payment Successful")
                {
                    lblPayMsg.ForeColor = System.Drawing.Color.Green;
                    txtPayAcct.Text = "";
                }
                else
                {
                    lblPayMsg.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblPayMsg.Text = "Error: " + ex.Message;
                lblPayMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
    }





//            try
//            {
//                int uid = Convert.ToInt32(Session["uid"]);
//                string ins = "INSERT INTO Account_Table(User_Id, Acct_Type, Bank_Name, Acct_Number, Balance_Amount) " +
//                             "VALUES('" + uid + "','" + txtAcctType.Text + "','" + txtBankName.Text + "','" + txtAcctNumber.Text + "','" + txtBalance.Text + "')";

//                obj.Fn_Nonquery(ins);
//                lblMsg.Text = "✅ Account added successfully!";
//            }
//            catch (Exception ex)
//            {
//                lblMsg.Text = "❌ Error: " + ex.Message;
//            }
//        }
//    }
//}
