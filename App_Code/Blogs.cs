using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Blogs
/// </summary>
public class Blogs
{
    public Blogs()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string BlogName { get; set; }
    public string BlogUrl { get; set; }
    public DateTime PostedOn { get; set; }
    public string PostedBy { get; set; }
    public string ShortDesc { get; set; }
    public string FullDesc { get; set; }
    public string BlogImg { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string PageTitle { get; set; }


    #region Blog region

    /// <summary>
    /// Get all  Blogs from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Blogs> GetAllBlog(SqlConnection conGV)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from AddBlogs where Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                              select new Blogs()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  BlogImg = Convert.ToString(dr["BlogImg"]),
                                  BlogName = Convert.ToString(dr["BlogName"]),
                                  BlogUrl = Convert.ToString(dr["BlogUrl"]),
                                  FullDesc = Convert.ToString(dr["FullDesc"]),
                                  MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                  MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                  PageTitle = Convert.ToString(dr["PageTitle"]),
                                  PostedBy = Convert.ToString(dr["PostedBy"]),
                                  PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                                  ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllBlog", ex.Message);
        }
        return blogs;
    }

    /// <summary>
    /// Get a single  blog for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Blog Id</param>
    /// <returns>Get a single blog</returns>
    public static List<Blogs> GetBlog(SqlConnection conGV, int id)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from AddBlogs Where Status='Active' and Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogImg = Convert.ToString(dr["BlogImg"]),
                             BlogName = Convert.ToString(dr["BlogName"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             MetaKeys = Convert.ToString(dr["MetaKeys"]),
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             PostedBy = Convert.ToString(dr["PostedBy"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            } 
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlog", ex.Message);
        }
        return blogs;
    }

    /// <summary>
    /// Get a single  blog for a partcular blog name or blog url
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Blog Id</param>
    /// <returns>Get a single blog</returns>
    public static List<Blogs> GetBlogByName(SqlConnection conGV, string blog)
    {
        List<Blogs> blogs = new List<Blogs>();
        try
        {
            string query = "Select * from AddBlogs Where Status='Active' and (BlogUrl=@BlogUrl or BlogName=@BlogName)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                blogs = (from DataRow dr in dt.Rows
                         select new Blogs()
                         {
                             Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                             BlogImg = Convert.ToString(dr["BlogImg"]),
                             BlogName = Convert.ToString(dr["BlogName"]), 
                             MetaKeys = Convert.ToString(dr["MetaKeys"]), 
                             MetaDesc = Convert.ToString(dr["MetaDesc"]),
                             PageTitle = Convert.ToString(dr["PageTitle"]),
                             BlogUrl = Convert.ToString(dr["BlogUrl"]),
                             FullDesc = Convert.ToString(dr["FullDesc"]),
                             PostedBy = Convert.ToString(dr["PostedBy"]),
                             PostedOn = Convert.ToDateTime(Convert.ToString(dr["PostedOn"])),
                             ShortDesc = Convert.ToString(dr["ShortDesc"]),
                             AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                             AddedIP = Convert.ToString(dr["AddedIP"]),
                             Status = Convert.ToString(dr["Status"])
                         }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBlog", ex.Message);
        }
        return blogs;
    }

    /// <summary>
    /// Insert an blog to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows excuted</returns>
    public static int WriteBlog(SqlConnection conGV, Blogs blog)
    {
        int result = 0;

        try
        {
            string query = "Insert Into AddBlogs (BlogName,BlogUrl, PostedOn,PostedBy,ShortDesc,FullDesc,MetaKeys,MetaDesc,PageTitle,BlogImg,AddedOn,AddedIP,Status) values(@BlogName,@BlogUrl, @PostedOn,@PostedBy,@ShortDesc,@FullDesc,@MetaKeys,@MetaDesc,@PageTitle,@BlogImg,@AddedOn,@AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog.BlogName;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog.BlogUrl;
                cmd.Parameters.AddWithValue("@PostedOn", SqlDbType.NVarChar).Value = blog.PostedOn;
                cmd.Parameters.AddWithValue("@PostedBy", SqlDbType.NVarChar).Value = blog.PostedBy;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = blog.ShortDesc;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = blog.FullDesc;
                cmd.Parameters.AddWithValue("@BlogImg", SqlDbType.NVarChar).Value = blog.BlogImg;

                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = blog.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = blog.MetaDesc;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = blog.PageTitle;

                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = blog.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = blog.AddedIP;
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
    /// Update an specific blog
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateBlog(SqlConnection conGV, Blogs blog)
    {
        int result = 0;

        try
        {
            string query = "Update AddBlogs Set BlogName=@BlogName,BlogUrl=@BlogUrl, MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,PageTitle=@PageTitle,PostedOn=@PostedOn,PostedBy=@PostedBy,ShortDesc=@ShortDesc,FullDesc=@FullDesc,BlogImg=@BlogImg,AddedOn=@AddedOn,AddedIP=@AddedIP  Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = blog.Id; 
                cmd.Parameters.AddWithValue("@BlogName", SqlDbType.NVarChar).Value = blog.BlogName;
                cmd.Parameters.AddWithValue("@BlogUrl", SqlDbType.NVarChar).Value = blog.BlogUrl;
                cmd.Parameters.AddWithValue("@PostedOn", SqlDbType.NVarChar).Value = blog.PostedOn;
                cmd.Parameters.AddWithValue("@PostedBy", SqlDbType.NVarChar).Value = blog.PostedBy;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = blog.ShortDesc;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = blog.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = blog.MetaDesc;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = blog.PageTitle;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = blog.FullDesc;
                cmd.Parameters.AddWithValue("@BlogImg", SqlDbType.NVarChar).Value = blog.BlogImg;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = blog.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = blog.AddedIP; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateBlog", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific blog (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">blog properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteBlog(SqlConnection conGV, Blogs cat)
    {
        int result = 0;

        try
        {
            string query = "Update AddBlogs Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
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
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteBlog", ex.Message);
        }
        return result;
    }
    #endregion

}