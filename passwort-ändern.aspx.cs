using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class passwort_ändern : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        btnSubmit.Attributes.Add("onclick", " this.disabled = 'true';this.value='Please wait..'; " + ClientScript.GetPostBackEventReference(btnSubmit, null) + ";");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        lblStatus.Visible = true;
        try
        {
            if (Page.IsValid)
            {
                UserDetails inputs = new UserDetails();
                inputs.UserGuid = Request.Cookies["mp_i"].Value;
                inputs.Password = txtOld.Text.Trim();
                string logins = UserDetails.ChangePassword(conGV, inputs, txtNew.Text.Trim());
                if (logins == "Success")
                {
                    lblStatus.Text = "das Passwort wurde erfolgreich geändert";
                    lblStatus.Attributes.Add("class", "alert alert-success");
                }
                else if (logins == "MisMatch")
                {
                    lblStatus.Text = "Aktuelles Passwort falsch.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
                else if (logins == "Error")
                {
                    lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
                else
                {
                    lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
                    lblStatus.Attributes.Add("class", "alert alert-danger");
                }
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.";
            lblStatus.Attributes.Add("class", "alert alert-danger");
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "btnLogin_Click", ex.Message);
        }
    }

}