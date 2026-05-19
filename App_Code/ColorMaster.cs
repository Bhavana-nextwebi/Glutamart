using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ColorMaster
/// </summary>
public class ColorMaster
{
    public ColorMaster()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string ColorName { get; set; }
    public string CCount { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

    #region Admin ColorMaster region

    /// <summary>
    /// Get all  Color from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ColorMaster> GetAllColors(SqlConnection conGV)
    {
        List<ColorMaster> colors = new List<ColorMaster>();
        try
        {
            string query = "Select * from ColorMaster where Status='Active' Order by ColorName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                colors = (from DataRow dr in dt.Rows
                              select new ColorMaster()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  ColorName = Convert.ToString(dr["ColorName"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                  AddedIP = Convert.ToString(dr["AddedIP"]),
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
        return colors;
    }

    public static List<ColorMaster> GetAllColorsWithCount(SqlConnection conGV)
    {
        List<ColorMaster> colors = new List<ColorMaster>();
        try
        {
            string query = "Select *, (Select Count(id) from ProductDetails where ColorName like '%'+ColorMaster.ColorName+'%' and Status='Active') as colCount from ColorMaster where Status='Active' Order by ColorName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                colors = (from DataRow dr in dt.Rows
                          select new ColorMaster()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ColorName = Convert.ToString(dr["ColorName"]),
                              CCount = Convert.ToString(dr["ColorName"]) +" ("+ Convert.ToString(dr["colCount"]) +")" 
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllTags", ex.Message);
        }
        return colors;
    }

    /// <summary>
    /// Get a single  Color for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Color Id</param>
    /// <returns>Get a single  Color</returns>
    public static List<ColorMaster> GetColorMaster(SqlConnection conGV, int id)
    {
        List<ColorMaster> colors = new List<ColorMaster>();
        try
        {
            string query = "Select * from ColorMaster Where Status='Active' and Id=@Id";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    ColorMaster color = new ColorMaster();
                    color.Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                    color.ColorName = Convert.ToString(dt.Rows[0]["ColorName"]);
                    color.AddedIP = Convert.ToString(dt.Rows[0]["AddedIP"]);
                    color.AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"]));
                    color.Status = Convert.ToString(dt.Rows[0]["Status"]);
                    colors.Add(color);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetColorMaster", ex.Message);
        }
        return colors;
    }

    /// <summary>
    /// Insert an Color to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">ColorMaster properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertColorMaster(SqlConnection conGV, ColorMaster color)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ColorMaster (ColorName,AddedOn, AddedIP,Status) values(@ColorName,@AddedOn, @AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ColorName", SqlDbType.NVarChar).Value = color.ColorName;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = color.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = color.AddedIP;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertColorMaster", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific Color
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Color properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateColorMaster(SqlConnection conGV, ColorMaster color)
    {
        int result = 0;

        try
        {
            string query = "Update ColorMaster Set ColorName=@ColorName, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = color.Id;
                cmd.Parameters.AddWithValue("@ColorName", SqlDbType.NVarChar).Value = color.ColorName;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = color.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = color.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateColorMaster", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific Color (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">color properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteColorMaster(SqlConnection conGV, ColorMaster color)
    {
        int result = 0;

        try
        {
            string query = "Update ColorMaster Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = color.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = color.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = color.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteColorMaster", ex.Message);
        }
        return result;
    }
    #endregion
}