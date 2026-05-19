using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EmailSubscribe
/// </summary>
public class EmailSubscribe
{
    public EmailSubscribe()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public int Id { get; set; }
    public string Email { get; set; }
    public DateTime AddedOn { get; set; } 
    public string Status { get; set; }

    #region Admin EmailSubscribe region

    /// <summary>
    /// Get all Email Subscribe from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<EmailSubscribe> GetEmailSubscribes(SqlConnection conGV)
    {
        List<EmailSubscribe> emails = new List<EmailSubscribe>();
        try
        {
            string query = "Select * from EmailSubscribe where Status='Active' ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                emails = (from DataRow dr in dt.Rows
                              select new EmailSubscribe()
                              {
                                  Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                  Email = Convert.ToString(dr["Email"]),
                                  AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])), 
                                  Status = Convert.ToString(dr["Status"])
                              }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetEmailSubscribes", ex.Message);
        }
        return emails;
    }

    /// <summary>
    /// Insert an Email to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Email properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertEmailSubscribe(SqlConnection conGV, EmailSubscribe email)
    {
        int result = 0;

        try
        {
            string query = "Insert Into EmailSubscribe (Email,AddedOn,Status) values(@Email,@AddedOn,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Email", SqlDbType.NVarChar).Value = email.Email;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = email.AddedOn; 
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertEmailSubscribe", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific Email (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Email properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteEmailSubscribe(SqlConnection conGV, EmailSubscribe email)
    {
        int result = 0;

        try
        {
            string query = "Update EmailSubscribe Set Status=@Status, AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = email.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = email.AddedOn; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteEmailSubscribe", ex.Message);
        }
        return result;
    }
    #endregion

}