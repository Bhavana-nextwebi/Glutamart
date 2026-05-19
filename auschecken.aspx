<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="auschecken.aspx.cs" Inherits="auschecken" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="columns" class="columns-container" style="padding-bottom: 50px;background:#f5f5f5; padding-top: 50px;">
        <div class="container">
            <div class="page-checkout checkout-page">
                <div class="row">
                    <div class="checkoutleft col-lg-7 col-md-8 col-sm-8 col-xs-12">
                        <h3 class="checkout-heading">Select Date</h3>
                        <div class="row">
                            <div class="col-md-4">
                                <asp:TextBox ID="txtDate" placeholder="Select Date" CssClass="form-control datepicker1 txtDate calendar-icon" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-7">
                                <h4>Select desired delivery date:</h4>
                            </div>
                        </div>
                        <p>Delivery note: Please note that the delivery by our shipping partner DHL may be delayed by 1 to 2 working days in exceptional cases.</p>
                        <h4>Addon Products:</h4>
                        <div class="addon-products">
                            <div class="row ">
                                <%=strZusatzprodukte %>
                                <%--<div class='type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4'>
                                    <div class='product-container'>
                                        <div class='left-block'>
                                            <div class='product-image-container'>
                                                <a class='product_img_link' title='Blumengruß'>
                                                    <img src='img/product/3.jpg' alt='Blumengruß' class='img-responsive image-no-effect' width='480' height='640'>
                                                </a>
                                            </div>
                                        </div>
                                        <div class='right-block'>
                                            <div class='product-box'>
                                                <h5 class='name'><a class='product-name' title='Blumengruß'>Armband</a></h5>
                                                <div class='content_price'><span class='price product-price'>€20.00</span></div>
                                                <div class='product-detail'>
                                                    <p class='delivery-time'>100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class='exclusive btn button btn-primary btnToCart' data-id='20' data-pid='26'><i class='fa fa-plus'></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/product/3.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Gin Cocktail-Set</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/product/3.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Blumengruß</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/product/3.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Einhorn Kondome</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/product/3.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Helium Luftballon</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/product/3.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Schokolade</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">100 g handgemachtes Popkorn Butterkaramell mit Tahiti-Vanille karamellisiert.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                        <h4>Possible greeting cards:</h4>
                        <div class="addon-products">
                            <div class="row">
                                <%=strGiftItem %>
                                <%--    <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/greeting.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Armband</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">Grußkarte mit Liebesmotiv und passendem Briefumschlag.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" title="Blumengruß">
                                                    <img src="img/greeting1.jpg" alt="Blumengruß" class="img-responsive image-no-effect" width="480" height="640">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name"><a class="product-name" title="Blumengruß">Gin Cocktail-Set</a></h5>
                                                <div class="content_price"><span class="price product-price">€20.00</span></div>
                                                <div class="product-detail">
                                                    <p class="delivery-time">Grußkarte zum Geburtstag und passendem Briefumschlag.</p>
                                                </div>
                                                <div><a class="exclusive btn button btn-primary btnToCart" data-id="20" data-pid="26"><i class="fa fa-plus"></i>Hinzufügen</a></div>

                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                        <div class="row">
                            <div id="center_column" class="col-lg-12 col-md-12">
                                <div class="content_sortPagiBar top clearfix">
                                    <div class="pull-left hidden-xs w-100percent">
                                        <nav class="tiva-nav-tabs-box">
                                            <ul class="nav tiva-nav-tabs checkout-tabs" role="tablist">
                                                <li class="active"><a href="#tiva-grid" data-toggle="tab" aria-expanded="true">Neutral greeting card
                                                    <br />
                                                    <span>Free of charge</span></a></li>
                                                <li class=""><a href="#tiva-list" data-toggle="tab" aria-expanded="false">No greeting card</a></li>
                                            </ul>
                                        </nav>
                                    </div>
                                </div>
                                <div class="tab-content">
                                    <div class="tab-pane fade active in" id="tiva-grid">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:TextBox ID="txtGrretingText" TextMode="MultiLine" CssClass="form-control height-120px" placeholder="Enter greeting text (optional):" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade" id="tiva-list">
                                        <div class="row">
                                        </div>
                                    </div>
                                </div>
                                <div class="checkout-box">
                                    <div class="row">
                                        <div class="col-md-9">
                                            <asp:TextBox ID="txtCoupon" placeholder="Promo code (optional)" CssClass="form-control txtCoupon" runat="server"></asp:TextBox>
                                            <span id="disStatus"></span>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Button ID="Button1" CssClass="exclusive btn button btn-primary btn-height btnCoupon" runat="server" Text="CHECK" />
                                        </div>
                                    </div>
                                </div>

                                <div class="seperator"></div>
                                <div class="actions-continue pull-right">

                                    <asp:LinkButton runat="server" ID="btnFurther" OnClick="btnFurther_Click" CssClass="btn btn-primary btn-proceed">Proceed</asp:LinkButton>

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="order-summary">
                            <h4>Ihre Bestellung</h4>
                            <div class="checkout-products miniCartList">
                                <%--<div class='single-product'>
                                    <div class='row'>
                                        <div class='col-md-3'>
                                            <img src='img/product/3.jpg' class='img-responsive' />
                                        </div>
                                        <div class='col-md-9'>
                                            <h5>Artistic Chocolate Pleasure</h5>
                                            <p>€20.00</p>
                                            <p>Qty - 1</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="single-product">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <img src="img/product/2.jpg" class="img-responsive" />
                                        </div>
                                        <div class="col-md-9">
                                            <h5>Armband</h5>
                                            <p>€20.00</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="single-product">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <img src="img/greeting.jpg" class="img-responsive" />
                                        </div>
                                        <div class="col-md-9">
                                            <h5>Gin Cocktail-Set</h5>
                                            <p>€40.00</p>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                            <div class="order-detail">

                                <div class="each-item-price">
                                    <div class="row">
                                        <div class="col-md-8">CartTotal</div>
                                        <div class="col-md-4 cSubTotal">₹0</div>
                                    </div>
                                </div>
                                <div class="each-item-price">
                                    <div class="row">
                                        <div class="col-md-8">Discount</div>
                                        <div class="col-md-4 cDiscount">- ₹0</div>
                                    </div>
                                </div>
                                <div class="each-item-price">
                                    <div class="row">
                                        <div class="col-md-8">Shipping costs</div>
                                        <div class="col-md-4 cShipping">₹0</div>
                                    </div>
                                </div>

                                <div class="seperator margin-bottom-12 margin-top-15">
                                </div>
                                <div class="each-item-price c-font-20">
                                    <div class="row">
                                        <div class="col-md-8">Delivery incl. value added tax.</div>
                                        <div class="col-md-4 cFTotal">₹0</div>
                                    </div>
                                </div>
                                <div class="delivery-detail">
                                    <p>
                                        Expected delivery on <span id="spDay"><%--Mi--%></span>,
                                        <br />
                                        <span id="spDate"><%=TimeStamps.UTCTime().ToString("dd/MMM/yyyy") %></span>
                                    </p>
                                </div>


                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="vendor/jquery/jquery.min.js"></script>
    <script src="vendor/flatpickr/flatpickr.js"></script>
    <script>

        var f1 = flatpickr(document.getElementsByClassName('datepicker1'), {
            //enableTime: true,
            //dateFormat: "d/M/Y",
            minDate: new Date("<%=strToday%>"),
        });
    </script>
    <script>
        $(document).ready(function () {

            $(".txtDate").change(function () {
                $("#spDate").empty();
                $("#spDate").append($(".txtDate").val());
                $(".txtCoupon").val("");
                $("#disStatus").empty();
                GetUserCart();
            });

            $(".OCart").click(function () {
                $(".txtCoupon").val("");
                $("#disStatus").empty();

            });

        });

    </script>

</asp:Content>

