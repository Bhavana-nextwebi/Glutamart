using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Reviews
/// </summary>
public class Reviews
{
    public Reviews()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public string UserName { get; set; }
    public string EmailId { get; set; }
    public string Status { get; set; }
    public int Ratings { get; set; }
    public string Comments { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }


    /// <summary>
    /// Get all  order items from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Reviews> BindAllRiview(SqlConnection conGV)
    {
        List<Reviews> orders = new List<Reviews>();
        try
        {
            string query = "Select pr.*, p.ProductName, p.Id as ProductId, c.EmailId , c.FirstName + ' '+ c.LastName as UserName, c.UserGuid from ProductDetails as p inner join ProductReview as pr on p.Id = pr.ProductId inner join Customers as c on c.UserGuid=pr.UserGuid Where pr.Status !='Deleted' Order by pr.Id Desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            { 
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new Reviews()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              AddedIP = Convert.ToString(dr["AddedIP"]),
                              Comments = Convert.ToString(dr["Comments"]),
                              EmailId = Convert.ToString(dr["EmailId"]),
                              Ratings = Convert.ToString(dr["Ratings"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["Ratings"])),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              Status = Convert.ToString(dr["Status"]),
                              UserName = Convert.ToString(dr["UserName"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderItems", ex.Message);
        }
        return orders;
    }

    public static int WriteReview(SqlConnection conGV, Reviews rev)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Insert into ProductReview (ProductId,ProductName,Ratings,Comments, UserGuid, AddedOn,AddedIP,Status) values (@ProductId,@ProductName,@Ratings,@Comments, @UserGuid, @AddedOn,@AddedIP,@Status)", conGV);
            cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = rev.ProductId;
            cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = rev.ProductName;
            cmd.Parameters.AddWithValue("@Ratings", SqlDbType.NVarChar).Value = rev.Ratings;
            cmd.Parameters.AddWithValue("@Comments", SqlDbType.NVarChar).Value = rev.Comments;
            cmd.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = rev.UserGuid;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Pending";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.DateTime).Value = CommonModel.IPAddress();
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

    public static int ApproveReview(SqlConnection conGV, string id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update ProductReview Set Status=@Status,AddedOn=@AddedOn,AddedIp=@AddedIp Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Approved";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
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

    public static int DeleteReview(SqlConnection conGV, string id)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update ProductReview Set Status=@Status,AddedOn=@AddedOn,AddedIp=@AddedIp Where Id=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
            cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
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

}