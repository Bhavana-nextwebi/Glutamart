<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="product-images-order.aspx.cs" Inherits="Admin_product_images_order" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="plugins/jquery-ui/jquery-ui.min.css" rel="stylesheet" />
    <style>
        .sortablev {
            list-style-type: none;
            margin: 0;
            float: left;
            margin-right: 10px;
            background-color: #efefef;
            border: 1px solid #ccc;
            padding: 5px;
            width: 100%;
            min-height: 200px;
            border-radius: 5px;
        }

            .sortablev li .maindiv {
                margin: 5px;
                /*   padding: 5px;
                background-color: #649718;
                background-image: linear-gradient(45deg, #649718 0%, #7dffe2 100%);
                color: #fff;

                */
                font-size: 12px;
                font-weight: 700;
                width: 100% !important;
                cursor: pointer;
                border-radius: 5px;
                box-shadow: 5px 10px 8px #888888;
            }

                .sortablev li .maindiv div {
                    width: 100% !important;
                    text-align: center;
                    padding: 8px 0px;
                }

                .sortablev li .maindiv img {
                    width: 100% !important;
                    border-radius: 0px;
                    max-height: 167px !important;
                    border: none;
                }


        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default, .ui-button, html .ui-button.ui-state-disabled:hover, html .ui-button.ui-state-disabled:active {
            border: none;
            background: none;
            padding: 5px;
        }

        @media only screen and (max-width: 767px) {
            .sortablev li .maindiv {
                height: auto !important;
            }

                .sortablev li .maindiv img {
                    height: auto !important;
                }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Re-Arrange Product Images Display Order</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-4">
                                <label>Category</label>
                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" AutoPostBack="true" MaxLength="100" class="form-control mb-2 mr-sm-2 " ID="ddlCategory">
                                    <asp:ListItem>- Select Category - </asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-4">
                                <label>Product Name</label>
                                <asp:DropDownList runat="server"  MaxLength="100" class="form-control mb-2 mr-sm-2 ddlProduct" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged" AutoPostBack="true" ID="ddlProduct">
                                <asp:ListItem>- Select Product - </asp:ListItem>
                                    </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-lg-12">
                                <ul id='left-defaults' class='dragula sortablev row'>
                                </ul>
                            </div>
                        </div>
                        <div class="row">


                            <div class="col-lg-12">
                                <input type="button" style="margin-top: 10px;" value="Update Order" id="Update" class="btn btn-primary" />

                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            PopulateCategory();
            var product = "";
            $("#Update").click(function (e) {
                e.preventDefault();
                $.each($('#left-defaults').find('li'), function () {
                    if (product == "") {
                        product = product + $(this).attr("data-id");
                    }
                    else {
                        product = product + "|" + $(this).attr("data-id");
                    }
                });

                ArrengeCategory(product);
            });
        });
        function ArrengeCategory(product) {

            var parameter = { "product": product };
            $.ajax({
                type: 'POST',
                url: "product-images-order.aspx/ProductImagesOrderUpdate",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                success: function (data) {
                    if (data.d == 0) {
                        alert("Product Images Arrenged Successfully");
                        PopulateCategory();

                    }
                    else {
                        alert("Something went wrong ! please try again later ..");
                    }
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                }

            });
        }



        function PopulateCategory() {
            var productId = $(".ddlProduct").val();
            var parameter = { "productId": productId };
            $.ajax({
                type: 'POST',
                url: "product-images-order.aspx/ProductImagesOrder",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data) {
                    var str = "";
                    for (var i = 0; i < data.d.length; i++) {

                        str = str + "<li data-id='" + data.d[i].Id + "' class='ui-state-default media  d-md-flex d-block text-sm-left text-center col-md-2'><div class='maindiv'><img src='/" + data.d[i].BigImage + "' alt='" + data.d[i].ProductId + "' class='img-responsive' style='max-width:100%;' /></div></li>";

                    }
                    $("#left-defaults").html(str);
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                }

            });
        }

    </script>
</asp:Content>


