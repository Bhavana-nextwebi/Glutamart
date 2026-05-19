using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AppSettings
/// </summary>
public class AppSettings
{
    public AppSettings()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; }
    public string ShippingFee { get; set; }
    public string SameDayShippingFee { get; set; }
    public DateTime AddedOn { get; set; }

    /// <summary>
    /// Retrieve application settings
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>application settings</returns>
    public static AppSettings GetAppSettings(SqlConnection conGV)
    {
        AppSettings setin = new AppSettings();
        try
        {
            string query = "Select * from Settings";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    setin.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    setin.ShippingFee = Convert.ToString(dt.Rows[0]["ShippingFee"]);
                    setin.SameDayShippingFee = Convert.ToString(dt.Rows[0]["SameDayShippingFee"]);
                    setin.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));

                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAppSettings", ex.Message);
        }
        return setin;
    }

    public static int InsertAppSettings(SqlConnection conGV, AppSettings app)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Settings (ShippingFee,SameDayShippingFee,AddedOn) values(@ShippingFee,SameDayShippingFee,@AddedOn) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SameDayShippingFee", SqlDbType.NVarChar).Value = app.SameDayShippingFee;
                cmd.Parameters.AddWithValue("@ShippingFee", SqlDbType.NVarChar).Value = app.ShippingFee;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = app.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertAppSettings", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update application settings
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">app settings properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateAppSettings(SqlConnection conGV, AppSettings app)
    {
        int result = 0;

        try
        {
            string query = "Update Settings Set ShippingFee=@ShippingFee,SameDayShippingFee=@SameDayShippingFee, AddedOn=@AddedOn ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@SameDayShippingFee", SqlDbType.NVarChar).Value = app.SameDayShippingFee;
                cmd.Parameters.AddWithValue("@ShippingFee", SqlDbType.NVarChar).Value = app.ShippingFee;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = app.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateAppSettings", ex.Message);
        }
        return result;
    }
}