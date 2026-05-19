using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for FAQ
/// </summary>
public class FAQ
{
    public FAQ()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int Id { get; set; }
    public string Pid { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public string Status { get; set; }
    public DateTime AddedOn { get; set; }

    public static List<FAQ> BindAllFaqs(SqlConnection conGV,string pid)
    {
        List<FAQ> orders = new List<FAQ>();
        try
        {
            string query = "select * from Faqs where Status='Active' and pid=@pid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@pid", SqlDbType.NVarChar).Value = pid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new FAQ()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              Pid = Convert.ToString(dr["pid"]),
                              Question = Convert.ToString(dr["Question"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              Answer = Convert.ToString(dr["Answer"]),
                              Status = Convert.ToString(dr["Status"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllFaqs", ex.Message);
        }
        return orders;
    }

    public static List<FAQ> EditFaqs(SqlConnection conGV, string id)
    {
        List<FAQ> orders = new List<FAQ>();
        try
        {
            string query = "select * from Faqs where Status='Active' and Id=@pid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@pid", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new FAQ()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              Pid = Convert.ToString(dr["pid"]),
                              Question = Convert.ToString(dr["Question"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              Answer = Convert.ToString(dr["Answer"]),
                              Status = Convert.ToString(dr["Status"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "BindAllFaqs", ex.Message);
        }
        return orders;
    }

    public static int WriteFaq(SqlConnection conGV, FAQ fAQ)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Insert into Faqs (pid,Question,Answer,Status,AddedOn) values (@pid,@Question,@Answer,@Status,@AddedOn)", conGV);
            cmd.Parameters.AddWithValue("@pid", SqlDbType.NVarChar).Value = fAQ.Pid;
            cmd.Parameters.AddWithValue("@Question", SqlDbType.NVarChar).Value = fAQ.Question;
            cmd.Parameters.AddWithValue("@Answer", SqlDbType.NVarChar).Value = fAQ.Answer;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = fAQ.Status;
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "WriteFaq", ex.Message);
        }
        return x;
    }

    public static int DeleteFaq(SqlConnection conGV, FAQ id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update faqs Set Status=@Status,AddedOn=@AddedOn Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id.Id;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeliveredOrder", ex.Message);
        }
        return x;
    }
    public static int UpdateFaq(SqlConnection conGV, FAQ fAQ)
    {
        int result = 0;

        try
        {
            string query = "Update Faqs Set Question=@Question,Answer=@Answer,status=@status,Addedon=@Addedon  Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = fAQ.Id;
                cmd.Parameters.AddWithValue("@Question", SqlDbType.NVarChar).Value = fAQ.Question;
                cmd.Parameters.AddWithValue("@Answer", SqlDbType.NVarChar).Value = fAQ.Answer;
                cmd.Parameters.AddWithValue("@status", SqlDbType.NVarChar).Value = fAQ.Status;
                cmd.Parameters.AddWithValue("@Addedon", SqlDbType.NVarChar).Value = fAQ.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateFaq", ex.Message);
        }
        return result;
    }
}