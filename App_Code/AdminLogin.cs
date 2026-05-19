using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

public class AdminLoginInputs
{
    public string UserId { get; set; }
    public string Password { get; set; }
    public bool Remember { get; set; }

}

public class AdminLogin
{
    public string UserId { get; set; }
    public string PassKey { get; set; }
    public static AdminLogin Login(SqlConnection conGV, AdminLoginInputs loginInputs)
    {
        AdminLogin login = new AdminLogin();
        try
        {
            string query = "Select * from admin_Login where Admin_Id=@Admin_Id and pwd=@Pwd";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = loginInputs.UserId;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = loginInputs.Password;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login.UserId = Convert.ToString(dt.Rows[0]["Admin_Id"]);
                login.PassKey = Convert.ToString(dt.Rows[0]["pass_key"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "Login", ex.Message);
        }
        return login;
    }

    public static string ResetPassword(SqlConnection conGV, string email)
    {
        string login = "";
        try
        {
            string query = "Select * from admin_Login where email_id=@email_id ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@email_id", SqlDbType.NVarChar).Value = email;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login = Convert.ToString(dt.Rows[0]["Admin_Id"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ResetPassword", ex.Message);
        }
        return login;
    }

    public static string CheckPassKey(SqlConnection conGV, string uid)
    {
        string login = "";
        try
        {
            string query = "Select * from admin_Login where Admin_Id=@Admin_Id ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login = Convert.ToString(dt.Rows[0]["pass_key"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckResetLink", ex.Message);
        }
        return login;
    }

    public static string CheckResetLink(SqlConnection conGV, string uid)
    {
        string login = "";
        try
        {
            string query = "Select * from admin_Login where reset_id=@reset_id ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@reset_id", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login = Convert.ToString(dt.Rows[0]["Admin_Id"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckResetLink", ex.Message);
        }
        return login;
    }

    public static string GetLoggedUserName(SqlConnection conGV, string uid)
    {
        string login = "";
        try
        {
            string query = "Select * from admin_Login where Admin_Id=@Admin_Id ";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = uid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                login = Convert.ToString(dt.Rows[0]["Admin_Id"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUserName", ex.Message);
        }
        return login;
    }

    public static void UpdateLastLoginTime(SqlConnection conGV, string uid)
    {
        try
        {
            string query = "Update admin_Login Set log_time=@log_time,log_ip=@log_ip where Admin_Id=@Admin_Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@log_time", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@log_ip", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = uid;
                conGV.Open();
                cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLoginTime", ex.Message);
        }

    }

    public static int SetRestId(SqlConnection conGV, string uid, string resetId)
    {
        int r = 0;
        try
        {
            string query = "Update admin_Login Set reset_id=@reset_id,reset_on=@reset_on where Admin_Id=@Admin_Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@reset_on", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@reset_id", SqlDbType.NVarChar).Value = resetId;
                cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = uid;
                conGV.Open();
                r = cmd.ExecuteNonQuery();
                conGV.Close();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SetRestId", ex.Message);
        }
        return r;
    }

    public static int SetResetTiming(SqlConnection conGV, string resetId, string pwd)
    {
        int x = 0;
        try
        {
            string query = "Update admin_Login Set reset_id=@reset_id,reset_on=@reset_on, pwd=@pwd, pass_key=@pass_key,pass_key_on=@pass_key_on  where reset_id=@reset_id1 ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@reset_id1", SqlDbType.NVarChar).Value = resetId;
                cmd.Parameters.AddWithValue("@reset_on", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@reset_id", SqlDbType.NVarChar).Value = "";
                cmd.Parameters.AddWithValue("@pwd", SqlDbType.NVarChar).Value = pwd;
                cmd.Parameters.AddWithValue("@pass_key", SqlDbType.NVarChar).Value = Guid.NewGuid().ToString();
                cmd.Parameters.AddWithValue("@pass_key_on", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SetResetTiming", ex.Message);
        }
        return x;
    }

    public static string ChangePassword(SqlConnection conGV, string aId, string nPwd)
    {
        string change = "";
        try
        {

            string query = "Update admin_Login Set pwd=@pwd, pass_key=@pass_key,pass_key_on=@pass_key_on   where Admin_Id=@Admin_Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@pwd", SqlDbType.NVarChar).Value = nPwd;
                cmd.Parameters.AddWithValue("@Admin_Id", SqlDbType.NVarChar).Value = aId;
                cmd.Parameters.AddWithValue("@pass_key", SqlDbType.NVarChar).Value = Guid.NewGuid().ToString();
                cmd.Parameters.AddWithValue("@pass_key_on", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                conGV.Open();
                int x = cmd.ExecuteNonQuery();
                conGV.Close();
                if (x > 0)
                {
                    change = "Success";
                }

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckResetLink", ex.Message);
        }
        return change;
    }
}

