using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ZipCode
/// </summary>
public class ZipCode
{


    public int Id { get; set; }
    public string ZCode { get; set; }
    public string ShippingCharge { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

    #region Admin ZipCode region

    /// <summary>
    /// Get all  zip from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ZipCode> GetAllZipCode(SqlConnection conGV, string zip)
    {
        List<ZipCode> zips = new List<ZipCode>();
        try
        {
            string query = "Select * from ZipCode where Status='Active' and (@zip='' or ZCode=@zip) Order by ZCode ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@zip", SqlDbType.NVarChar).Value = zip;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                zips = (from DataRow dr in dt.Rows
                          select new ZipCode()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ZCode = Convert.ToString(dr["ZCode"]),
                              ShippingCharge = Convert.ToString(dr["ShippingCharge"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              AddedIP = Convert.ToString(dr["AddedIP"]),
                              Status = Convert.ToString(dr["Status"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllZipCode", ex.Message);
        }
        return zips;
    }
     
    /// <summary>
    /// Get a single  zip for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">zip Id</param>
    /// <returns>Get a single  zip</returns>
    public static List<ZipCode> GetZipCode(SqlConnection conGV, string code)
    {
        List<ZipCode> zips = new List<ZipCode>();
        try
        {
            decimal ids = 0;
            decimal.TryParse(code, out ids);

            string query = "Select * from ZipCode Where Status='Active' and (Id=@Id or ZCode=@ZCode)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = ids;
                cmd.Parameters.AddWithValue("@ZCode", SqlDbType.NVarChar).Value = code;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    ZipCode zip = new ZipCode();
                    zip.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    zip.ZCode = Convert.ToString(dt.Rows[0]["ZCode"]);
                    zip.ShippingCharge = Convert.ToString(dt.Rows[0]["ShippingCharge"]);
                    zip.AddedIP = Convert.ToString(dt.Rows[0]["AddedIP"]);
                    zip.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    zip.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    zips.Add(zip);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetZipCode", ex.Message);
        }
        return zips;
    }

    /// <summary>
    /// Insert an zip to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">ZipCode properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertZipCode(SqlConnection conGV, ZipCode zip)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ZipCode (ZCode,ShippingCharge,AddedOn, AddedIP,Status) values(@ZCode,@ShippingCharge,@AddedOn, @AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ZCode", SqlDbType.NVarChar).Value = zip.ZCode;
                cmd.Parameters.AddWithValue("@ShippingCharge", SqlDbType.NVarChar).Value = zip.ShippingCharge;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = zip.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = zip.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertZipCode", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific zip
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">zip properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateZipCode(SqlConnection conGV, ZipCode zip)
    {
        int result = 0;

        try
        {
            string query = "Update ZipCode Set ZCode=@ZCode, AddedOn=@AddedOn,ShippingCharge=@ShippingCharge, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = zip.Id;
                cmd.Parameters.AddWithValue("@ZCode", SqlDbType.NVarChar).Value = zip.ZCode;
                cmd.Parameters.AddWithValue("@ShippingCharge", SqlDbType.NVarChar).Value = zip.ShippingCharge;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = zip.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = zip.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateZipCode", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific zip (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">zip properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteZipCode(SqlConnection conGV, ZipCode zip)
    {
        int result = 0;

        try
        {
            string query = "Update ZipCode Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = zip.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = zip.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = zip.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteZipCode", ex.Message);
        }
        return result;
    }
    #endregion
}