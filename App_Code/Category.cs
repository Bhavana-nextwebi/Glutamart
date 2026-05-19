using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Category
/// </summary>
public class Category
{
    public Category()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; }
    public string CategoryName { get; set; }
    public string FullDesc { get; set; }
    public string DisplayHome { get; set; }
    public string CatType { get; set; } 
    public int DisplayOrder { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string PageTitle { get; set; }
    public string CCount { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string ImageUrl { get; set; }

    #region Admin category region

    /// <summary>
    /// Get all  category from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Category> GetAllCategory(SqlConnection conGV)
    {
        List<Category> categories = new List<Category>();
        try
        {
            string query = "Select * from Category where Status='Active' Order by CategoryName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Category()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryName = Convert.ToString(dr["CategoryName"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]), 
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  DisplayHome = Convert.ToString(dr["DisplayHome"]),
                                  DisplayOrder = Convert.ToString(dr["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["DisplayOrder"])),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"]),
                                  ImageUrl = Convert.ToString(dr["ImageUrl"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
        return categories;
    }

    public static List<Category> GetAllCategoryWithCount(SqlConnection conGV)
    {
        List<Category> categories = new List<Category>();
        try
        {
            string query = "Select *,(Select Count(id) from ProductDetails where Category like '%'+Category.CategoryName+'%' and Status='Active') as cCount from Category where Status='Active' Order by CategoryName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                categories = (from DataRow dr in dt.Rows
                              select new Category()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  CategoryName = Convert.ToString(dr["CategoryName"]),
                                  CCount = Convert.ToString(dr["cCount"]),
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCategory", ex.Message);
        }
        return categories;
    }

    /// <summary>
    /// Get a single  category for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Category Id</param>
    /// <returns>Get a single  category</returns>
    public static List<Category> GetCategory(SqlConnection conGV, string catg)
    {
        List<Category> categories = new List<Category>();
        try
        {
            decimal ids = 0;
            decimal.TryParse(catg, out ids);
            string query = "Select * from Category Where Status='Active' and (Id=@Id or CategoryName=@CategoryName)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = ids;
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = catg;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Category cat = new Category();
                    cat.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    cat.CategoryName = Convert.ToString(dt.Rows[0]["CategoryName"]);
                  //  cat.CatType = Convert.ToString(dt.Rows[0]["CatType"]);
                    cat.FullDesc = Convert.ToString(dt.Rows[0]["FullDesc"]);
                    cat.PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]);
                    cat.MetaKeys = Convert.ToString(dt.Rows[0]["MetaKeys"]);
                    cat.MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]);
                    cat.DisplayHome = Convert.ToString(dt.Rows[0]["DisplayHome"]);
                    cat.DisplayOrder = Convert.ToString(dt.Rows[0]["DisplayOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dt.Rows[0]["DisplayOrder"]));

                    cat.AddedIP = Convert.ToString(dt.Rows[0]["AddedIP"]);
                    cat.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    cat.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    cat.ImageUrl = Convert.ToString(dt.Rows[0]["ImageUrl"]);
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
    /// Insert an category to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertCategory(SqlConnection conGV, Category cat)
    {
        int result = 0;

        try
        {
            string query = "Insert Into Category (FullDesc,DisplayHome,DisplayOrder,CategoryName,PageTitle,MetaKeys,MetaDesc,AddedOn, AddedIP,Status,ImageUrl) values(@FullDesc,@DisplayHome,@DisplayOrder,@CategoryName,@PageTitle,@MetaKeys,@MetaDesc,@AddedOn, @AddedIP,@Status,@ImageUrl) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = cat.CategoryName;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
              //  cmd.Parameters.AddWithValue("@CatType", SqlDbType.NVarChar).Value = cat.CatType;
                cmd.Parameters.AddWithValue("@DisplayHome", SqlDbType.NVarChar).Value = cat.DisplayHome;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;

                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@ImageUrl", SqlDbType.NVarChar).Value = cat.ImageUrl;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateCategory(SqlConnection conGV, Category cat)
    {
        int result = 0;

        try
        {
            string query = "Update Category Set  FullDesc=@FullDesc, CategoryName=@CategoryName,DisplayHome=@DisplayHome,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc, AddedOn=@AddedOn, AddedIP=@AddedIP,ImageUrl=@ImageUrl Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = cat.Id;
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = cat.CategoryName;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = cat.PageTitle;
                cmd.Parameters.AddWithValue("@DisplayHome", SqlDbType.NVarChar).Value = cat.DisplayHome;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = cat.FullDesc;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = cat.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = cat.MetaDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cat.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = cat.AddedIP;
                cmd.Parameters.AddWithValue("@ImageUrl", SqlDbType.NVarChar).Value = cat.ImageUrl;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCategory", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific category order
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateCategoryOrder(SqlConnection conGV, Category cat)
    {
        int result = 0;

        try
        {
            string query = "Update Category Set DisplayOrder=@DisplayOrder Where CategoryName=@CategoryName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                cmd.Parameters.AddWithValue("@CategoryName", SqlDbType.NVarChar).Value = cat.CategoryName;
                cmd.Parameters.AddWithValue("@DisplayOrder", SqlDbType.NVarChar).Value = cat.DisplayOrder; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCategoryOrder", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific category (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Category properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteCategory(SqlConnection conGV, Category cat)
    {
        int result = 0;

        try
        {
            string query = "Update Category Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCategory", ex.Message);
        }
        return result;
    }
    #endregion

}