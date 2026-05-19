using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserDetails
/// </summary>
public class UserDetails
{
    public UserDetails()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string Title { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string EmailId { get; set; }
    public string Password { get; set; }
    public string ContactNo { get; set; }
    public string DOB { get; set; }
    public string Status { get; set; }
    public List<UserAddress> Address { get; set; }
    public string FbId { get; set; }
    public string GoogleId { get; set; }
    public string Subscribed { get; set; }
    public string ForgotId { get; set; }
    public DateTime LastLoggedIn { get; set; }
    public DateTime AddedDateTime { get; set; }
    public string LastLoggedIp { get; set; }
    public string AddedIP { get; set; }

    /// <summary>
    /// Register a new user to the site
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="userDetails">Registration properties</param>
    /// <returns>No of rows excuted</returns>
    public static int CreateUser(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("insert into Customers (UserGuid, Title,FirstName,LastName,EmailId,ContactNo,Pwd,DOB,Status,FbId,GoogleId,Subscribed,ForgotId,AddedDateTime,AddedIP) values(@UserGuid, @Title,@FirstName,@LastName,@EmailId,@ContactNo,@Pwd,@DOB,@Status,@FbId,@GoogleId,@Subscribed,@ForgotId,@AddedDateTime,@AddedIP)", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@Title", SqlDbType.NVarChar).Value = userDetails.Title;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = userDetails.EmailId;
            cmd.Parameters.AddWithValue("@ContactNo", SqlDbType.NVarChar).Value = userDetails.ContactNo;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = userDetails.Password;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = userDetails.Status;
            cmd.Parameters.AddWithValue("@FbId", SqlDbType.NVarChar).Value = userDetails.FbId;
            cmd.Parameters.AddWithValue("@GoogleId", SqlDbType.NVarChar).Value = userDetails.GoogleId;
            cmd.Parameters.AddWithValue("@Subscribed", SqlDbType.NVarChar).Value = userDetails.Subscribed;
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = userDetails.ForgotId;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update logged in user details
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="userDetails">Registration properties</param>
    /// <returns>No of rows excuted</returns>
    public static int UpdateUser(SqlConnection conGV, UserDetails userDetails)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Customers Set Title=@Title,FirstName=@FirstName,LastName=@LastName, DOB=@DOB,Subscribed=@Subscribed,AddedDateTime=@AddedDateTime,AddedIP=@AddedIP Where UserGuid=@UserGuid ", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = userDetails.UserGuid;
            cmd.Parameters.AddWithValue("@Title", SqlDbType.NVarChar).Value = userDetails.Title;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = userDetails.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = userDetails.LastName;
            cmd.Parameters.AddWithValue("@DOB", SqlDbType.NVarChar).Value = userDetails.DOB;
            cmd.Parameters.AddWithValue("@Subscribed", SqlDbType.NVarChar).Value = userDetails.Subscribed;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = userDetails.AddedDateTime;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = userDetails.AddedIP;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUser", ex.Message);

        }
        return x;
    }

    /// <summary>
    /// Add new address for user 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="address">User Address properties</param>
    /// <returns>No of rows excuted</returns>
    public static int AddUserAddress(SqlConnection conGV, UserAddress address)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("insert into CustomerAddress (UserGuid,FirstName,LastName,Company,Address1,Address2,City,Country,Zip,AddlInfo,Landline,Mobile,ShortName,Status,AddedDateTime,AddedIP) values(@UserGuid,@FirstName,@LastName,@Company,@Address1,@Address2,@City,@Country,@Zip,@AddlInfo,@Landline,@Mobile,@ShortName,@Status,@AddedDateTime,@AddedIP)", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = address.UserGuid;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = address.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = address.LastName;
            cmd.Parameters.AddWithValue("@Company", SqlDbType.NVarChar).Value = address.Company;
            cmd.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = address.AddressLine1;
            cmd.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = address.AddressLine2;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = address.City;
            cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = address.Country;
            cmd.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = address.Zip;
            cmd.Parameters.AddWithValue("@AddlInfo", SqlDbType.NVarChar).Value = address.AddlInfo;
            cmd.Parameters.AddWithValue("@Landline", SqlDbType.NVarChar).Value = address.Landline;
            cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = address.Mobile;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = address.AddedIP;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = address.AddedDateTime;
            cmd.Parameters.AddWithValue("@ShortName", SqlDbType.NVarChar).Value = address.ShortName;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = address.Status;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "AddUserAddress", ex.Message);
        }
        return x;
    }

    public static int UpdateAsVerifed(SqlConnection conGV, string uGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update Customers Set Status='Verified' Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close(); 
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    public static int ChangeUserStatusAdmin(SqlConnection conGV, string uGuid, string Status)
    {
        int x = 0;
        try
        {
            SqlCommand cmd1 = new SqlCommand("Update Customers Set Status=@Status Where UserGuid=@UserGuid", conGV);
            cmd1.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmd1.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = Status;
            conGV.Open();
            x = cmd1.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "RegisterUser", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update address for user 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="address">User Address properties</param>
    /// <returns>No of rows excuted</returns>
    public static int UpdateUserAddress(SqlConnection conGV, UserAddress address)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update CustomerAddress Set FirstName=@FirstName,LastName=@LastName,Company=@Company,Address1=@Address1,Address2=@Address2,City=@City,Country=@Country,Zip=@Zip,AddlInfo=@AddlInfo,Landline=@Landline,Mobile=@Mobile,ShortName=@ShortName Where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = address.UserGuid;
            cmd.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = address.FirstName;
            cmd.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = address.LastName;
            cmd.Parameters.AddWithValue("@Company", SqlDbType.NVarChar).Value = address.Company;
            cmd.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = address.AddressLine1;
            cmd.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = address.AddressLine2;
            cmd.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = address.City;
            cmd.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = address.Country;
            cmd.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = address.Zip;
            cmd.Parameters.AddWithValue("@AddlInfo", SqlDbType.NVarChar).Value = address.AddlInfo;
            cmd.Parameters.AddWithValue("@Landline", SqlDbType.NVarChar).Value = address.Landline;
            cmd.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = address.Mobile;
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = address.AddedIP;
            cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = address.AddedDateTime;
            cmd.Parameters.AddWithValue("@ShortName", SqlDbType.NVarChar).Value = address.ShortName;
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUserAddress", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Change password for user 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="address">User properties</param>
    /// <param name="nPassword">New password by user</param>
    /// <returns>status</returns>
    public static string ChangePassword(SqlConnection conGV, UserDetails details, string nPassword)
    {
        string x = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd from Customers where UserGuid=@UserGuid", conGV);
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pwd = CommonModel.Decrypt(dt.Rows[0]["Pwd"].ToString());
                if (pwd == details.Password)
                {
                    SqlCommand cmdUpdate = new SqlCommand("Update Customers Set Pwd=@Pwd  Where UserGuid=@UserGuid ", conGV);
                    cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = details.UserGuid;
                    cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(nPassword);
                    conGV.Open();
                    int exec = cmdUpdate.ExecuteNonQuery();
                    conGV.Close();
                    x = exec > 0 ? "Success" : "Error";
                }
                else
                {
                    x = "MisMatch";
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            x = "Error";
        }
        return x;
    }

    /// <summary>
    /// Update new password for user
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="cPassword">user new password</param>
    /// <param name="uGuid">Userguid to identify</param>
    /// <returns>Status</returns>
    public static string PasswordReset(SqlConnection conGV, string cPassword, string uGuid)
    {
        string res = "";
        try
        {

            SqlCommand cmdUpdate = new SqlCommand("Update Customers Set Pwd=@Pwd,ForgotId=@ForgotId, Status='Verified'  Where UserGuid=@UserGuid ", conGV);
            cmdUpdate.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
            cmdUpdate.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = "";

            cmdUpdate.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = CommonModel.Encrypt(cPassword);
            conGV.Open();
            int exec = cmdUpdate.ExecuteNonQuery();
            conGV.Close();
            res = exec > 0 ? "Updated" : "Error";
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ChangePassword", ex.Message);
            res = ex.Message;
        }
        return res;
    }

    /// <summary>
    /// Check user guid with Forgot id
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="cPassword">user new password</param>
    /// <param name="uGuid">Userguid to identify</param>
    /// <returns>Status</returns>
    public static string CheckPasswordResetId(SqlConnection conGV, string ForgotId)
    {
        string res = "";
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select UserGuid from Customers where ForgotId=@ForgotId", conGV);
            cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = ForgotId;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                res = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckPasswordResetId", ex.Message);
        }
        return res;
    }

    /// <summary>
    /// Get current logged in user details
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uGuid">UserGuid param</param>
    /// <returns>user details</returns>
    public static List<UserDetails> GetLoggedUser(SqlConnection conGV, string uGuid)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from Customers where UserGuid=@UserGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               Address = GetLoggedUserAddress(conGV, uGuid),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FbId = Convert.ToString(dr["FbId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               GoogleId = Convert.ToString(dr["GoogleId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : TimeStamps.UTCTime(),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               Title = Convert.ToString(dr["Title"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }

    public static List<UserDetails> GetAllCustomers(SqlConnection conGV)
    {
        List<UserDetails> details = new List<UserDetails>();
        try
        {
            string query = "select * from Customers Order by Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserDetails()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               Address = GetLoggedUserAddress(conGV, Convert.ToString(dr["UserGuid"])),
                               ContactNo = Convert.ToString(dr["ContactNo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               DOB = Convert.ToString(dr["DOB"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FbId = Convert.ToString(dr["FbId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               ForgotId = Convert.ToString(dr["ForgotId"]),
                               GoogleId = Convert.ToString(dr["GoogleId"]),
                               LastLoggedIn = Convert.ToString(dr["LastLoggedIn"]) != "" ? Convert.ToDateTime(Convert.ToString(dr["LastLoggedIn"])) : Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               LastLoggedIp = Convert.ToString(dr["LastLoggedIp"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Subscribed = Convert.ToString(dr["Subscribed"]),
                               Title = Convert.ToString(dr["Title"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }

    /// <summary>
    /// Get current logged in user address
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uGuid">UserGuid param</param>
    /// <returns>user address</returns>
    public static List<UserAddress> GetLoggedUserAddress(SqlConnection conGV, string uGuid)
    {
        List<UserAddress> details = new List<UserAddress>();
        try
        {
            string query = "select * from CustomerAddress where UserGuid=@UserGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               AddlInfo = Convert.ToString(dr["AddlInfo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               AddressLine1 = Convert.ToString(dr["Address1"]),
                               AddressLine2 = Convert.ToString(dr["Address2"]),
                               City = Convert.ToString(dr["City"]),
                               Company = Convert.ToString(dr["Company"]),
                               Country = Convert.ToString(dr["Country"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               Landline = Convert.ToString(dr["Landline"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               ShortName = Convert.ToString(dr["ShortName"]),
                               Zip = Convert.ToString(dr["Zip"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }

    /// <summary>
    /// Get selected user address
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="id">Id param</param>
    /// <returns>user address</returns>
    public static List<UserAddress> GetSelectedUserAddress(SqlConnection conGV, string id)
    {
        List<UserAddress> details = new List<UserAddress>();
        try
        {
            string query = "select * from CustomerAddress where Id=@Id and Status != 'Deleted'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                details = (from DataRow dr in dt.Rows
                           select new UserAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               AddlInfo = Convert.ToString(dr["AddlInfo"]),
                               AddedIP = Convert.ToString(dr["AddedIP"]),
                               AddressLine1 = Convert.ToString(dr["Address1"]),
                               AddressLine2 = Convert.ToString(dr["Address2"]),
                               City = Convert.ToString(dr["City"]),
                               Company = Convert.ToString(dr["Company"]),
                               Country = Convert.ToString(dr["Country"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               Landline = Convert.ToString(dr["Landline"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               ShortName = Convert.ToString(dr["ShortName"]),
                               Zip = Convert.ToString(dr["Zip"]),
                               UserGuid = Convert.ToString(dr["UserGuid"]),
                               Status = Convert.ToString(dr["Status"])
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLoggedUser", ex.Message);
        }
        return details;
    }

    /// <summary>
    /// Check if user already exist
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="eMail">Email Id</param>
    /// <returns>User if exist</returns>
    public static UserDetails CheckUserByEmail(SqlConnection conGV, string eMail)
    {
        UserDetails details = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("select FirstName,UserGuid,Status, EmailId from Customers where EmailId=@EmailId and Status != 'Deleted'", conGV))
            {
                cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = eMail;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    details.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                    details.EmailId = Convert.ToString(dt.Rows[0]["EmailId"]);
                    details.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
                    details.Status = Convert.ToString(dt.Rows[0]["Status"]);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CheckUserByEmail", ex.Message);
        }
        return details;
    }

    /// <summary>
    /// Update users last login detailss
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User guid</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateLastLogDetails(SqlConnection conGV, string uid)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update Customers Set LastLoggedIn=@LastLoggedIn,LastLoggedIp=@LastLoggedIp Where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@LastLoggedIn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@LastLoggedIp", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Update users forgot id for password reset
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User guid</param>
    /// <returns>No of rows executed</returns>
    public static int SetForgotId(SqlConnection conGV, string uid, string fId)
    {
        int x = 0;
        try
        {
            using (SqlCommand cmd = new SqlCommand("Update Customers Set ForgotId=@ForgotId where UserGuid=@UserGuid ", conGV))
            {
                cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = uid;
                cmd.Parameters.AddWithValue("@ForgotId", SqlDbType.NVarChar).Value = fId;
                cmd.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = CommonModel.IPAddress();
                conGV.Open();
                x = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateLastLogDetails", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// User login method to verify login
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="uid">User id</param>
    /// <param name="pwd">Password</param>
    /// <returns>"User" if matched with userid and password</returns>
    public static UserDetails UserLogin(SqlConnection conGV, string uid, string pwd)
    {
        UserDetails result = new UserDetails();
        try
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select Pwd,UserGuid,Status,FirstName from Customers where EmailId=@EmailId and Pwd=@Pwd and Status != 'Deleted'", conGV);
            cmd.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = uid;
            cmd.Parameters.AddWithValue("@Pwd", SqlDbType.NVarChar).Value = pwd;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result.FirstName = Convert.ToString(dt.Rows[0]["FirstName"]);
                result.Status = Convert.ToString(dt.Rows[0]["Status"]);
                result.UserGuid = Convert.ToString(dt.Rows[0]["UserGuid"]);
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UserLogin", ex.Message);
        }
        return result;
    }

}


public class UserAddress
{
    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Company { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Zip { get; set; }
    public string AddlInfo { get; set; }
    public string Landline { get; set; }
    public string Mobile { get; set; }
    public string ShortName { get; set; }
    public DateTime AddedDateTime { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }

}


public class UserDetailAdmin
{
    public string UserGuid { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Contact { get; set; }
    public string City { get; set; }
    public string DOB { get; set; }
    public string Company { get; set; }
    public string Gender { get; set; }
    public string Status { get; set; }

    public string AddressName { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressCity { get; set; }
    public string AddressCountry { get; set; }
    public string AddressZip { get; set; }
    public string AddressContact { get; set; }
}