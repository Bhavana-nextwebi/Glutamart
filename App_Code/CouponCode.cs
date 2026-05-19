using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CouponCode
/// </summary>
public class CouponCode
{
    public CouponCode()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public int Id { get; set; }
    public string CType { get; set; }
    public string CValue { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string CCode { get; set; }
    public DateTime AddedOn { get; set; }
    public string Status { get; set; }


    /// <summary>
    /// Get all  coupons from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<CouponCode> GetAllCoupon(SqlConnection conGV)
    {
        List<CouponCode> coupons = new List<CouponCode>();
        try
        {
            string query = "Select * from CouponCode where Status='Active' ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                coupons = (from DataRow dr in dt.Rows
                          select new CouponCode()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              CCode = Convert.ToString(dr["CCode"]),
                              ExpiryDate = Convert.ToDateTime(Convert.ToString(dr["ExpiryDate"])),
                              CType =  Convert.ToString(dr["CType"]) ,
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              CValue = Convert.ToString(dr["CValue"]),
                              Status = Convert.ToString(dr["Status"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllCoupon", ex.Message);
        }
        return coupons;
    }


    /// <summary>
    /// Insert an Coupon to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Coupon properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;

        try
        {
            string query = "Insert Into CouponCode (CType,CValue, ExpiryDate,CCode,Status,AddedOn) values(@CType,@CValue, @ExpiryDate,@CCode,@Status,@AddedOn) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CType", SqlDbType.NVarChar).Value = coupon.CType;
                cmd.Parameters.AddWithValue("@CValue", SqlDbType.NVarChar).Value = coupon.CValue;
                cmd.Parameters.AddWithValue("@ExpiryDate", SqlDbType.NVarChar).Value = coupon.ExpiryDate;
                cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = coupon.CCode; 
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = coupon.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCouponCode", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific coupon
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">coupon properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;

        try
        {
            string query = "Update CouponCode Set CType=@CType,CValue=@CValue, ExpiryDate=@ExpiryDate,CCode=@CCode,AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@CType", SqlDbType.NVarChar).Value = coupon.CType;
                cmd.Parameters.AddWithValue("@CValue", SqlDbType.NVarChar).Value = coupon.CValue;
                cmd.Parameters.AddWithValue("@ExpiryDate", SqlDbType.NVarChar).Value = coupon.ExpiryDate;
                cmd.Parameters.AddWithValue("@CCode", SqlDbType.NVarChar).Value = coupon.CCode; 
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = coupon.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateCouponCode", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific coupon (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">coupon properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteCouponCode(SqlConnection conGV, CouponCode coupon)
    {
        int result = 0;

        try
        {
            string query = "Update CouponCode Set Status=@Status, AddedOn=@AddedOn  Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = coupon.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = coupon.AddedOn; 
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteCouponCode", ex.Message);
        }
        return result;
    }

}