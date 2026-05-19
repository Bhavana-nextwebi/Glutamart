using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class kontakt : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ToString());
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please Wait...'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                Contact request = new Contact();  
                request.UserName = txtName.Text;
                request.EmailId = txtEmail.Text;
                request.Subjects = txtSubject.Text;
                request.Comments = txtMessage.Text ;  
                request.AddedIp = CommonModel.IPAddress();
                request.AddedOn = TimeStamps.UTCTime();
                request.Status = "Active";
                Emails.ContactRequest1(request);
                int exec = Contact.InsertContact(conGV, request);

                if (exec > 0)
                {
                    txtName.Text = txtEmail.Text = txtMessage.Text = txtSubject.Text =  "";
 
                    lblStatus.Text = "Contact request successfully sent. The team will reach you shortly.";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else
                {
                    lblStatus.Text = "There is a problem. Please try again after some time.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "There is a problem. Please try again after some time.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnSubmit_Click", ex.Message);
        }
    }
}