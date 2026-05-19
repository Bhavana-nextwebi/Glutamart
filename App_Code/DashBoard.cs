using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for DashBoard
/// </summary>
public class DashBoard
{
    public DashBoard()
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
    public static List<Orders> GetLast10Orders(SqlConnection conGV)
    {
        List<Orders> orders = new List<Orders>();
        try
        {
            string query = "Select top 10 o.*, " +
               " b.FirstName+' '+b.LastName as Name1, b.EmailId, b.Mobile as Mobile1,  b.Landline as Landline1, b.Address1 as Address11, b.Address2 as Address21, b.City as City1, b.Country as Country1, b.Zip as Zip1, b.VATNo as VATNo1, b.Company as State1," +
               " d.FirstName+' '+d.LastName as Name2,   d.Mobile as Mobile2,  d.Landline as Landline2, d.Address1 as Address12, d.Address2 as Address22, d.City as City2, d.Country as Country2, d.Zip as Zip2, d.VATNo as VATNo2, d.Company as State2 " +
               "  from Orders as o inner join UserBillingAddress as b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress as d on d.OrderGuid = o.OrderGuid Where (o.Status != 'Deleted'  or o.Status is  null) order by o.id desc";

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
                              BillingAddress = Convert.ToString(dr["Address11"]) + "| " + Convert.ToString(dr["Address21"]) + "| " + Convert.ToString(dr["City1"]) + "| " + Convert.ToString(dr["State1"]) + "| " + Convert.ToString(dr["Country1"]) + " - " + Convert.ToString(dr["Zip1"]) + "",
                              DeliveryAddress = Convert.ToString(dr["Name2"]) + "| " + Convert.ToString(dr["Mobile2"]) + "| " + Convert.ToString(dr["Landline2"]) + "| " + Convert.ToString(dr["Address12"]) + "| " + Convert.ToString(dr["Address22"]) + "| " + Convert.ToString(dr["City2"]) + "| " + Convert.ToString(dr["State2"]) + "| " + Convert.ToString(dr["Country2"]) + " - " + Convert.ToString(dr["Zip2"]),
                          }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLast10Orders", ex.Message);
        }
        return orders;
    }

    public static List<UserDeliveryAddress> GetDeliveryAddress(SqlConnection conGV, string oGuid)
    {
        List<UserDeliveryAddress> address = new List<UserDeliveryAddress>();
        try
        {
            string query = " Select * from UserBillingAddress Where OrderGuid = @OrderGuid";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                address = (from DataRow dr in dt.Rows
                           select new UserDeliveryAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               AddlInfo = Convert.ToString(dr["AddlInfo"]),
                               Address1 = Convert.ToString(dr["Address1"]),
                               Address2 = Convert.ToString(dr["Address2"]),
                               Company = Convert.ToString(dr["Company"]),
                               City = Convert.ToString(dr["City"]),
                               Country = Convert.ToString(dr["Country"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               Landline = Convert.ToString(dr["Landline"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               OrderGuid = Convert.ToString(dr["OrderGuid"]),
                               VATNo = Convert.ToString(dr["VATNo"]),
                               Zip = Convert.ToString(dr["Zip"]),
                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetDeliveryAddress", ex.Message);
        }
        return address;
    }

    public static List<UserBillingAddress> GetBillingAddress(SqlConnection conGV, string oGuid)
    {
        List<UserBillingAddress> address = new List<UserBillingAddress>();
        try
        {
            string query = " Select * from UserBillingAddress Where OrderGuid = @OrderGuid";

            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                address = (from DataRow dr in dt.Rows
                           select new UserBillingAddress()
                           {
                               Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                               AddedDateTime = Convert.ToDateTime(Convert.ToString(dr["AddedDateTime"])),
                               AddlInfo = Convert.ToString(dr["AddlInfo"]),
                               Address1 = Convert.ToString(dr["Address1"]),
                               Address2 = Convert.ToString(dr["Address2"]),
                               Company = Convert.ToString(dr["Company"]),
                               City = Convert.ToString(dr["City"]),
                               Country = Convert.ToString(dr["Country"]),
                               EmailId = Convert.ToString(dr["EmailId"]),
                               FirstName = Convert.ToString(dr["FirstName"]),
                               Landline = Convert.ToString(dr["Landline"]),
                               LastName = Convert.ToString(dr["LastName"]),
                               Mobile = Convert.ToString(dr["Mobile"]),
                               OrderGuid = Convert.ToString(dr["OrderGuid"]),
                               OtherInfo = Convert.ToString(dr["OtherInfo"]),
                               VATNo = Convert.ToString(dr["VATNo"]),
                               Zip = Convert.ToString(dr["Zip"]),

                           }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetBillingAddress", ex.Message);
        }
        return address;
    }

    public static int GetOrderCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Orders Where  OrderStatus!= 'Initiated'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderCount", ex.Message);
        }
        return x;
    }

    public static int GetCustomerCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from Customers Where  Status!= 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetCustomerCount", ex.Message);
        }
        return x;
    }

    public static int GetProductCount(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = " Select * from ProductDetails Where  Status!= 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            x = dt.Rows.Count;
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductCount", ex.Message);
        }
        return x;
    }

    public static decimal GetTotalSales(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Sum(TRY_CONVERT(decimal(10,2), TotalPrice)) as TotalPrice from Orders Where  OrderStatus != 'Initiated' and OrderStatus != 'Cancelled' and OrderStatus != 'Pending' and (Status !='Deleted' or Status is null)";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["TotalPrice"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static decimal NoOfBlogs(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from AddBlogs Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }


    public static decimal ContactUs(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from ProdEnq";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "ContactUs", ex.Message);
        }
        return x;
    }

    public static decimal NoOfReviews(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from ProductReview Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetTotalSales", ex.Message);
        }
        return x;
    }

    public static decimal NoOfEmailSubscribed(SqlConnection conGV)
    {
        decimal x = 0;
        try
        {
            string query = " Select Count(Id) as cntB from EmailSubscribe Where  Status != 'Deleted'";
            SqlCommand cmd = new SqlCommand(query, conGV);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                decimal cnt = 0;
                decimal.TryParse(Convert.ToString(dt.Rows[0]["cntB"]), out cnt);
                x = cnt;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "NoOfEmailSubscribed", ex.Message);
        }
        return x;
    }

    public static MonthlyChart GetMonthlyValue(SqlConnection conGV)
    {
        MonthlyChart chart = new MonthlyChart();
        try
        {
            int[] oSts = new int[6];
            int initiated = 0, inprocess = 0, dispatched = 0, delivered = 0, cancelled = 0, pending = 0;
            DateTime toDayDate = TimeStamps.UTCTime();
            DateTime stDate = toDayDate.AddMonths(-11);
            DateTime newStDate = new DateTime(stDate.Year, stDate.Month, 1);



            string query1 = @"Select top 1 (Select Count(Id) from Orders Where OrderStatus='Initiated' and (Status !='Deleted' or Status is  null)) As Initiated,
	(Select Count(Id) from Orders Where OrderStatus='Delivered' and (Status !='Deleted' or Status is  null)) As Delivered, 
	(Select Count(Id) from Orders Where OrderStatus='In Process' and (Status !='Deleted' or Status is  null)) As InProcess, 
		(Select Count(Id) from Orders Where OrderStatus='Dispatched' and (Status !='Deleted' or Status is  null)) As Dispatched, 
		(Select Count(Id) from Orders Where OrderStatus='Pending' and (Status !='Deleted' or Status is  null)) As Pending, 
		(Select Count(Id) from Orders Where OrderStatus='Cancelled' and (Status !='Deleted' or Status is  null)) As Cancelled from Orders ";
            SqlCommand cmd1 = new SqlCommand(query1, conGV);
            SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                int.TryParse(Convert.ToString(dt1.Rows[0]["Initiated"]), out initiated);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Delivered"]), out delivered);
                int.TryParse(Convert.ToString(dt1.Rows[0]["InProcess"]), out inprocess);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Dispatched"]), out dispatched);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Pending"]), out pending);
                int.TryParse(Convert.ToString(dt1.Rows[0]["Cancelled"]), out cancelled);
                oSts[0] = initiated;
                oSts[1] = pending;
                oSts[2] = inprocess;
                oSts[3] = dispatched;
                oSts[4] = delivered;
                oSts[5] = cancelled;

            }
            else
            {
                oSts[0] = 0;
                oSts[1] = 0;
                oSts[2] = 0;
                oSts[3] = 0;
                oSts[4] = 0;
                oSts[5] = 0;
            }
            chart.OrderStatus = oSts;

            string query = "Select Sum(TRY_CONVERT(decimal(10,2), TotalPrice)) SaleAmount, Month(OrderOn) Month_, Year(OrderOn) Year_ from Orders Where (OrderOn Between @StartDate and @EndDate) and (Status !='Deleted' or Status is null) and (OrderStatus !='Cancelled' and OrderStatus !='Pending' and OrderStatus !='Initiated') Group By Month(OrderOn),  Year(OrderOn)  order by Year(OrderOn) Desc, Month(OrderOn) desc";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@StartDate", SqlDbType.NVarChar).Value = newStDate.ToString("dd/MMM/yyyy");
            cmd.Parameters.AddWithValue("@EndDate", SqlDbType.NVarChar).Value = toDayDate.ToString("dd/MMM/yyyy");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                string[] dmons = new string[12];
                decimal[] sMts = new decimal[12];
                for (DateTime dtts = newStDate; dtts <= toDayDate;)
                {
                    var calls = dt.AsEnumerable().Where(v => ((v.Field<int>("Month_") == dtts.Month) && (v.Field<int>("Year_") == dtts.Year)));
                    if (calls.Count() > 0)
                    {
                        var sl = calls.Select(x => new { SaleAmount = x.Field<decimal>("SaleAmount") }).FirstOrDefault();

                        decimal saleAmt = sl != null ? sl.SaleAmount : 0;
                        dmons[i] = dtts.ToString("MMM yy");
                        sMts[i] = saleAmt;
                    }
                    else
                    {
                        dmons[i] = dtts.ToString("MMM yy");
                        sMts[i] = 0;
                    }
                    i++;
                    dtts = dtts.AddMonths(1);
                }

                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;


            }
            else
            {
                string[] dmons = null;
                decimal[] sMts = null;
                int i = 0;
                for (DateTime dtts = newStDate; dtts <= toDayDate; dtts.AddMonths(1))
                {
                    dmons[i] = dtts.ToString("MMM yy");
                    sMts[i] = 0;
                    i++;
                }
                chart.MonthNYear = dmons;
                chart.MonthNYearSale = sMts;
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetMonthlyValue", ex.Message);
        }
        return chart;
    }

}


public class MonthlyChart
{
    public string[] MonthNYear { get; set; }
    public decimal[] MonthNYearSale { get; set; }
    public int[] OrderStatus { get; set; }

}