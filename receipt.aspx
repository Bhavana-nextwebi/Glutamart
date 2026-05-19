<%@ Page Language="C#" AutoEventWireup="true" CodeFile="receipt.aspx.cs" Inherits="receipt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt - <%=strReceiptNo %></title>
    <style>
        body {
            background: #FFFFFF;
        }

        body, td, th, input, select, textarea, option, optgroup {
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 12px;
            color: #000000;
        }

        h1 {
            text-transform: uppercase;
            color: #CCCCCC;
            text-align: left;
            font-size: 24px;
            font-weight: normal;
            padding-bottom: 5px;
            margin-top: 0px;
            margin-bottom: 15px;
            border-bottom: 1px solid #CDDDDD;
            background-color: #f3f3f3;
        }

            h1 span {
                color: #333;
                float: right;
                padding: 25px 15px;
            }

        .store {
            width: 100%;
            margin-bottom: 20px;
        }

        .div2 {
            float: left;
            display: inline-block;
        }

        .div3 {
            float: right;
            display: inline-block;
            padding: 5px;
        }

        .heading td {
            background: #f3f3f3;
        }

        .address, .product {
            border-collapse: collapse;
        }

        .address {
            width: 100%;
            margin-bottom: 20px;
            border-top: 1px solid #CDDDDD;
            border-right: 1px solid #CDDDDD;
        }

            .address th, .address td {
                border-left: 1px solid #CDDDDD;
                border-bottom: 1px solid #CDDDDD;
                padding: 5px;
                vertical-align: text-bottom;
            }

            .address td {
                width: 50%;
            }

        .product {
            width: 100%;
            margin-bottom: 20px;
            border-top: 1px solid #CDDDDD;
            border-right: 1px solid #CDDDDD;
        }

            .product td {
                border-left: 1px solid #CDDDDD;
                border-bottom: 1px solid #CDDDDD;
                padding: 5px;
            }
    </style>
    <script src="vendor/jquery/jquery.min.js"></script>

    <script>
        $(document).ready(function () {
            $("#Button1").click(function () {
                $("#Button1").css("display", "none");
                window.print();
                $("#Button1").css("display", "block");
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div style="page-break-after: always;">
            <h1>
                <img src="/img/logo.png" style="max-height: 60px; padding: 10px 5px 1px;" />
                <span>INVOICE - Glutamart</span></h1>
            <table class="store">
                <tr>
                    <td>Glutamart,
                        <br />
                      Address Line1
                        
                        <br />
                       Address Line2.
                       
                        <br />
                        E-mail : Glutamart.in@gmail.com
                        <br />
                        Tel: +91 9980 273747<br />
                        https://www.Glutamart.in</td>
                    <td align="right" valign="top">
                        <table>
                            <tr>
                                <td><b>Date:</b></td>
                                <td><%=orderDate %></td>
                            </tr>
                            <tr>
                                <td><b>Order number:</b></td>
                                <td><%=strOrderId %></td>
                            </tr>
                            <tr>
                                <td><b>Payment Mode:</b></td>
                                <td><%=payMode %></td>
                            </tr>
                            <tr>
                                <td><b>Receipt No:</b></td>
                                <td><%=strReceiptNo %></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table class="address">
                <tr class="heading">
                    <td width="50%"><b>Billing address</b></td>
                    <td width="50%"><b>Delivery address </b></td>
                </tr>
                <tr>
                    <td><%=strTo %>           </td>
                    <td><%=strDelAddress %> </td>
                </tr>
            </table>
            <table class="product">
                <tr class="heading">
                    <td><b>Designation</b></td>
                    <td align="right"><b>VAT.</b></td>
                    
                    <td align="right"><b>Quantity</b></td>
                    <td align="right"><b>Unit price</b></td>
                    <td align="right" colspan='2'><b>Total</b></td>
                </tr>
                <%=productDetails %>
                <tr>
                    <td align="right" colspan="4"><b>Subtotal:</b></td>
                    <td align="right">₹  <%=subTotal %></td>
                </tr>
                <%--<%=strCODCharge %>--%>
                <tr>
                    <td align="right" colspan="4"><b>Delivery charge:</b></td>
                    <td align="right">₹  <%=delCharge %></td>
                </tr>

                 <tr>
                    <td align="right" colspan="4"><b>Discount:</b></td>
                    <td align="right">- ₹  <%=strDiscount %></td>
                </tr>

                <tr>
                    <td align="right" colspan="4"><b>Taxable amount:</b></td>
                    <td align="right">₹  <%=strTaxableAmount %></td>
                </tr>
                <tr>
                    <td align="right" colspan="4"><b>VAT:</b></td>
                    <td align="right">₹  <%=TotalTaxes %></td>
                </tr>
                <tr>
                    <td align="right" colspan="4"><b>Total amount:</b></td>
                    <td align="right">₹  <%=FinalPrice %></td>
                </tr>
            </table>
            
            <table style="width: 100%">
                <tr style="border: none">
                    <td colspan="5" align="center">
                        <asp:Button ID="Button1" runat="server" Text="Print" /></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
