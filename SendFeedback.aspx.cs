using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;


namespace project1
{
    public partial class SendFeedback : System.Web.UI.Page
    {
        Class1 obj = new Class1();
       
            protected void Page_Load(object sender, EventArgs e)
            {
            }
            protected void btnSend_Click(object sender, EventArgs e)
            {


                SendEmail2(
                      "Ashwin",                       
                      "ashwindas.tla11@gmail.com",      
                      "daie tqlk bivk cfgt",        
                      "elamaran",                     
                      "elamaran.cse21@mamcet.com",    
                      txtSubject.Text,              
                      txtBody.Text                  
                   );

                
                string s = "UPDATE Feedback_table  SET Reply_msg = '" + txtBody.Text + "',Fb_status = 1, Date = GETDATE()  WHERE Fb_id = '" + Session["fid"] + "'";
                //    string q = "INSERT INTO Feedback_table (User_Id, Fb_msg, Reply_msg, Date, Fb_status)  VALUES('" + Session["uid"] + "', '" + txtMsg.Text + "', '', GETDATE(), 0)";

                int i = obj.Fn_Nonquery(s);

                if (i == 1)
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "Successfully Sent!";
                }
            }
            public static void SendEmail2(
        string yourName,
        string yourGmailUserName,
        string yourGmailPassword,
        string toName,
        string toEmail,
        string subject,
        string body)
            {
                try
                {
                    MailAddress fromAddress = new MailAddress(yourGmailUserName, yourName);
                    MailAddress toAddress = new MailAddress(toEmail, toName);

                    MailMessage message = new MailMessage(fromAddress, toAddress);
                    message.Subject = subject;
                    message.Body = body;
                    message.IsBodyHtml = true;
                    message.BodyEncoding = Encoding.UTF8;

                    SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                    client.EnableSsl = true;

                    
                    client.UseDefaultCredentials = false;

                    client.Credentials = new NetworkCredential(yourGmailUserName, yourGmailPassword);

                    client.Send(message);
                }
                catch (Exception ex)
                {
                    throw new Exception("Email send failed:" + ex.Message, ex);
                }
            }
        }
    }
