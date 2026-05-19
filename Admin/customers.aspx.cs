using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_customers : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strUsers = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            BindCustomers();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Page_Load", ex.Message);
        }
    }

    public void BindCustomers()
    {
        try
        {
            strUsers = "";
            List<UserDetails> users = UserDetails.GetAllCustomers(conGV);
            int i = 0;
            foreach (UserDetails details in users)
            {
                string sts = details.Status, stsN = "";
                if (sts == "Blocked")
                {
                    stsN = "<a id='" + details.UserGuid + @"' class='badge badge-danger text-white'>Blocked</a>";
                }
                else if (sts == "Verified")
                {
                    stsN = "<a id='" + details.UserGuid + @"' class='badge badge-success text-white'>Verified</a>";
                }
                else
                {
                    stsN = "<a id='" + details.UserGuid + @"' class='badge badge-warning text-white'>Unverified</a>";
                }

                strUsers += @"<tr>
                                                <td>" + (i + 1) + @"</td>
                                                <td><a href='javascript:void();' data-placement='top' title='' data-original-title='View Profile Details' class='bs-tooltip text-info viewUser' data-status='" + details.Status + @"' data-id='" + details.UserGuid + @"' ><b>" + details.FirstName + @" " + details.LastName + @"</b></td>
  <td>" + details.ContactNo + @"</td> 
<td>" + details.EmailId + @"</td>
 <td>" + details.DOB + @"</td> 
 <td>" + stsN + @"</td>
 <td><a href='javascript:void();' data-placement='top' title='' data-original-title='Last Login Date : " + details.LastLoggedIn.ToString("MMM dd, yyyy HH:mm tt") + @"' class='bs-tooltip '  >" + details.AddedDateTime.ToString("MMM dd, yyyy HH:mm tt") + @"</a></td> 
 <td><a href='javascript:void();' data-placement='top' title='' data-original-title='Last Logged Ip : " + details.LastLoggedIp + @"' class='bs-tooltip '  >" + details.AddedIP + @"</a></td>
                                               
                                            </tr>";
                i++;

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindCustomers", ex.Message);
        }
    }


    [WebMethod(EnableSession = true)]
    public static UserDetailAdmin BindCustomerDetails(string id)
    {
        UserDetailAdmin details_ = new UserDetailAdmin();
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            UserDetails ud = UserDetails.GetLoggedUser(conGV, id).FirstOrDefault();
            if (ud != null)
            {
                int x = ud.Address.Count();
                details_ = new UserDetailAdmin
                {
                    UserGuid = ud.UserGuid,
                    UserName = ud.FirstName + " " + ud.LastName,
                    Email = ud.EmailId,
                    Contact = ud.ContactNo,
                    Gender = ud.Title,
                    Company = x > 0 ? ud.Address[0].Company : "",
                    City = x > 0 ? ud.Address[0].City : "",
                    DOB = ud.DOB,
                    Status = ud.Status,
                    AddressCity = x > 0 ? ud.Address[0].City : "",
                    AddressCountry = x > 0 ? ud.Address[0].Country : "",
                    AddressLine1 = x > 0 ? ud.Address[0].AddressLine1 : "",
                    AddressLine2 = x > 0 ? ud.Address[0].AddressLine2 : "",
                    AddressContact = x > 0 ? ud.Address[0].Mobile : "",
                    AddressName = x > 0 ? ud.Address[0].FirstName + " " + ud.Address[0].LastName : "",
                    AddressZip = x > 0 ? ud.Address[0].Zip : ""
                };
            }

        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return details_;
    }


    [WebMethod(EnableSession = true)]
    public static string ChangeUserStatus(string id, string sts)
    {
        string retSts = "";
        try
        {
            SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
            UserDetails ud = UserDetails.GetLoggedUser(conGV, id).FirstOrDefault();
            if (ud != null)
            {
                string status = sts == "Block" ? "Blocked" : "Verified";
                int x = UserDetails.ChangeUserStatusAdmin(conGV, id, status);
                if (x > 0)
                {
                    retSts = status;
                }
            }

        }
        catch (Exception ex)
        {

            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Delete", ex.Message);
        }
        return retSts;
    }
}