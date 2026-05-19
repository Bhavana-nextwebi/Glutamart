using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Contact
/// </summary>
public class Contact
{
    public Contact()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; }
    public string UserName { get; set; }
    public string EmailId { get; set; }
    public string Subjects { get; set; }
    public string Comments { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIp { get; set; }
    public string Status { get; set; }

    #region Contact region

    /// <summary>
    /// Get all Contact from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Contact> GetAllContact(SqlConnection conGV)
    {
        List<Contact> zips = new List<Contact>();
        try
        {
            string query = "Select * from ContactUs where Status='Active'  Order by Id Desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                zips = (from DataRow dr in dt.Rows
                        select new Contact()
                        {
                            Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                            UserName = Convert.ToString(dr["UserName"]),
                            EmailId = Convert.ToString(dr["EmailId"]),
                            Subjects = Convert.ToString(dr["Subjects"]),
                            Comments = Convert.ToString(dr["Comments"]),
                            AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                            AddedIp = Convert.ToString(dr["AddedIp"]),
                            Status = Convert.ToString(dr["Status"])
                        }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllContact", ex.Message);
        }
        return zips;
    }



    /// <summary>
    /// Insert an Contact to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Contact properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertContact(SqlConnection conGV, Contact con)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ContactUs (UserName,EmailId,Subjects,Comments,AddedOn, AddedIp,Status) values(@UserName,@EmailId,@Subjects,@Comments,@AddedOn, @AddedIp,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserName", SqlDbType.NVarChar).Value = con.UserName;
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = con.EmailId;
                cmd.Parameters.AddWithValue("@Subjects", SqlDbType.NVarChar).Value = con.Subjects;
                cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = con.Comments;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = con.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.NVarChar).Value = con.AddedIp;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertContact", ex.Message);
        }
        return result;
    }


    /// <summary>
    /// Delete a specific Contact (Update Contact as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">zip properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteContact(SqlConnection conGV, Contact con)
    {
        int result = 0;

        try
        {
            string query = "Delete from ContactUs Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = con.Id; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteContact", ex.Message);
        }
        return result;
    }
    #endregion

}