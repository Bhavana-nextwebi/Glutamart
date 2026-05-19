using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_view_contact_request : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strContact = "", strUKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllContactRequest();

    }

    public void GetAllContactRequest()
    {
        try
        {
            strContact = "";
            List<Contact> contacts = Contact.GetAllContact(conGV);
            int i = 0;
            foreach (Contact con in contacts)
            {
                strContact += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td>" + con.UserName + @"</td>
<td>" + con.EmailId + @"</td>
<td><a href='javascript:void(0);' class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='" + con.Comments + @"'>" + con.Subjects + @"</a></td>

                                                <td>" + con.AddedOn.ToString("dd/MMM/yyyy") + @"</td>
                                                <td class='text-center'> 
                                                       <a href='javascript:void(0);' class='bs-tooltip deleteItem warning confirm' data-id='" + con.Id + @"' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>
                                                        <svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>
                                                </td>

                                            </tr>";
                i++;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContactRequest", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static string Delete(string id)
    {
        string x = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            Contact cat = new Contact();
            cat.Id = Convert.ToInt32(id);
            cat.AddedOn = TimeStamps.UTCTime();
            int exec = Contact.DeleteContact(conGV, cat);
            if (exec > 0)
            {
                x = "Success";
            }
            else
            {
                x = "W";
            }

        }
        catch (Exception ex)
        {
            x = ex.Message;
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return x;
    }
}