using Ingenico.Connect.Sdk;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserCheckout
/// </summary>
public class UserCheckout
{
    public UserCheckout()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static int InsertCheckOutItem(SqlConnection conGV, CheckoutItems cItems)
    {
        int x = 0;
        try
        {
            SqlCommand cmdItem = new SqlCommand("Insert into OrderItems (OrderGuid,TaxGroup, ProductId,ProductName,ItemId,Qty,Price,Size,SizeDesc,AddedOn) values (@OrderGuid,@TaxGroup, @ProductId,@ProductName,@ItemId,@Qty,@Price,@Size,@SizeDesc,@AddedOn)", conGV);
            cmdItem.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = cItems.OrderGuid;
            cmdItem.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = cItems.ProductId;
            cmdItem.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = cItems.ProductName;
            cmdItem.Parameters.AddWithValue("@ItemId", SqlDbType.NVarChar).Value = cItems.ItemId;
            cmdItem.Parameters.AddWithValue("@TaxGroup", SqlDbType.NVarChar).Value = cItems.TaxGroup;
            cmdItem.Parameters.AddWithValue("@Qty", SqlDbType.NVarChar).Value = cItems.Qty;
            cmdItem.Parameters.AddWithValue("@Price", SqlDbType.NVarChar).Value = cItems.Price;
            cmdItem.Parameters.AddWithValue("@Size", SqlDbType.NVarChar).Value = cItems.Size;
            cmdItem.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = cItems.SizeDesc;
            cmdItem.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = cItems.AddedOn;
            conGV.Open();
            x = cmdItem.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertCheckOutItem", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return x;
    }

    public static int InsertBillingAddress(SqlConnection conGV, UserBillingAddress address)
    {
        int x = 0;
        try
        {
            SqlCommand cmdBuyer = new SqlCommand("Insert into UserBillingAddress (EmailId,UserGuid, OrderGuid,FirstName,LastName,Company,Landline,Mobile,Address1,Address2,City,Country,Zip,AddlInfo,VATNo,AddedDateTime) values (@EmailId,@UserGuid, @OrderGuid,@FirstName,@LastName,@Company,@Landline,@Mobile,@Address1,@Address2,@City,@Country,@Zip,@AddlInfo,@VATNo,@AddedDateTime)", conGV);
            cmdBuyer.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = address.OrderGuid;
            cmdBuyer.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = address.UserGuid;
            cmdBuyer.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = address.FirstName;
            cmdBuyer.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = address.LastName;
            cmdBuyer.Parameters.AddWithValue("@Company", SqlDbType.NVarChar).Value = address.Company;
            cmdBuyer.Parameters.AddWithValue("@Landline", SqlDbType.NVarChar).Value = address.Landline;
            cmdBuyer.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = address.Mobile;
            cmdBuyer.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = address.Address1;
            cmdBuyer.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = address.Address2;
            cmdBuyer.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = address.Country;
            cmdBuyer.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = address.City;
            cmdBuyer.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = address.Zip;
            cmdBuyer.Parameters.AddWithValue("@AddlInfo", SqlDbType.NVarChar).Value = address.AddlInfo;
            cmdBuyer.Parameters.AddWithValue("@VATNo", SqlDbType.NVarChar).Value = address.VATNo;
            cmdBuyer.Parameters.AddWithValue("@EmailId", SqlDbType.NVarChar).Value = address.EmailId;//
            cmdBuyer.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = address.AddedDateTime;
            conGV.Open();
            x = cmdBuyer.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertBillingAddress", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return x;
    }

    public static int InsertDeliveryAddress(SqlConnection conGV, UserDeliveryAddress address)
    {
        int x = 0;
        try
        {
            SqlCommand cmdBuyer = new SqlCommand("Insert into UserDeliveryAddress (UserGuid, OrderGuid,FirstName,LastName,Company,Landline,Mobile,Address1,Address2,City,Country,Zip,AddlInfo,VATNo,AddedDateTime) values (@UserGuid, @OrderGuid,@FirstName,@LastName,@Company,@Landline,@Mobile,@Address1,@Address2,@City,@Country,@Zip,@AddlInfo,@VATNo,@AddedDateTime)", conGV);
            cmdBuyer.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = address.OrderGuid;
            cmdBuyer.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = address.UserGuid;
            cmdBuyer.Parameters.AddWithValue("@FirstName", SqlDbType.NVarChar).Value = address.FirstName;
            cmdBuyer.Parameters.AddWithValue("@LastName", SqlDbType.NVarChar).Value = address.LastName;
            cmdBuyer.Parameters.AddWithValue("@Company", SqlDbType.NVarChar).Value = address.Company;
            cmdBuyer.Parameters.AddWithValue("@Landline", SqlDbType.NVarChar).Value = address.Landline;
            cmdBuyer.Parameters.AddWithValue("@Mobile", SqlDbType.NVarChar).Value = address.Mobile;
            cmdBuyer.Parameters.AddWithValue("@Address1", SqlDbType.NVarChar).Value = address.Address1;
            cmdBuyer.Parameters.AddWithValue("@Address2", SqlDbType.NVarChar).Value = address.Address2;
            cmdBuyer.Parameters.AddWithValue("@Country", SqlDbType.NVarChar).Value = address.Country;
            cmdBuyer.Parameters.AddWithValue("@City", SqlDbType.NVarChar).Value = address.City;
            cmdBuyer.Parameters.AddWithValue("@Zip", SqlDbType.NVarChar).Value = address.Zip;
            cmdBuyer.Parameters.AddWithValue("@AddlInfo", SqlDbType.NVarChar).Value = address.AddlInfo;
            cmdBuyer.Parameters.AddWithValue("@VATNo", SqlDbType.NVarChar).Value = address.VATNo;
            cmdBuyer.Parameters.AddWithValue("@AddedDateTime", SqlDbType.NVarChar).Value = address.AddedDateTime;
            conGV.Open();
            x = cmdBuyer.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertDeliveryAddress", ex.Message);
        }
        return x;
    }

    public static int CreateUserOrder(SqlConnection conGV, Orders order)
    {
        int x = 0;
        try
        {
            SqlCommand cmdOrder = new SqlCommand("Insert into Orders (OrderGuid,OrderId, UserGuid,OrderMax,ReceiptNo,RMax,SubTotalWithoutTax,SubTotal,CODCharges,Shipping,ShippingType,Tax,Discount,TotalPrice,PromoCode,UserType,OrderStatus,PaymentMode,PaymentId,PaymentStatus,OrderOn,LastUpdatedOn,OrderedIP,OtherInfo) values (@OrderGuid,@OrderId, @UserGuid,@OrderMax,@ReceiptNo,@RMax,@SubTotalWithoutTax,@SubTotal,@CODCharges,@Shipping,@ShippingType,@Tax,@Discount,@TotalPrice,@PromoCode,@UserType,@OrderStatus,@PaymentMode,@PaymentId,@PaymentStatus,@OrderOn,@LastUpdatedOn,@OrderedIP,@OtherInfo)", conGV);
            cmdOrder.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = order.OrderGuid;
            cmdOrder.Parameters.AddWithValue("@UserGuid", SqlDbType.NVarChar).Value = order.UserGuid;
            cmdOrder.Parameters.AddWithValue("@OrderId", SqlDbType.NVarChar).Value = order.OrderId;
            cmdOrder.Parameters.AddWithValue("@OrderMax", SqlDbType.NVarChar).Value = order.OrderMax;
            cmdOrder.Parameters.AddWithValue("@ReceiptNo", SqlDbType.NVarChar).Value = order.ReceiptNo;
            cmdOrder.Parameters.AddWithValue("@RMax", SqlDbType.NVarChar).Value = order.RMax;
            cmdOrder.Parameters.AddWithValue("@SubTotalWithoutTax", SqlDbType.NVarChar).Value = order.SubTotalWithoutTax;
            cmdOrder.Parameters.AddWithValue("@SubTotal", SqlDbType.NVarChar).Value = order.SubTotal;
            cmdOrder.Parameters.AddWithValue("@Shipping", SqlDbType.NVarChar).Value = order.Shipping;
            cmdOrder.Parameters.AddWithValue("@CODCharges", SqlDbType.NVarChar).Value = order.CODCharges;
            cmdOrder.Parameters.AddWithValue("@ShippingType", SqlDbType.NVarChar).Value = order.ShippingType;
            cmdOrder.Parameters.AddWithValue("@Tax", SqlDbType.NVarChar).Value = order.Tax;
            cmdOrder.Parameters.AddWithValue("@Discount", SqlDbType.NVarChar).Value = order.Discount;
            cmdOrder.Parameters.AddWithValue("@TotalPrice", SqlDbType.NVarChar).Value = order.TotalPrice;
            cmdOrder.Parameters.AddWithValue("@PromoCode", SqlDbType.NVarChar).Value = order.PromoCode;
            cmdOrder.Parameters.AddWithValue("@UserType", SqlDbType.NVarChar).Value = order.UserType;
            cmdOrder.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = order.OrderStatus;
            cmdOrder.Parameters.AddWithValue("@PaymentMode", SqlDbType.NVarChar).Value = order.PaymentMode;
            cmdOrder.Parameters.AddWithValue("@PaymentId", SqlDbType.NVarChar).Value = order.PaymentId;
            cmdOrder.Parameters.AddWithValue("@PaymentStatus", SqlDbType.NVarChar).Value = order.PaymentStatus;
            cmdOrder.Parameters.AddWithValue("@OrderOn", SqlDbType.NVarChar).Value = order.OrderOn;
            cmdOrder.Parameters.AddWithValue("@LastUpdatedOn", SqlDbType.NVarChar).Value = order.LastUpdatedOn;
            cmdOrder.Parameters.AddWithValue("@OrderedIP", SqlDbType.NVarChar).Value = order.OrderedIP;
            cmdOrder.Parameters.AddWithValue("@OtherInfo", SqlDbType.NVarChar).Value = order.OtherInfo;
            conGV.Open();
            x = cmdOrder.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "CreateUserOrder", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return x;
    }

    public static int UpdateUserOrder(SqlConnection conGV, Orders order)
    {
        int x = 0;
        try
        {
            SqlCommand cmdOrder = new SqlCommand("Update Orders Set hostedCheckoutId=@hostedCheckoutId, PaymentStatus=@PaymentStatus,PaymentId=@PaymentId,ReceiptNo=@ReceiptNo,RMax=@RMax, OrderStatus=@OrderStatus Where  OrderGuid=@OrderGuid ", conGV);
            cmdOrder.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = order.OrderGuid;
            cmdOrder.Parameters.AddWithValue("@PaymentStatus", SqlDbType.NVarChar).Value = order.PaymentStatus;
            cmdOrder.Parameters.AddWithValue("@PaymentId", SqlDbType.NVarChar).Value = order.PaymentId;
            cmdOrder.Parameters.AddWithValue("@hostedCheckoutId", SqlDbType.NVarChar).Value = order.hostedCheckoutId;
            cmdOrder.Parameters.AddWithValue("@ReceiptNo", SqlDbType.NVarChar).Value = order.ReceiptNo;
            cmdOrder.Parameters.AddWithValue("@RMax", SqlDbType.NVarChar).Value = order.RMax;
            cmdOrder.Parameters.AddWithValue("@OrderStatus", SqlDbType.NVarChar).Value = order.OrderStatus;
            conGV.Open();
            x = cmdOrder.ExecuteNonQuery();
            conGV.Close();
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateUserOrder", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return x;
    }

  

    public static string GetOrderId(SqlConnection conGV, string id)
    {
        string x = "";
        try
        {

            string query = "Select OrderId from Orders where OrderGuid=@id";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@id", SqlDbType.NVarChar).Value = id;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                x = dt.Rows[0]["OrderId"].ToString();
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOrderId", ex.Message);
        }
        return x;
    }

    public static string GetOMax(SqlConnection conGV)
    {
        string x = "";
        try
        {

            SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, OrderMax)) as mid from Orders", conGV);
            SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            if (dt3.Rows.Count > 0)
            {
                string cc = Convert.ToString(dt3.Rows[0]["mid"]);
                if (cc == "")
                {
                    cc = "0000";
                }
                x = (Convert.ToInt32(cc) + 1).ToString();
                if (x.Length <= 4)
                {
                    x = Convert.ToInt32(x).ToString("0000");
                }
            }

        }
        catch (Exception ex)
        {
            x = "0001";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetOMax", ex.Message);
        }
        return x;
    }

    public static string GetRMax(SqlConnection conGV)
    {
        string x = "";
        try
        {

            SqlCommand cmd3 = new SqlCommand("Select Max(try_convert(decimal, RMax)) as mid from Orders", conGV);
            SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
            DataTable dt3 = new DataTable();
            sda3.Fill(dt3);
            if (dt3.Rows.Count > 0)
            {
                string cc = Convert.ToString(dt3.Rows[0]["mid"]);
                if (cc == "")
                {
                    cc = "0000";
                }
                x = (Convert.ToInt32(cc) + 1).ToString();
                if (x.Length <= 4)
                {
                    x = Convert.ToInt32(x).ToString("0000");
                }
            }

        }
        catch (Exception ex)
        {
            x = "0001";
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetRMax", ex.Message);
        }
        return x;
    }

    public static string ProductDetails(SqlConnection conGV, string oGuid)
    {
        string pTable = "";
        try
        {

            string query = "Select oi.*, p.ProductName, p.Category from OrderItems as oi inner join ProductDetails as p on p.Id = oi.ProductId where  OrderGuid= @OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {

                    decimal p1 = Convert.ToDecimal(Convert.ToString(dr["Price"]) == "" ? "0" : Convert.ToString(dr["Price"]));

                    decimal qty = Convert.ToDecimal(Convert.ToString(dr["Qty"]));
                    decimal price = ((p1) * qty);



                    pTable += @"<tr valign='middle'><td align='left' valign='middle' style='float:left;width:60%;margin-bottom:10px;margin-top:20px;margin-bottom:25px;line-height:25px;' class='flexibleContainerCell'>
                                                                    <span style='font-size:16px;'><b>" + dr["ProductName"] + @"</b></span><br />
                                                                     " + dr["Size"] + @" : " + dr["SizeDesc"] + @"
                                                                </td>
                                                                <td align='left' valign='middle' style='float:left;width:20%;margin-bottom:10px;margin-top:20px;text-align:center' class='flexibleContainerCell'>" + dr["Qty"] + @"</td>
                                                                <td align='left' valign='middle' style='float:left;width:20%;margin-bottom:10px;margin-top:20px;text-align:center' class='flexibleContainerCell'>₹" + price + @" </td>
 </tr>";

                }

                pTable = @"<tr style='border-bottom:1px solid #573e40!important;margin-bottom:10px'>
                                                                <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:60%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500' class='flexibleContainerCell'>ITEM NAME </th>
                                                                <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:20%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500;text-align:center' class='flexibleContainerCell'> QUANTITY </th>
                                                                <th align='left' valign='top' style='border-bottom:1px solid #573e40!important;float:left;width:20%;color:#573e40;margin-bottom:10px;font-size:18px;font-weight:500;text-align:center' class='flexibleContainerCell'> SUB TOTAL </th>

                                                            </tr>" + pTable + "";
            }
        }
        catch (Exception ex)
        {

        }
        return pTable;
    }

    public static void SendToUser(SqlConnection conGV, string oGuid)
    {
        try
        {
            string query = "Select o.*, " +
                " b.FirstName+' '+b.LastName as Name1, b.EmailId, b.Mobile as Mobile1,  b.Landline as Landline1, b.Address1 as Address11, b.Address2 as Address21, b.City as City1, b.Country as Country1, b.Zip as Zip1, b.VATNo as VATNo1, b.Company as State1," +
                " d.FirstName+' '+d.LastName as Name2,   d.Mobile as Mobile2,  d.Landline as Landline2, d.Address1 as Address12, d.Address2 as Address22, d.City as City2, d.Country as Country2, d.Zip as Zip2, d.VATNo as VATNo2, d.Company as State2 " +
                "  from Orders as o inner join UserBillingAddress as b on b.OrderGuid = o.OrderGuid inner join UserDeliveryAddress as d on d.OrderGuid = o.OrderGuid where o.OrderGuid=@OrderGuid";
            SqlCommand cmd = new SqlCommand(query, conGV);
            cmd.Parameters.AddWithValue("@OrderGuid", SqlDbType.NVarChar).Value = oGuid;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string pType = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                string pTable = ProductDetails(conGV, oGuid);

                string address1 = "" + Convert.ToString(dt.Rows[0]["Name1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address11"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address21"]) + "<br>" + Convert.ToString(dt.Rows[0]["City1"]) + "," + Convert.ToString(dt.Rows[0]["State1"]) + "," + Convert.ToString(dt.Rows[0]["Country1"]) + "-" + Convert.ToString(dt.Rows[0]["Zip1"]) + "<br>" +  Convert.ToString(dt.Rows[0]["VATNo1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile1"]) + "<br>" + Convert.ToString(dt.Rows[0]["Landline1"]);
                string address2 = "" + Convert.ToString(dt.Rows[0]["Name2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address12"]) + "<br>" + Convert.ToString(dt.Rows[0]["Address22"]) + "<br>" + Convert.ToString(dt.Rows[0]["City2"]) + "," + Convert.ToString(dt.Rows[0]["State2"]) + "," +  Convert.ToString(dt.Rows[0]["Country2"]) + "-" + Convert.ToString(dt.Rows[0]["Zip2"]) + "<br>"  + Convert.ToString(dt.Rows[0]["VATNo2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Mobile2"]) + "<br>" + Convert.ToString(dt.Rows[0]["Landline2"]);


                decimal codCharge = 0;
                string cod = "";
                decimal.TryParse(Convert.ToString(dt.Rows[0]["CODCharges"]), out codCharge);

                if (codCharge > 0)
                {
                    cod = "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> COD Charges </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["CODCharges"]) + "</th></tr>";
                }

                string table = pTable + "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Sub Total </th><th align='left' valign='top' style='border-top: 1px solid #573e40!important;float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["SubTotal"]) + "</th></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Shipping & Handling </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Shipping"]) + "</th></tr>" +
                   cod +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'> Discount ('" + Convert.ToString(dt.Rows[0]["PromoCode"]) + "') </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["Discount"]) + "</th></tr>" +
                    "<tr style='padding-bottom:15px;'><td style='border-bottom: 1px solid #573e40!important;'><br /></td></tr>" +
                    "<tr style='padding-bottom:5px;border-top:1px solid #856869'><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;padding:1%;' class='flexibleContainerCell'>  Grand Total </th><th align='left' valign='top' style='float:left;width:46%;color:#856869;font-size:15px;text-align:right;padding:1%;' class='flexibleContainerCell'>₹" + Convert.ToString(dt.Rows[0]["TotalPrice"]) + "</th></tr>";

                Emails.BookingConfirmed(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, address1, address2);
                Emails.BookingConfirmedAdmin(Convert.ToString(dt.Rows[0]["OrderId"]), table + "", Convert.ToString(dt.Rows[0]["Name1"]), Convert.ToString(dt.Rows[0]["EmailId"]), Convert.ToString(dt.Rows[0]["TotalPrice"]), pType, address1, address2);
            }

        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "SendToUser", ex.Message);
        }
    }

    public static Client GetClient()
    {
        string apiKeyId = ConfigurationManager.AppSettings["apiKeyId"];// "ca7dd52f44f60043";
        string secretApiKey = ConfigurationManager.AppSettings["secretApiKey"]; //"TMCsWIvJVbiFVNqUhbkrwtvXQyamujizeQCCvNZ1P6w=";

        var configuration = Factory.CreateConfiguration(apiKeyId, secretApiKey);
        return Factory.CreateClient(configuration);
    }
}

public class CheckoutItems
{
    public int Id { get; set; }
    public string OrderGuid { get; set; }
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public string TaxGroup { get; set; }
    public string Size { get; set; }
    public string SizeDesc { get; set; }
    public string ItemId { get; set; }
    public string Qty { get; set; }
    public string Price { get; set; }
    public DateTime AddedOn { get; set; }
}

public class UserBillingAddress
{
    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string EmailId { get; set; }
    public string OrderGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Company { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Zip { get; set; }
    public string AddlInfo { get; set; }
    public string VATNo { get; set; }
    public string Landline { get; set; }
    public string Mobile { get; set; }
    public string OtherInfo { get; set; }
    public DateTime AddedDateTime { get; set; }
}

public class UserDeliveryAddress
{
    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string OrderGuid { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Company { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string Zip { get; set; }
    public string AddlInfo { get; set; }
    public string VATNo { get; set; }
    public string Landline { get; set; }
    public string Mobile { get; set; }
    public DateTime AddedDateTime { get; set; }
}

public class Orders
{
    public int Id { get; set; }
    public string UserGuid { get; set; }
    public string hostedCheckoutId { get; set; }
    public string OrderGuid { get; set; }
    public string OrderId { get; set; }
    public string OrderMax { get; set; } 
    public string UserName { get; set; }
    public string EmailId { get; set; }
    public string Contact { get; set; }
    public string LandLine { get; set; } 
    public string ReceiptNo { get; set; }
    public string RMax { get; set; }
    public string SubTotalWithoutTax { get; set; }
    public string SubTotal { get; set; }
    public string Shipping { get; set; }
    public string CODCharges { get; set; }
    public string ShippingType { get; set; }
    public string Tax { get; set; }
    public string Discount { get; set; }
    public string TotalPrice { get; set; }
    public string PromoCode { get; set; }
    public string UserType { get; set; }
    public string OrderStatus { get; set; }
    public string PaymentMode { get; set; }
    public string PaymentId { get; set; }
    public string PaymentStatus { get; set; }
    public DateTime OrderOn { get; set; }
    public DateTime LastUpdatedOn { get; set; }
    public string OrderedIP { get; set; }
    public string OtherInfo { get; set; }
    public string BillingAddress { get; set; }
    public string DeliveryAddress { get; set; }
}