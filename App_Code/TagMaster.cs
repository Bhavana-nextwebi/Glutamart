using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TagMaster
/// </summary>
public class TagMaster
{
    public TagMaster()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string TagName { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string PageTitle { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

    #region Admin TagMaster region

    /// <summary>
    /// Get all  TagMaster from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<TagMaster> GetAllTags(SqlConnection conGV)
    {
        List<TagMaster> categories = new List<TagMaster>();
        try
        {
            string query = "Select * from TagMaster where Status='Active' Order by TagName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new TagMaster()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  TagName = Convert.ToString(dr["TagName"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
        return categories;
    }

    /// <summary>
    /// Get a single  TagMaster for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">TagMaster Id</param>
    /// <returns>Get a single  TagMaster</returns>
    public static List<TagMaster> GetTagMaster(SqlConnection conGV, int id)
    {
        List<TagMaster> categories = new List<TagMaster>();
        try
        {
            string query = "Select * from TagMaster Where Status='Active' and Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    TagMaster cat = new TagMaster();
                    cat.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    cat.TagName = Convert.ToString(dt.Rows[0]["TagName"]);
                    cat.AddedIP = Convert.ToString(dt.Rows[0]["AddedIP"]);
                    cat.DisplayOrder = Convert.ToString(dt.Rows[0]["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dt.Rows[0]["DisplayOrder"]));
                    cat.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                    cat.MetaKeys = Convert.ToString(dt.Rows[0]["MetaKeys"]);
                    cat.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                    cat.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    cat.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    categories.Add(cat);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAmenity", ex.Message);
        }
        return categories;
    }

    /// <summary>
    /// Insert an TagMaster to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">TagMaster properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertTagMaster(SqlConnection conGV, TagMaster cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into TagMaster (DisplayOrder,TagName,MetaKeys,MetaDesc,PageTitle,AddedOn, AddedIP,Status) values(@DisplayOrder,@TagName,@MetaKeys,@MetaDesc,@PageTitle,@AddedOn, @AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@TagName", SqlDbType.NVarChar).Value = cat.TagName;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertTagMaster", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific TagMaster
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">TagMaster properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateTagMaster(SqlConnection conGV, TagMaster cat)
    {
        int result = 0;

        try
        {
            string query = "Update TagMaster Set DisplayOrder=@DisplayOrder, TagName=@TagName,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,PageTitle=@PageTitle, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@TagName", SqlDbType.NVarChar).Value = cat.TagName;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTagMaster", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific TagMaster order
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">TagMaster properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateTagMasterOrder(SqlConnection conGV, TagMaster cat)
    {
        int result = 0;

        try
        {
            string query = "Update TagMaster Set DisplayOrder=@DisplayOrder   Where TagName=@TagName";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder; 
                cmd.Parameters.AddWithValue("@TagName", SqlDbType.NVarChar).Value = cat.TagName; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateTagMaster", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific TagMaster (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">TagMaster properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteTagMaster(SqlConnection conGV, TagMaster cat)
    {
        int result = 0;

        try
        {
            string query = "Update TagMaster Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteTagMaster", ex.Message);
        }
        return result;
    }
    #endregion

}