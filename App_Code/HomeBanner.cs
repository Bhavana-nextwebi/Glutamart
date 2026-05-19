using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for HomeBanner
/// </summary>
public class HomeBanner
{
    public HomeBanner()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string BannerType { get; set; }
    public string BannerTitle { get; set; }
    public string BannerImage { get; set; }
    public string BannerLink { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

    #region Admin HomeBanner region

    /// <summary>
    /// Get all  HomeBanner from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<HomeBanner> GetHomePageBanners(SqlConnection conGV)
    {
        List<HomeBanner> banners = new List<HomeBanner>();
        try
        {
            string query = "Select * from HomeBanner where Status='Active' ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                banners = (from DataRow dr in dt.Rows
                              select new HomeBanner()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  BannerImage = Convert.ToString(dr["BannerImage"]),
                                  BannerType = Convert.ToString(dr["BannerType"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  BannerLink = Convert.ToString(dr["BannerLink"]),
                                  BannerTitle = Convert.ToString(dr["BannerTitle"]) , 
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetHomePageBanners", ex.Message);
        }
        return banners;
    }


    /// <summary>
    /// Insert an HomeBanner to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="banner">HomeBanner properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertHomeBanner(SqlConnection conGV, HomeBanner banner)
    {
        int result = 0;

        try
        {
            string query = "Insert Into HomeBanner (BannerType,BannerTitle,BannerLink,BannerImage,AddedOn, AddedIP,Status) values(@BannerType,@BannerTitle,@BannerLink,@BannerImage,@AddedOn, @AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                cmd.Parameters.AddWithValue("@BannerTitle", SqlDbType.NVarChar).Value = banner.BannerTitle;
                cmd.Parameters.AddWithValue("@BannerLink", SqlDbType.NVarChar).Value = banner.BannerLink;
                cmd.Parameters.AddWithValue("@BannerImage", SqlDbType.NVarChar).Value = banner.BannerImage;
                cmd.Parameters.AddWithValue("@BannerType", SqlDbType.NVarChar).Value = banner.BannerType;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = banner.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = banner.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertHomeBanner", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific HomeBanner
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="banner">HomeBanner properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateHomeBanner(SqlConnection conGV, HomeBanner banner)
    {
        int result = 0;

        try
        {
            string query = "Update HomeBanner Set BannerTitle=@BannerTitle,BannerType=@BannerType, BannerLink=@BannerLink,BannerImage=@BannerImage, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = banner.Id;
                cmd.Parameters.AddWithValue("@BannerType", SqlDbType.NVarChar).Value = banner.BannerType;
                cmd.Parameters.AddWithValue("@BannerTitle", SqlDbType.NVarChar).Value = banner.BannerTitle;
                cmd.Parameters.AddWithValue("@BannerLink", SqlDbType.NVarChar).Value = banner.BannerLink;
                cmd.Parameters.AddWithValue("@BannerImage", SqlDbType.NVarChar).Value = banner.BannerImage;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = banner.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = banner.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateHomeBanner", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific HomeBanner (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">HomeBanner properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteHomeBanner(SqlConnection conGV, HomeBanner banner)
    {
        int result = 0;

        try
        {
            string query = "Update HomeBanner Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = banner.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = banner.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = banner.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteHomeBanner", ex.Message);
        }
        return result;
    }
    #endregion
}