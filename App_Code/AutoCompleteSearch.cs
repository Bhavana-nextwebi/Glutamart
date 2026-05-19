using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AutoCompleteSearch
/// </summary>
public class AutoCompleteSearch
{
    public AutoCompleteSearch()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string value { get; set; }
    public string category { get; set; }
    public string label { get; set; }
    public string surl { get; set; }
    public string imgurl { get; set; }


    public static List<AutoCompleteSearch> GetSearchedProduct(SqlConnection conGV, string para)
    {
        List<AutoCompleteSearch> slp = new List<AutoCompleteSearch>();
        try
        { 
            SqlCommand cmd = new SqlCommand("Select top 12 * from ProductDetails where (ProductName like '%'+@para+'%' or Category like '%'+@para+'%') and Status != 'Deleted'  ", conGV);
            cmd.Parameters.AddWithValue("@para", SqlDbType.NVarChar).Value = para;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable ds = new DataTable();
            da.Fill(ds);
            if (ds.Rows.Count > 0)
            {
                foreach (DataRow row in ds.Rows)
                {
                    
                    AutoCompleteSearch fp1 = new AutoCompleteSearch();
                    fp1.value = Convert.ToString(row["id"]);
                    fp1.category = Convert.ToString(row["Category"]);
                    fp1.imgurl = Convert.ToString(row["ThumbImage"]);
                    fp1.label = Convert.ToString(row["ProductName"]);
                    fp1.surl = "/shop/" + CommonModel.seourl(row["ProductUrl"].ToString());
                    slp.Add(fp1);
                }
            }
            else
            {
                AutoCompleteSearch fp1 = new AutoCompleteSearch();
                fp1.value = "";
                fp1.category = "";
                fp1.imgurl = "";
                fp1.label = "No results found. click here to request the product";
                fp1.surl = "/contact-us.aspx";
                slp.Add(fp1);
            }
        }
        catch (Exception es)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AutoComplete", es.Message);
        }
        return slp;
    }


}