using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_view_prod_enq : System.Web.UI.Page
{
    SqlConnection conGV = new SqlConnection(ConfigurationManager.ConnectionStrings["conGV"].ConnectionString);
    public string strZipcodes = "", strUKey = "", strAllRow="";
    protected void Page_Load(object sender, EventArgs e)
    {
        GetAllProductEnq();
    }

    public void GetAllProductEnq()
    {
        try
        {
            
            strAllRow = "";
            string query = "Select * from ProdEnq order by id desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                int i = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    strAllRow += @"<tr>
                                                <td>" + (i + 1) + @"</td>
<td>" + (Convert.ToDateTime(dr["AddedOn"]).ToString("dd/MMM/yyyy")) + @"</td>
                                                <td>" + dr["name_"] + @"</td>
<td>" + dr["number"] + @"</td> 
<td>" + dr["email"] + @"</td> 
<td>" + dr["messg"] + @"</td> 
<td>" + dr["prod"] + @"</td>
<td>" + dr["url_"] + @"</td>
                                                
                                                

                                            </tr>";
                    i++;
                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductEnq", ex.Message);
        }
    }
}