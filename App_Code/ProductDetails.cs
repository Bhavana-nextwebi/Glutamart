using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ProductDetails
/// </summary>
public class ProductDetails
{
    //public ProductDetails()
    //{
    //    //
    //    // TODO: Add constructor logic here
    //    //
    //}


    public int Id { get; set; }
    public string Category { get; set; }
    public string ItemNo { get; set; }
    public string ProductName { get; set; }
    public string ProductUrl { get; set; }
    public string PStatus { get; set; }
    public string TaxGroup { get; set; }
    public string Durability { get; set; }
    public string ProductForm { get; set; }
    public string DeliveryTime { get; set; }
    public string PageTitle { get; set; }
    public string MetaKeys { get; set; }
    public string MetaDesc { get; set; }
    public string ShortDesc { get; set; }
    public string Tags { get; set; }
    public string Stock { get; set; }
    public string Featured { get; set; }
    public string ColorName { get; set; }
    public string ThumbImage { get; set; }
    public int ProductOrder { get; set; }
    public string PriceId { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string FullDesc { get; set; }
    public DateTime AddedOn { get; set; }
    public string AddedIP { get; set; }
    public string Status { get; set; }
    public List<ProductPrices> Price { get; set; }




    #region Admin ProductDetails region


    /// <summary>
    /// Get last inserted  Product id from db  
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>Get last inserted  Product id</returns>
    public static int GetLastProductId(SqlConnection conGV)
    {
        int lastId = 0;
        try
        {

            string query = "Select top 1 Id From ProductDetails Where Status='Active' Order by Id Desc"; 
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if(dt.Rows.Count > 0)
                {
                    lastId = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"]));
                } 
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetLastProductId", ex.Message);
        }
        return lastId;
    }

    /// <summary>
    /// Get all  Product from db  
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ProductDetails> GetAllProductAdmin(SqlConnection conGV)
    {
        List<ProductDetails> products = new List<ProductDetails>();
        try
        {

            string query = "Select * From ProductDetails Where Status='Active' Order by ProductName";
            //string query = "Select * from ProductDetails where Status='Active' Order by ProductName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductDetails()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                Category = Convert.ToString(dr["Category"]),
                                ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                ItemNo = Convert.ToString(dr["ItemNo"]),
                                PStatus = Convert.ToString(dr["PStatus"]),
                                Durability = Convert.ToString(dr["Durability"]),
                                ProductForm = Convert.ToString(dr["ProductForm"]),
                                TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                DeliveryTime = Convert.ToString(dr["DeliveryTime"]),
                                PageTitle = Convert.ToString(dr["PageTitle"]),
                                MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                ColorName = Convert.ToString(dr["ColorName"]),
                                Tags = Convert.ToString(dr["Tags"]),
                                Stock = Convert.ToString(dr["Stock"]),
                                Featured = Convert.ToString(dr["Featured"]),
                                ThumbImage = Convert.ToString(dr["ThumbImage"]),
                                FullDesc = Convert.ToString(dr["FullDesc"]),
                                AddedIP = Convert.ToString(dr["AddedIP"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                Status = Convert.ToString(dr["Status"])
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProduct", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Get all  Product from db  
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ProductDetails> GetAllProduct(SqlConnection conGV)
    {
        List<ProductDetails> products = new List<ProductDetails>();
        try
        {
            #region Old Code
            //string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active'   ";
            #endregion

            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc from ProductDetails as pd left outer join (select * from ProductPrices where Status='Active') as pp on pp.ProductId= pd.Id Where pd.Status='Active'";


            //string query = "Select * from ProductDetails where Status='Active' Order by ProductName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductDetails()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                Category = Convert.ToString(dr["Category"]),
                                ProductUrl = Convert.ToString(dr["ProductUrl"]),
                                ItemNo = Convert.ToString(dr["ItemNo"]),
                                PStatus = Convert.ToString(dr["PStatus"]),
                                Durability = Convert.ToString(dr["Durability"]),
                                ProductForm = Convert.ToString(dr["ProductForm"]),
                                TaxGroup = Convert.ToString(dr["TaxGroup"]),
                                DeliveryTime = Convert.ToString(dr["DeliveryTime"]),
                                PageTitle = Convert.ToString(dr["PageTitle"]),
                                MetaKeys = Convert.ToString(dr["MetaKeys"]),
                                MetaDesc = Convert.ToString(dr["MetaDesc"]),
                                ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                ColorName = Convert.ToString(dr["ColorName"]),
                                Tags = Convert.ToString(dr["Tags"]),
                                Stock = Convert.ToString(dr["Stock"]),
                                ProductOrder = Convert.ToString(dr["ProductOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dr["ProductOrder"])),
                                Featured = Convert.ToString(dr["Featured"]),
                                ThumbImage = Convert.ToString(dr["ThumbImage"]),
                                FullDesc = Convert.ToString(dr["FullDesc"]),
                                AddedIP = Convert.ToString(dr["AddedIP"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                Status = Convert.ToString(dr["Status"]),
                                PriceId = Convert.ToString(dr["Pid"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProduct", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Get a single  Product for a partcular id
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">Product Id</param>
    /// <returns>Get a single  Product</returns>
    public static List<ProductDetails> GetProduct(SqlConnection conGV, string prod)
    {
        List<ProductDetails> products = new List<ProductDetails>();
        try
        {
            decimal ids = 0;
            decimal.TryParse(prod, out ids);
            string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc from ProductDetails as pd left outer join (select * from ProductPrices where Status='Active') as pp on pp.ProductId= pd.Id Where pd.Status='Active' and ( pd.Id=@Id or  pd.ProductUrl=@ProductUrl or  pd.ProductName=@ProductName)";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = ids;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = prod;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = prod;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    ProductDetails pro = new ProductDetails
                    {
                        Id = Convert.ToInt32(Convert.ToString(dt.Rows[0]["Id"])),
                        Category = Convert.ToString(dt.Rows[0]["Category"]),
                        ProductName = Convert.ToString(dt.Rows[0]["ProductName"]),
                        ProductUrl = Convert.ToString(dt.Rows[0]["ProductUrl"]),
                        ItemNo = Convert.ToString(dt.Rows[0]["ItemNo"]),
                        PStatus = Convert.ToString(dt.Rows[0]["PStatus"]),
                        Durability = Convert.ToString(dt.Rows[0]["Durability"]),
                        ProductForm = Convert.ToString(dt.Rows[0]["ProductForm"]),
                        DeliveryTime = Convert.ToString(dt.Rows[0]["DeliveryTime"]),
                        PageTitle = Convert.ToString(dt.Rows[0]["PageTitle"]),
                        MetaKeys = Convert.ToString(dt.Rows[0]["MetaKeys"]),
                        TaxGroup = Convert.ToString(dt.Rows[0]["TaxGroup"]),
                        MetaDesc = Convert.ToString(dt.Rows[0]["MetaDesc"]),
                        ShortDesc = Convert.ToString(dt.Rows[0]["ShortDesc"]),
                        Tags = Convert.ToString(dt.Rows[0]["Tags"]),
                        ActualPrice = Convert.ToString(dt.Rows[0]["ActualPrice"]),
                        DiscountPrice = Convert.ToString(dt.Rows[0]["DiscountPrice"]),
                        PriceId = Convert.ToString(dt.Rows[0]["Pid"]),
                        ProductOrder = Convert.ToString(dt.Rows[0]["ProductOrder"]) == "" ? 0 : Convert.ToInt32(Convert.ToString(dt.Rows[0]["ProductOrder"])),
                        ProductSize = Convert.ToString(dt.Rows[0]["ProductSize"]),  
                        SizeDesc = Convert.ToString(dt.Rows[0]["SizeDesc"]),
                        Stock = Convert.ToString(dt.Rows[0]["Stock"]),
                        ColorName = Convert.ToString(dt.Rows[0]["ColorName"]),
                        Featured = Convert.ToString(dt.Rows[0]["Featured"]),
                        ThumbImage = Convert.ToString(dt.Rows[0]["ThumbImage"]),
                        FullDesc = Convert.ToString(dt.Rows[0]["FullDesc"]),
                        AddedIP = Convert.ToString(dt.Rows[0]["AddedIP"]),
                        AddedOn = Convert.ToDateTime(Convert.ToString(dt.Rows[0]["AddedOn"])),
                        Status = Convert.ToString(dt.Rows[0]["Status"]),
                        Price = GetProductPrice(conGV, Convert.ToString(dt.Rows[0]["Id"]))
                    };
                    products.Add(pro);
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProduct", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Insert an Product to database
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="pro">Product properties</param>
    /// <returns>No of rows excuted</returns>
    public static int InsertProduct(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ProductDetails (ProductOrder,Category,TaxGroup,ItemNo,ProductName,ProductUrl,PStatus,Durability,ProductForm,DeliveryTime,PageTitle,MetaKeys,MetaDesc,ShortDesc,Tags,Stock,Featured,ColorName,ThumbImage,FullDesc,AddedOn, AddedIP,Status) values(@ProductOrder,@Category,@TaxGroup,@ItemNo,@ProductName,@ProductUrl,@PStatus,@Durability,@ProductForm,@DeliveryTime,@PageTitle,@MetaKeys,@MetaDesc,@ShortDesc,@Tags,@Stock,@Featured,@ColorName,@ThumbImage,@FullDesc,@AddedOn, @AddedIP,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ItemNo", SqlDbType.NVarChar).Value = pro.ItemNo;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = pro.Category;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = pro.ProductName;
                cmd.Parameters.AddWithValue("@TaxGroup", SqlDbType.NVarChar).Value = pro.TaxGroup;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = pro.ProductUrl;
                cmd.Parameters.AddWithValue("@PStatus", SqlDbType.NVarChar).Value = pro.PStatus;
                cmd.Parameters.AddWithValue("@Durability", SqlDbType.NVarChar).Value = pro.Durability;
                cmd.Parameters.AddWithValue("@ProductForm", SqlDbType.NVarChar).Value = pro.ProductForm;
                cmd.Parameters.AddWithValue("@DeliveryTime", SqlDbType.NVarChar).Value = pro.DeliveryTime;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = pro.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = pro.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = pro.MetaDesc;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = pro.ShortDesc;
                cmd.Parameters.AddWithValue("@Tags", SqlDbType.NVarChar).Value = pro.Tags;
                cmd.Parameters.AddWithValue("@Stock", SqlDbType.NVarChar).Value = pro.Stock;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = pro.Featured;
                cmd.Parameters.AddWithValue("@ColorName", SqlDbType.NVarChar).Value = pro.ColorName;
                cmd.Parameters.AddWithValue("@ThumbImage", SqlDbType.NVarChar).Value = pro.ThumbImage;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = pro.FullDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = pro.AddedIP;
                cmd.Parameters.AddWithValue("@ProductOrder", SqlDbType.NVarChar).Value = pro.ProductOrder;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProduct", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific Product
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="pro">Product properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateProduct(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set TaxGroup=@TaxGroup, ProductName=@ProductName,Category=@Category,ProductUrl=@ProductUrl,PStatus=@PStatus,Durability=@Durability,ProductForm=@ProductForm,DeliveryTime=@DeliveryTime,PageTitle=@PageTitle,MetaKeys=@MetaKeys,MetaDesc=@MetaDesc,ShortDesc=@ShortDesc,Tags=@Tags,Stock=@Stock,Featured=@Featured,ColorName=@ColorName,ThumbImage=@ThumbImage,FullDesc=@FullDesc,AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                cmd.Parameters.AddWithValue("@ItemNo", SqlDbType.NVarChar).Value = pro.ItemNo;
                cmd.Parameters.AddWithValue("@TaxGroup", SqlDbType.NVarChar).Value = pro.TaxGroup;
                cmd.Parameters.AddWithValue("@Category", SqlDbType.NVarChar).Value = pro.Category;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = pro.ProductName;
                cmd.Parameters.AddWithValue("@ProductUrl", SqlDbType.NVarChar).Value = pro.ProductUrl;
                cmd.Parameters.AddWithValue("@PStatus", SqlDbType.NVarChar).Value = pro.PStatus;
                cmd.Parameters.AddWithValue("@Durability", SqlDbType.NVarChar).Value = pro.Durability;
                cmd.Parameters.AddWithValue("@ProductForm", SqlDbType.NVarChar).Value = pro.ProductForm;
                cmd.Parameters.AddWithValue("@DeliveryTime", SqlDbType.NVarChar).Value = pro.DeliveryTime;
                cmd.Parameters.AddWithValue("@PageTitle", SqlDbType.NVarChar).Value = pro.PageTitle;
                cmd.Parameters.AddWithValue("@MetaKeys", SqlDbType.NVarChar).Value = pro.MetaKeys;
                cmd.Parameters.AddWithValue("@MetaDesc", SqlDbType.NVarChar).Value = pro.MetaDesc;
                cmd.Parameters.AddWithValue("@ShortDesc", SqlDbType.NVarChar).Value = pro.ShortDesc;
                cmd.Parameters.AddWithValue("@Tags", SqlDbType.NVarChar).Value = pro.Tags;
                cmd.Parameters.AddWithValue("@Stock", SqlDbType.NVarChar).Value = pro.Stock;
                cmd.Parameters.AddWithValue("@Featured", SqlDbType.NVarChar).Value = pro.Featured;
                cmd.Parameters.AddWithValue("@ColorName", SqlDbType.NVarChar).Value = pro.ColorName;
                cmd.Parameters.AddWithValue("@ThumbImage", SqlDbType.NVarChar).Value = pro.ThumbImage;
                cmd.Parameters.AddWithValue("@FullDesc", SqlDbType.NVarChar).Value = pro.FullDesc;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = pro.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProduct", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update an specific Product order
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="pro">Product properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateProductOrder(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductDetails Set  ProductOrder=@ProductOrder  Where ProductName=@ProductName ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductOrder", SqlDbType.NVarChar).Value = pro.ProductOrder;
                cmd.Parameters.AddWithValue("@ProductName", SqlDbType.NVarChar).Value = pro.ProductName;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductOrder", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete a specific Product (Update status as delete)
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="cat">Product properties</param>
    /// <returns>No of rows executed</returns>
    public static int DeleteProduct(SqlConnection conGV, ProductDetails pro)
    {
        int result = 0;

        try
        {
            string query = "Update ProductDetails Set Status=@Status, AddedOn=@AddedOn, AddedIP=@AddedIP Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@AddedIP", SqlDbType.NVarChar).Value = pro.AddedIP;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProduct", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// To Get Last id of ProductDetails
    /// </summary>
    /// <param name="conGV"></param>
    /// <returns>Last id of product table</returns>
    public static int GetProductLastId(SqlConnection conGV)
    {
        int x = 0;
        try
        {
            string query = "Select Max(id) as mid from ProductDetails";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    int mid = 0;
                    int.TryParse(Convert.ToString(dt.Rows[0]["mid"]), out mid);
                    x = (mid + 1);
                }
                else
                {
                    x = 1;
                }
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetProductLastId", ex.Message);
        }
        return x;
    }

    /// <summary>
    /// Get all  Product from db  
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <returns>All list</returns>
    public static List<ProductListing> GetAllProductListed(SqlConnection conGV, ProductListingFilter filter)
    {
        List<ProductListing> products = new List<ProductListing>();
        try
        {
            decimal pageSize = 12;

            string tags = filter.Tags == "" ? "" : filter.Tags;

            string sort = filter.Sorts == null ? "" : filter.Sorts;
            string srt = " ORDER BY Try_Convert(decimal, ProductOrder) ";
            if (sort == "name")
            {
                srt = " ORDER BY ProductName ";
            }
            else if (sort == "Product Name Asc")
            {
                srt = " ORDER BY ProductName ";
            }
            else if (sort == "Product Name Desc")
            {
                srt = " ORDER BY ProductName Desc";
            }
            else if (sort == "Price Low")
            {
                srt = " ORDER BY try_convert(decimal(10,2), pp.DiscountPrice)  ";
            }
            else if (sort == "Price High")
            {
                srt = " ORDER BY try_convert(decimal(10,2), pp.DiscountPrice) Desc ";
            }
            else if (sort == "Stock")
            {
                srt = " ORDER BY Stock Desc ";
            }

            string category = filter.Category == null ? "" : filter.Category.ToLower() == "all" ? "" : filter.Category;

            string color = filter.Color == null ? "" : filter.Color.TrimEnd('|');
            string clr = "";
            if (color.TrimEnd('|') == "")
            {
                color = "";
            }
            else
            {
                clr = "";
                int lng = 0;
                for (int i = 0; i < color.Split('|').Length; i++)
                {
                    if (color.Split('|')[i] != "")
                    {
                        lng = 1;
                        string xi = (color.TrimEnd('|').Split('|').Length > (i + 1)) ? " or " : "";
                        clr += " pd.ColorName like '%" + color.Split('|')[i] + "%' " + xi;
                    }
                }
                if (lng == 1)
                {
                    color = " and (" + clr + ") ";
                }
            }

            decimal sPr = 0, ePr = 0;
            string minPrice = filter.StartPrice == null ? "" : filter.StartPrice;
            string maxPrice = filter.EndPrice == null ? "" : filter.EndPrice;
            decimal.TryParse(minPrice, out sPr);
            decimal.TryParse(maxPrice, out ePr);
            ePr = ePr == 0 ? 500000 : ePr;

            #region Old Code(18/09/2021)
            //string query = "Select top " + pageSize + " * from (select  ROW_NUMBER() OVER( " + srt + " ) as RowNum, pd.*, pp.Id as Pid, (Select top 1  BigImage from ProductImages where ProductId=pd.id Order by Id desc) as UImage, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc, (Select Count( pd.id ) from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active' and (@cat='' or Category=@cat)  and (@Tags='' or Tags like '%'+@Tags+'%') " + color + " and (try_convert(decimal(12,2), DiscountPrice)  >  @sPr and try_convert(decimal(12,2), DiscountPrice) < @ePr ) " +
            //   " ) as recordCount " +
            //   " from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE  p.ProductId = pd.Id  and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active'  and (@cat='' or Category=@cat)  and (@Tags='' or Tags like '%'+@Tags+'%')  " + color + "  and (try_convert(decimal(12,2), DiscountPrice)  >  @sPr and try_convert(decimal(12,2), DiscountPrice) < @ePr ) " +
            //   " ) as x WHERE RowNum > " + (pageSize * (filter.pno - 1));
            #endregion

            string query = "Select top " + pageSize + " * from (select  ROW_NUMBER() OVER( " + srt + " ) as RowNum, pd.*, pp.Id as Pid, (Select top 1  BigImage from ProductImages where ProductId=pd.id Order by Id desc) as UImage, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc, (Select Count( pd.id ) from ProductDetails as pd left outer join (select * from ProductPrices where Status='Active') as pp on pp.ProductId= pd.Id  Where pd.Status='Active' and (@cat='' or Category=@cat)  and (@Tags='' or Tags like '%'+@Tags+'%') " + color + "  and ((try_convert(decimal(12,2), DiscountPrice)>@sPr or ''='') and (try_convert(decimal(12,2), DiscountPrice)<@ePr or ''='')) " +
             " ) as recordCount " +
             " from ProductDetails as pd left outer join (select * from ProductPrices where Status='Active') as pp on pp.ProductId= pd.Id  Where pd.Status='Active' and (@cat='' or Category=@cat)  and (@Tags='' or Tags like '%'+@Tags+'%')  " + color + " and ((try_convert(decimal(12,2), DiscountPrice)>@sPr or ''='') and (try_convert(decimal(12,2), DiscountPrice)<@ePr or ''='')) " +
             " ) as x WHERE RowNum > " + (pageSize * (filter.pno - 1));


            // string query = "Select pd.*, pp.Id as Pid, pp.ActualPrice, pp.DiscountPrice, ProductSize, SizeDesc from ProductDetails as pd inner join  ProductPrices as pp on pp.ProductId= pd.Id and pp.Id = (SELECT TOP 1 p.id FROM ProductPrices p  WHERE p.ProductId = pd.Id and p.Status='Active' ORDER BY try_convert(decimal(10,2), p.DiscountPrice )) Where pd.Status='Active'";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@cat", SqlDbType.NVarChar).Value = category;
                cmd.Parameters.AddWithValue("@sPr", SqlDbType.NVarChar).Value = sPr;
                cmd.Parameters.AddWithValue("@ePr", SqlDbType.NVarChar).Value = ePr;
                cmd.Parameters.AddWithValue("@Tags", SqlDbType.NVarChar).Value = tags;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductListing()
                            {
                                Id = Convert.ToString(dr["Id"]),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                Category = Convert.ToString(dr["Category"]),
                                ProductUrl = CommonModel.seourl(Convert.ToString(dr["ProductUrl"]).ToLower()),
                                ItemNo = Convert.ToString(dr["ItemNo"]),
                                PStatus = Convert.ToString(dr["PStatus"]),
                                Durability = Convert.ToString(dr["Durability"]),
                                ProductForm = Convert.ToString(dr["ProductForm"]),
                                TotalProducts = Convert.ToString(dr["recordCount"]),
                                DeliveryTime = Convert.ToString(dr["DeliveryTime"]),
                                ShortDesc = Convert.ToString(dr["ShortDesc"]),
                                Color = Convert.ToString(dr["ColorName"]),
                                Tags = Convert.ToString(dr["Tags"]),
                                Stock = Convert.ToString(dr["Stock"]),
                                Featured = Convert.ToString(dr["Featured"]),
                                ThumbImage = Convert.ToString(dr["ThumbImage"]) == "" ? Convert.ToString(dr["UImage"]) : Convert.ToString(dr["ThumbImage"]),
                                PriceId = Convert.ToString(dr["Pid"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductListed", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Update Product quantity
    /// </summary>
    /// <param name="conGV"></param>
    /// <param name=""></param>
    /// <returns></returns>
    public static int UpdateProductQuantity(SqlConnection conGV, string orderid)
    {
        int x = 0;
        try
        {
            List<OrderItems> oItems = Reports.GetOrderItems(conGV, orderid);
            foreach (var oItem in oItems)
            {
                SqlCommand cmdOrder = new SqlCommand("Update ProductDetails Set Stock=@Stock, Durability=@Durability Where  Id=@Id ", conGV);
                cmdOrder.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = oItem.ProductId;
                cmdOrder.Parameters.AddWithValue("@Stock", SqlDbType.NVarChar).Value = "No";
                cmdOrder.Parameters.AddWithValue("@Durability", SqlDbType.NVarChar).Value = "0";
                conGV.Open();
                x = cmdOrder.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductQuantity", ex.Message);
        }
        finally
        {
            conGV.Close();
        }
        return x;
    }


    #endregion

    #region Admin ProductImage region

    /// <summary>
    /// Get all product images from table
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="pid">product id</param>
    /// <returns>All product image rows</returns>
    public static List<ProductImages> GetAllProductImage(SqlConnection conGV, string pid)
    {
        List<ProductImages> products = new List<ProductImages>();
        try
        {
            string query = "Select * from ProductImages where ProductId=@ProductId Order by TRY_CONVERT(int,ProductImageOrder),id desc";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = pid;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductImages()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductId = Convert.ToString(dr["ProductId"]),
                                BigImage = Convert.ToString(dr["BigImage"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductImage", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Insert images to productiamges table
    /// </summary>
    /// <param name="conGV"></param>
    /// <param name="pro">ProductUmages properties</param>
    /// <returns>No of rows executed</returns>
    public static int InsertProductImage(SqlConnection conGV, ProductImages pro)
    {
        int result = 0;

        try
        {
            string query = "Insert Into ProductImages (ProductId,ProductImageOrder,BigImage,AddedOn) values(@ProductId,@ProductImageOrder,@BigImage,@AddedOn) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = pro.ProductId;
                cmd.Parameters.AddWithValue("@ProductImageOrder", SqlDbType.NVarChar).Value ="0";
                cmd.Parameters.AddWithValue("@BigImage", SqlDbType.NVarChar).Value = pro.BigImage;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductImage", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete images from ProductImages table
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">id of the row</param>
    /// <returns>no of rows executed</returns>
    public static int DeleteProductImage(SqlConnection conGV, int id)
    {
        int result = 0;

        try
        {
            string query = "Delete From ProductImages Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductImage", ex.Message);
        }
        return result;
    }
    #endregion

    #region Admin ProductPrice region

    /// <summary>
    /// Get all product prices from table
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="pid">product id</param>
    /// <returns>All ProductPrices rows</returns>
    public static List<ProductPrices> GetAllProductPrices(SqlConnection conGV, string pid)
    {
        List<ProductPrices> products = new List<ProductPrices>();
        try
        {
            string query = "Select * from ProductPrices where ProductId=@ProductId and Status='Active' Order by try_convert(decimal(5,2), DiscountPrice) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = pid;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductPrices()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductId = Convert.ToInt32(Convert.ToString(dr["ProductId"])),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                Status = Convert.ToString(dr["Status"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Get single row from price table
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="pid">Product Id </param>
    /// <returns></returns>
    public static List<ProductPrices> GetProductPrice(SqlConnection conGV, string id)
    {
        List<ProductPrices> products = new List<ProductPrices>();
        try
        {
            string query = "Select * from ProductPrices where Id=@Id  and Status='Active' Order by Id desc ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = id;
                DataTable dt = new DataTable();
                sda.Fill(dt);
                products = (from DataRow dr in dt.Rows
                            select new ProductPrices()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductId = Convert.ToInt32(Convert.ToString(dr["ProductId"])),
                                ActualPrice = Convert.ToString(dr["ActualPrice"]),
                                DiscountPrice = Convert.ToString(dr["DiscountPrice"]),
                                ProductSize = Convert.ToString(dr["ProductSize"]),
                                SizeDesc = Convert.ToString(dr["SizeDesc"]),
                                Status = Convert.ToString(dr["Status"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"]))
                            }).ToList();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductPrices", ex.Message);
        }
        return products;
    }

    /// <summary>
    /// Insert images to ProductPrices table
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="pro">ProductPrices properties</param>
    /// <returns>No of rows executed</returns>
    public static int InsertProductPrices(SqlConnection conGV, ProductPrices pro)
    {
        int result = 0;
        try
        {
            string query = "Insert Into ProductPrices (ProductId,ProductSize,SizeDesc, ActualPrice,DiscountPrice,AddedOn,Status) values(@ProductId,@ProductSize,@SizeDesc, @ActualPrice,@DiscountPrice,@AddedOn,@Status) ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = pro.ProductId;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = pro.ProductSize;
                cmd.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = pro.SizeDesc;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = pro.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = pro.DiscountPrice;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Active";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "InsertProductPrices", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Update price details of prodct
    /// </summary>
    /// <param name="conGV">DB connection</param>
    /// <param name="pro">ProductPrice properties</param>
    /// <returns>No of rows executed</returns>
    public static int UpdateProductPrices(SqlConnection conGV, ProductPrices pro)
    {
        int result = 0;
        try
        {
            string query = "Update ProductPrices Set ProductSize=@ProductSize,SizeDesc=@SizeDesc, ActualPrice=@ActualPrice,DiscountPrice=@DiscountPrice,AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = pro.Id;
                cmd.Parameters.AddWithValue("@ProductSize", SqlDbType.NVarChar).Value = pro.ProductSize;
                cmd.Parameters.AddWithValue("@SizeDesc", SqlDbType.NVarChar).Value = pro.SizeDesc;
                cmd.Parameters.AddWithValue("@ActualPrice", SqlDbType.NVarChar).Value = pro.ActualPrice;
                cmd.Parameters.AddWithValue("@DiscountPrice", SqlDbType.NVarChar).Value = pro.DiscountPrice;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = pro.AddedOn;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductPrices", ex.Message);
        }
        return result;
    }

    /// <summary>
    /// Delete images from ProductPrices table
    /// </summary>
    /// <param name="conGV">DB Connection</param>
    /// <param name="id">id of the row</param>
    /// <returns>no of rows executed</returns>
    public static int DeleteProductPrices(SqlConnection conGV, ProductPrices prices)
    {
        int result = 0;

        try
        {
            string query = "Update ProductPrices Set Status=@Status, AddedOn=@AddedOn Where Id=@Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@Id", SqlDbType.NVarChar).Value = prices.Id;
                cmd.Parameters.AddWithValue("@AddedOn", SqlDbType.NVarChar).Value = prices.AddedOn;
                cmd.Parameters.AddWithValue("@Status", SqlDbType.NVarChar).Value = "Deleted";
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "DeleteProductImage", ex.Message);
        }
        return result;
    }
    #endregion
}


public class ProductImages
{
    public int Id { get; set; }
    public string ProductId { get; set; }
    public string BigImage { get; set; }
    public int ProductImageOrder { get; set; }
    public string ProductName { get; set; }
    public DateTime AddedOn { get; set; }

    public static List<ProductImages> GetAllProductImagesByProId(SqlConnection conGV,string proId)
    {
        List<ProductImages> images = new List<ProductImages>();
        try
        {
           
            string query = "select *,(select top 1 ProductName from ProductDetails where id = ProductImages.ProductId ) as ProductName from ProductImages where ProductId = @ProductId";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductId", SqlDbType.NVarChar).Value = proId;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                images = (from DataRow dr in dt.Rows
                            select new ProductImages()
                            {
                                Id = Convert.ToInt32(Convert.ToString(dr["Id"])),
                                ProductId = Convert.ToString(dr["ProductId"]),
                                ProductImageOrder = Convert.ToString(dr["ProductImageOrder"]) == "" ? 10000 : Convert.ToInt32(Convert.ToString(dr["ProductImageOrder"])),
                                BigImage = Convert.ToString(dr["BigImage"]),
                                ProductName = Convert.ToString(dr["ProductName"]),
                                AddedOn = Convert.ToDateTime(Convert.ToString(dr["AddedOn"])),
                                
                            }).ToList();

            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "GetAllProductImagesByProId", ex.Message);
        }
        return images;
    }

    public static int UpdateProductImageOrder(SqlConnection conGV, ProductImages images)
    {
        int result = 0;
        try
        {
            string query = "Update ProductImages Set  ProductImageOrder=@ProductImageOrder  Where Id = @Id ";
            using (SqlCommand cmd = new SqlCommand(query, conGV))
            {
                cmd.Parameters.AddWithValue("@ProductImageOrder", SqlDbType.NVarChar).Value = images.ProductImageOrder;
            
                cmd.Parameters.AddWithValue("@Id", SqlDbType.Int).Value = images.Id;
                conGV.Open();
                result = cmd.ExecuteNonQuery();
                conGV.Close();
            }
        }
        catch (Exception ex)
        {
            ExceptionCapture.CaptureException(HttpContext.Current.Request.Url.PathAndQuery, "UpdateProductImageOrder", ex.Message);
        }
        return result;
    }
}

public class ProductPrices
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public DateTime AddedOn { get; set; }
    public string Status { get; set; }
}

public class ProductListingFilter
{
    public string Category { get; set; }
    public string Tags { get; set; }
    public string StartPrice { get; set; }
    public string EndPrice { get; set; }
    public string Color { get; set; }
    public string Sorts { get; set; }
    public int pno { get; set; }
}

public class ProductListing
{
    public string Id { get; set; }
    public string ItemNo { get; set; }
    public string Category { get; set; }
    public string ProductName { get; set; }
    public string Color { get; set; }
    public string ProductUrl { get; set; }
    public string PStatus { get; set; }
    public string Durability { get; set; }
    public string ProductForm { get; set; }
    public string DeliveryTime { get; set; }
    public string ShortDesc { get; set; }
    public string Tags { get; set; }
    public string Stock { get; set; }
    public string Featured { get; set; }
    public string ThumbImage { get; set; }
    public string PriceId { get; set; }
    public string ProductSize { get; set; }
    public string SizeDesc { get; set; }
    public string ActualPrice { get; set; }
    public string DiscountPrice { get; set; }
    public string TotalProducts { get; set; }
}

public class TopProducts
{
    public static List<ProductDetails> GetTopProducts()
    {
        var cList = new List<ProductDetails>()
        {
            new ProductDetails() { Id=142, ProductName = "Dr James Skin Whitening Glutathione Injection"},
            new ProductDetails() { Id=19,ProductName = "Vita Glow Skin Whitening Night Cream"},
            new ProductDetails() { Id=6,ProductName = "Glutathione Injection By Vesco Pharma Gluta C 1000 And Vitamin C" },
            new ProductDetails() { Id=200,ProductName = "Vesco Pharma Glutathione Booster Injection" },
            new ProductDetails() { Id=5,ProductName = "Collagen Injection By Vesco Pharma Collagen C And Vitamin C 1000mg" },
            new ProductDetails() { Id=165,ProductName = "Fast Weight Gain Capsules Advanced Formula for Men & Women" },
        };
        return cList;
    }
}