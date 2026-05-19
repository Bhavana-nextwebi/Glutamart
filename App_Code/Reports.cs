using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Reports
/// </summary>
public class Reports
{
    public Reports()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    /// <summary>
    /// Get all  orders from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<Orders> GetaAllOrders(SqlConnection conGV)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = "Select o.*, " +
               " b.FirstName+' '+b.LastName as Name1, b.EmailId, b.Mobile as Mobile1,  b.Landline as Landline1, b.Address1 as Address11, b.Address2 as Address21, b.City as City1, b.Country as Country1, b.Zip as Zip1, b.VATNo as VATNo1, b.Company as Company1," +
               " d.FirstName+' '+d.LastName as Name2,   d.Mobile as Mobile2,  d.Landline as Landline2, d.Address1 as Address12, d.Address2 as Address22, d.City as City2, d.Country as Country2, d.Zip as Zip2, d.VATNo as VATNo2, d.Company as Company2 " +
               "  from Orders as o inner join UserBillingAddress as b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress as d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted' or o.Status is  null) order by o.id desc";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new Orders()
                          {
                              Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                              CODCharges = Convert.ToString(dr["CODCharges"]),
                              Discount = Convert.ToString(dr["Discount"]),
                              OrderOn = Convert.ToDateTime(Convert.ToString(dr["OrderOn"])),
                              LastUpdatedOn = Convert.ToString(dr["LastUpdatedOn"]) == "" ? Convert.ToDateTime(Convert.ToString(dr["OrderOn"])) : Convert.ToDateTime(Convert.ToString(dr["LastUpdatedOn"])),
                              OrderedIP = Convert.ToString(dr["OrderedIP"]),
                              OrderGuid = Convert.ToString(dr["OrderGuid"]),
                              OrderId = Convert.ToString(dr["OrderId"]),
                              OrderMax = Convert.ToString(dr["OrderMax"]),
                              OrderStatus = Convert.ToString(dr["OrderStatus"]),
                              OtherInfo = Convert.ToString(dr["OtherInfo"]),
                              PaymentId = Convert.ToString(dr["PaymentId"]),
                              PaymentMode = Convert.ToString(dr["PaymentMode"]),
                              PaymentStatus = Convert.ToString(dr["PaymentStatus"]),
                              PromoCode = Convert.ToString(dr["PromoCode"]),
                              ReceiptNo = Convert.ToString(dr["ReceiptNo"]),
                              RMax = Convert.ToString(dr["RMax"]),
                              Shipping = Convert.ToString(dr["Shipping"]),
                              ShippingType = Convert.ToString(dr["ShippingType"]),
                              SubTotal = Convert.ToString(dr["SubTotal"]),
                              SubTotalWithoutTax = Convert.ToString(dr["SubTotalWithoutTax"]),
                              Tax = Convert.ToString(dr["Tax"]),
                              TotalPrice = Convert.ToString(dr["TotalPrice"]),
                              UserGuid = Convert.ToString(dr["UserGuid"]),
                              UserType = Convert.ToString(dr["UserType"]),
                              UserName = Convert.ToString(dr["Name1"]),
                              EmailId = Convert.ToString(dr["EmailId"]),
                              Contact = Convert.ToString(dr["Mobile1"]),
                              LandLine = Convert.ToString(dr["Landline1"]),
                              BillingAddress = Convert.ToString(dr["Address11"]) + "| " + Convert.ToString(dr["Address21"]) + "| " + Convert.ToString(dr["City1"]) + "| " + Convert.ToString(dr["Country1"]) + " - " + Convert.ToString(dr["Zip1"]) + "| " + Convert.ToString(dr["VATNo1"]) + "| " + Convert.ToString(dr["Company1"]),
                              DeliveryAddress = Convert.ToString(dr["Name2"]) + "| " + Convert.ToString(dr["Mobile2"]) + "| " + Convert.ToString(dr["Landline2"]) + "| " + Convert.ToString(dr["Address12"]) + "| " + Convert.ToString(dr["Address22"]) + "| " + Convert.ToString(dr["City2"]) + "| " + Convert.ToString(dr["Country2"]) + " - " + Convert.ToString(dr["Zip2"]) + "| " + Convert.ToString(dr["VATNo1"]) + "| " + Convert.ToString(dr["Company1"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetaAllOrders", ex.Message);
        }
        return orders;
    }


    /// <summary>
    /// Get all  order items from db 
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<OrderItems> GetOrderItems(SqlConnection conGV, string oGuid)
    {
        List<OrderItems> orders = new List<OrderItems>();
        try
        {
            string query = "Select * from OrderItems Where OrderGuid=@OrderGuid";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                orders = (from DataRow dr in dt.Rows
                          select new OrderItems()
                          {
                              Id = Convert.ToString(dr["Id"]),
                              ItemId = Convert.ToString(dr["ItemId"]),
                              ProductId = Convert.ToString(dr["ProductId"]),
                              AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                              ProductName = Convert.ToString(dr["ProductName"]),
                              Quantity = Convert.ToString(dr["Qty"]),
                              OrderGuid = Convert.ToString(dr["OrderGuid"]),
                              SizeDesc = Convert.ToString(dr["SizeDesc"]),
                              Size = Convert.ToString(dr["Size"]),
                              TaxPercent = Convert.ToString(dr["TaxGroup"]),
                              Price = Convert.ToString(dr["Price"])
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderItems", ex.Message);
        }
        return orders;
    }

    public static void SendToUserMail(SqlConnection conGV, string oGuid, string type, string awb, string cname, string link)
    {
        try
        {
            string query = "Select o.*, " +
                " b.FirstName+' '+b.LastName as Name1, b.EmailId, b.Mobile as Mobile1,  b.Landline as Landline1, b.Address1 as Address11, b.Address2 as Address21, b.City as City1, b.Country as Country1, b.Zip as Zip1, b.VATNo as VATNo1, b.Company as Company1," +
                " d.FirstName+' '+d.LastName as Name2,   d.Mobile as Mobile2,  d.Landline as Landline2, d.Address1 as Address12, d.Address2 as Address22, d.City as City2, d.Country as Country2, d.Zip as Zip2, d.VATNo as VATNo2, d.Company as Company2 " +
                "  from Orders as o inner join UserBillingAddress as b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress as d on d.OrderGuid = o.OrderGuid where o.OrderGuid=@OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pType = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                string pTable = UserCheckout.ProductDetails(conGV, oGuid);

                string address1 = "" + Convert.ToString(dt.Rows[0]["Name1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address11"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address21"]) + "<br>" + Convert.ToString(dt.Rows[0]["City1"]) + "," + Convert.ToString(dt.Rows[0]["Country1"]) + "-" + Convert.ToString(dt.Rows[0]["Zip1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Company1"]) + "<br>" + Convert.ToString(dt.Rows[0]["VATNo1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Landline1"]);
                string address2 = "" + Convert.ToString(dt.Rows[0]["Name2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address12"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address22"]) + "<br>" + Convert.ToString(dt.Rows[0]["City2"]) + "," + Convert.ToString(dt.Rows[0]["Country2"]) + "-" + Convert.ToString(dt.Rows[0]["Zip2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Company2"]) + "<br>" + Convert.ToString(dt.Rows[0]["VATNo2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Landline2"]);


                decimal codCharge = 0;
                string cod = "";
                decimal.TryParse(Convert.ToString(dt.Rows[0]["CODCharges"]), out codCharge);

                if (codCharge > 0)
                {
                    cod = "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> COD Charges </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>€" + Convert.ToString(dt.Rows[0]["CODCharges"]) + "</th></tr>";
                }

                string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>€" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Shipping & Handling </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>€" + Convert.ToString(dt.Rows[0]["Shipping"]) + "</th></tr>" +
                   cod +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount ('" + Convert.ToString(dt.Rows[0]["PromoCode"]) + "') </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>€" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>€" + Convert.ToString(dt.Rows[0]["TotalPrice"]) + "</th></tr>";


                if (type.ToLower() == "dispatch")
                    Emails.OrderDispatched(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["Mobile1"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, cname, awb, link, address2);
                else if (type.ToLower() == "deliver")
                    Emails.OrderDelivered(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["Mobile1"]), pType, address2, Convert.ToString(dt.Rows[0]["TotalPrice"]));
                else if (type.ToLower() == "cancel")
                    Emails.CancellationMail(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["Mobile1"]), pType, address2, Convert.ToString(dt.Rows[0]["OrderOn"]));


            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendToUser", ex.Message);
        }
    }


    public static int CancelOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
             
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,OrderedIP=@AddedIp Where OrderGuid=@id and OrderStatus !='Delivered'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Cancelled";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close();
            
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CancelOrder", ex.Message);
        }
        return x;
    }

    public static int DispatchOrder(SqlConnection conGV, string oGuid, string awb, string cname, string link)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,Courier=@Courier,TrackingId=@TrackingId,TrackingLink=@TrackingLink,OrderedIP=@AddedIp Where OrderGuid=@id and OrderStatus='In Process'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Dispatched";
            cmd.Parameters.AddWithValue("@TrackingId", SqlDbType.NVarChar).Value = awb;
            cmd.Parameters.AddWithValue("@Courier", SqlDbType.NVarChar).Value = cname;
            cmd.Parameters.AddWithValue("@TrackingLink", SqlDbType.NVarChar).Value = link;
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
            cmd.Parameters.AddWithValue("@AddedIp", SqlDbType.DateTime).Value = CommonModel.IPAddress();
            conGV.Open();
            x = cmd.ExecuteNonQuery();
            conGV.Close(); 
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DispatchOrder", ex.Message);
        }
        return x;
    }

    public static int DeliveredOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        { 
            SqlCommand cmd = new SqlCommand("Update Orders Set OrderStatus=@OrderStatus,LastUpdatedOn=@LastUpdatedOn,OrderedIP=@AddedIp Where OrderGuid=@id and OrderStatus='Dispatched'", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = "Delivered";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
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

    public static int DeleteOrder(SqlConnection conGV, string oGuid)
    {
        int x = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("Update Orders Set Status=@Status,LastUpdatedOn=@LastUpdatedOn,OrderedIP=@AddedIp Where OrderGuid=@id", conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = oGuid;
            cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
            cmd.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = TimeStamps.UTCTime();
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

public class OrderItems
{
    public string Id { get; set; }
    public string OrderGuid { get; set; }
    public string ProductId { get; set; }
    public string ItemId { get; set; }
    public string Size { get; set; }
    public string SizeDesc { get; set; }
    public string ProductName { get; set; }
    public string TaxPercent { get; set; }
    public string Quantity { get; set; }
    public string Price { get; set; }
    public DateTime AddedOn { get; set; }
}