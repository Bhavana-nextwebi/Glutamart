<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pay-now.aspx.cs" Inherits="pay_now" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <title>Glutamart</title>
    <meta name="keywords" content="Glutamart">
    <meta name="description" content="Glutamart">
    <meta name="author" content="Nextwebi">
    <link rel="shortcut icon" href="img/favicon.png" type="image/x-icon">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1">
    <link href="https://fonts.googleapis.com/css2?family=Didact+Gothic&display=swap" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css2?family=Inconsolata:wght@200;300;400;500;577;600;700;800;900&display=swap" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css2?family=Quicksand:wght@300;400;500;515;600;700&amp;display=swap" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Playfair+Display:ital,wght@0,400;0,500;0,600;0,700;0,800;0,900;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="vendor/bootstrap/css/bootstrap-theme.css">
    <link rel="stylesheet" href="vendor/font-awesome/css/font-awesome.min.css">
    <link rel="stylesheet" href="vendor/font-material/css/material-design-iconic-font.min.css">
    <link rel="stylesheet" href="vendor/owl.carousel/assets/owl.carousel.css">
    <link rel="stylesheet" href="vendor/magnific-popup/magnific-popup.css">
    <link rel="stylesheet" href="vendor/nivo-slider/css/nivo-slider.css">
    <link rel="stylesheet" href="vendor/nivo-slider/css/animate.css">
    <link rel="stylesheet" href="vendor/nivo-slider/css/style.css">
    <link rel="stylesheet" href="vendor/slider-range/css/jslider.css">
    <link rel="stylesheet" href="css/theme-global.css">
    <link rel="stylesheet" href="css/theme-animate.css">
    <link rel="stylesheet" href="css/theme-product.css">
    <link rel="stylesheet" href="css/theme-product-list.css">
    <link rel="stylesheet" href="css/theme-blog.css">
    <link rel="stylesheet" href="css/custom.css">
    <link rel="stylesheet" href="css/theme-responsive.css">
    <link rel="stylesheet" href="css/jquery-ui.min.css">

    <style> 
        .razorpay-payment-button {
            text-align: center;
            width: 185px;
            border: 1px solid #FF0090;
            margin-top: 10px;
            padding: 5px;
            /*box-shadow: 0 2px 4px 0 rgba(0, 0, 0, 0.23), 1px 1px 0 0 hsla(0, 0%, 100%, 0.2) inset;*/
            font-weight: 600;
            background: #FF0090;
            color: #fff;
        }
    </style>
</head>
<body>
    <div class="alert-success" id="success-alert" style="position: fixed; z-index: 999999999; width: 100%; top: 0; display: none">
        <button type="button" class="close" data-dismiss="alert">x</button>
        <p id="Successmessage" style="padding: 10px; text-align: center; margin-bottom: 0px"><strong>Erfolg! </strong>Produkt erfolgreich in den Warenkorb gelegt.</p>
    </div>
    <div id="all">
        <header id="top-header">
            <div class="header-topbar">
                <div class="container">
                    <div class="row">
                        <div class="col-lg-5 col-md-5 col-sm-6 col-xs-8">
                        </div>
                        <div class="col-lg-7 col-md-7 col-sm-6 col-xs-4">
                            <div class="header_user_info pull-right">
                                <div data-toggle="dropdown" class="dropdown-title">
                                </div>
                                <ul class="links">

                                    <li id="liAccount" runat="server" class="last">
                                        <a href="/my-profile.aspx" title="Login">Account</a>
                                    </li>
                                    <li id="liRegister" runat="server">
                                        <a href="/register.aspx" title="Register">Register</a>
                                    </li>

                                    <%--<li class="last">
                                            <a href="#" title="My wishlists">Wishlists</a>
                                        </li>--%>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="header-main">
                <div class="container">
                    <div class="row">
                        <div class="col-lg-3 col-md-3 col-sm-5 col-xs-5">
                            <div class="logo">
                                <a href="default.aspx" title="The Rosarium">
                                    <img class="img-responsive" src="img/logo.png" alt="">
                                </a>
                            </div>
                        </div>
                        <div class="col-lg-9 col-md-9 col-sm-7 col-xs-7">
                            <div class="topheader-navholder">
                                <div class="topheader-navholder-lf">
                                    <div id="liLogName" runat="server" class="block-cart dropdown-over pull-right">
                                        <div class="dropdown-title">
                                            <a href="#" title="Shopping cart">
                                                <span class="title-cart">
                                                    <img src="img/user-icon.png" />
                                                    <spn class="hidden-xs"><%=strUserName %></spn>
                                                </span>
                                            </a>
                                        </div>

                                    </div>
                                    <div id="liLogin" runat="server" class="block-cart dropdown-over pull-right">
                                        <div class="dropdown-title">
                                            <a href="login.aspx" title="Shopping cart">
                                                <span class="title-cart">
                                                    <img src="img/user-icon.png" /></span>
                                            </a>
                                        </div>
                                    </div>
                                    <div id="block-cart" class="block-cart dropdown-over pull-right">
                                        <div class="dropdown-title">
                                            <a href="#" title="Shopping cart">
                                                <span class="title-cart">
                                                    <img src="img/shopping-bag.png" /></span>
                                                <span class="ajax_cart_quantity crtQty">0</span>
                                            </a>
                                        </div>
                                    </div>


                                    <div id="search_block_top" onclick="document.getElementById('id01').style.display='block'" class="block-search dropdown-over pull-right">
                                        <div>
                                            <a href="#" title="Search">
                                                <img src="img/search-icon.png" /></a>
                                        </div>
                                        <%--<div class="dropdown-content">
                                                <div id="searchbox">
                                                    <div class="input-group">
                                                        <input class="search_query form-control" type="text" id="product" name="search_query" placeholder="Search" value="" autocomplete="off">
                                                        <div class="input-group-btn">
                                                            <button type="submit" name="submit_search" class="btn button btn-primary">Search</button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>--%>
                                    </div>
                                    <div id="id01" class="modal modal1">
                                        <div class="modal-content modal-content1 animate bg-white search-padding" action="" id="sign-in">
                                            <div class="container-fluid">
                                                <div class="imgcontainer">
                                                    <span onclick="document.getElementById('id01').style.display='none'" class="close close1" title="Close">&times;</span>
                                                </div>
                                                <div class="col-md-12" style="background: #fff; height: 100%">
                                                    <div class="row">
                                                        <div class="col-md-1 padding-right-0px">
                                                            <div class="search-icon">
                                                                <i class="fa fa-search"></i>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-11">
                                                            <input class="search_query form-control search-textbox" type="text" id="product" name="search_query" placeholder="Type your search here..." value="" autocomplete="off">
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <!-- end topheader-navholder-lf -->
                                <div class="topheader-navholder-rg">
                                    <span id="btn-menu"><i class="zmdi zmdi-menu"></i></span>
                                    <nav id="main-nav">
                                        <ul class="nav navbar-nav megamenu">
                                            <li><a href="Default.aspx">Home</a></li>
                                            <li><a href="#">About Us</a></li>
                                            <%--<li class="dropdown">
                                                    <a href="service.aspx">Service <b class="caret"></b></a>
                                                    <div id="dropdown-menu5" class="dropdown-menu">
                                                        <ul>
                                                            <li><a href="eventfloristik.aspx">Eventfloristik</a></li>
                                                            <li><a href="hochzeitsfloristik.aspx">Hochzeitsfloristik</a></li>
                                                            <li><a href="firmenfloristik.aspx">Firmen Abo</a></li>
                                                            <li><a href="muttertag.aspx">Muttertag</a></li>
                                                            <li><a href="trauerfloristik.aspx">Trauerfloristik</a></li>
                                                            <li><a href="adventfloristik.aspx">Adventfloristik</a></li>
                                                            <li><a href="valentinstag.aspx">Valentinstag</a></li>
                                                        </ul>
                                                    </div>
                                                </li>--%>
                                            <li class="dropdown aligned-fullwidth">
                                                <a href='#'>Women's <b class="caret"></b></a>
                                                <div id="dropdown-menu2" class="dropdown-menu">
                                                    <div class="row">
                                                        <div class="col-lg-12">
                                                            <div class="block-subcategories">
                                                                <div class="menu-title">
                                                                    <a href="/category/all" title="Shop by category">Shop by category</a>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <%=strLink2 %>
                                                        <%-- <div class="col-lg-4 col-md-4 col-sm-12 col-xs-12">
                                                                <div class="block-subcategories">
                                                                    <div class="menu-title">
                                                                        <a href="#" title="BLUMENSTRAUß">Shop by category</a>
                                                                    </div>
                                                                    <ul> 
                                                                        <li><a href="#" title="Bouquets 1">Kanchipuram silk sarees</a></li>
                                                                        <li><a href="#" title="Bouquets 2">Banarasi silk sarees</a></li>
                                                                        <li><a href="#" title="Bouquets 3">Mysore silk</a></li>
                                                                        <li><a href="#" title="Bouquets 3">Category name</a></li>
                                                                    </ul>
                                                                </div>
                                                            </div>
                                                            <div class="col-lg-4 col-md-4 col-sm-12 col-xs-12">
                                                                <div class="block-subcategories">
                                                                    <div class="menu-title visible-hidden">
                                                                        <a href="#" title="INFINITY COLLECTION">Mens collection</a>
                                                                    </div>
                                                                    <ul> 
                                                                        <li><a href="#" title="Bouquets 1">Chanderi silk</a></li>
                                                                        <li><a href="#" title="Bouquets 2">Lorem ipsum</a></li>
                                                                        <li><a href="#" title="Bouquets 3">Lorem ipsum</a></li>
                                                                         <li><a href="#" title="Bouquets 3">Category name</a></li>
                                                                    </ul>
                                                                </div>
                                                            </div>--%>
                                                        <!--<div class="col-lg-3 col-md-4 col-sm-12 col-xs-12">
                                                                <div class="block-subcategories">
                                                                    <div class="menu-title">
                                                                        <a href="/kategorie/FLOWERBOX-MIT-FRISCHEN-BLUMEN" title="Bouquets">BLUMENSTRAUS</a>
                                                                    </div>
                                                                    <ul>
                                                                       
                                                                        <%-- <li><a href="#" title="Bouquets 1">Flowerbox "Schnittblumen"</a></li>
                                                                        <li><a href="#" title="Bouquets 2">Flowerbox "Schnittblumen"</a></li>
                                                                        <li><a href="#" title="Bouquets 3">Flowerbox "Schnittblumen"</a></li>--%>
                                                                        <li><a href="/kategorie/FLOWERBOX-MIT-FRISCHEN-BLUMEN" title="FLOWERBOX MIT FRISCHEN BLUMEN" class="underline theme-color">View All <span>&raquo;</span> </a></li>
                                                                    </ul>
                                                                </div>
                                                            </div>-->
                                                        <div class="col-lg-3 col-md-4 col-sm-12 col-xs-4">
                                                            <img src="/img/menu-img.jpg" class="img-responsive" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </li>
                                            <li class="dropdown">
                                                <a href="#">Men's <b class="caret"></b></a>
                                                <div id="dropdown-menu5" class="dropdown-menu">
                                                    <ul>
                                                        <%=strLink1 %>
                                                        <%--<li><a href="#">Mens silk shirt</a></li>
                                                            <li><a href="#">Mens kurta set</a></li>
                                                            <li><a href="#">Mens silk dhoti</a></li>--%>
                                                    </ul>
                                                </div>
                                            </li>
                                            <li class="dropdown">
                                                <a href="#">Contact Us</a>
                                            </li>
                                            <%-- <li class="dropdown">
                                                    <a href="#">Pflegehinweis</a>
                                                </li>--%>
                                        </ul>
                                    </nav>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </header>


        <div id="breadcrumb" class="clearfix">
            <div class="container">
                <div class="breadcrumb clearfix">
                    <ul class="ul-breadcrumb">
                        <li><a href="Default.aspx" title="Home">Home</a></li>
                        <li><span>Payment</span></li>
                    </ul>
                    <h2 class="bread-title">Payment</h2>
                </div>
            </div>
        </div>

        <div class="columns-container" style="padding-bottom: 50px;">
            <div class="container">
                <div id="order-detail-content">
                    <div class="col-md-8">
                        <%=strCarts %>
                        <%--<div class='checkout-items'>
                                <div class='row'>
                                    <div class='col-md-3'>
                                        <img style='height: 100px;' src='img/saree3.jpg' class='img-responsive' />
                                    </div>
                                    <div class='col-md-6'>
                                        <h4>Kanchipattu Women Saree</h4>
                                        <p><b>₹2,000.00</b></p>

                                    </div>

                                </div>
                            </div>

                            <div class="checkout-items">
                                <div class="row">
                                    <div class="col-md-3">
                                        <img style="height: 100px;" src='img/saree3.jpg' class='img-responsive' />
                                    </div>
                                    <div class="col-md-6">
                                        <h4>Kanchipattu Women Saree</h4>
                                        <p><b>₹2,000.00</b></p>

                                    </div>

                                </div>
                            </div>--%>
                    </div>
                    <div class="col-md-4">
                        <div class="money-totals">
                            <div class="row">
                                <div class="col-md-9">
                                    <p>Order Subtotal</p>
                                </div>
                                <div class="col-md-3">
                                    <p class="checkout-price"><%=strSubTotal %></p>
                                </div>
                            </div>
                        </div>
                        <div class="money-totals">
                            <div class="row">
                                <div class="col-md-9">
                                    <p>Shipping</p>
                                </div>
                                <div class="col-md-3">
                                    <p class="checkout-price"><%=strShipping %></p>
                                </div>
                            </div>
                        </div>
                        <div class="money-totals">
                            <div class="row">
                                <div class="col-md-9">
                                    <p>Discount</p>
                                </div>
                                <div class="col-md-3">
                                    <p class="checkout-price">- <%=strDiscount %></p>
                                </div>
                            </div>
                        </div>

                        <div class="grand-total">
                            <div class="row">
                                <div class="col-md-9">
                                    <p class="margin-bottom-0">GRAND TOTAL</p>
                                </div>
                                <div class="col-md-3">
                                    <div class="checkout-price">
                                        <%=strTotal %>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="money-totals">
                            <div class="row">
                                <div class="col-md-12">
                                    <form action="payment-status.aspx" method="post">
                                        <input type="hidden" value="<%=Request.QueryString["order"]%>" name="orderIdd" />
                                        <input type="hidden" value="<%=buyerAmount %>" name="buyerAmount" />
                                        <script
                                            src="https://checkout.razorpay.com/v1/checkout.js"
                                            data-key="rzp_live_nMooh6Cu6Glp8l"
                                            data-amount="<%=buyerAmount %>"
                                            data-name="Razorpay"
                                            data-description="Purchase Description"
                                            data-order_id="<%=orderIdd%>"
                                            data-image="https://razorpay.com/favicon.png"
                                            data-prefill.name="<%=buyerName%>"
                                            data-prefill.email="<%=buyerEmail%>"
                                            data-prefill.contact="<%=BuyerMobile%>"
                                            data-theme.color="#F37254"></script>
                                        <input type="hidden" value="Hidden Element" id="btnSubmit1" name="hidden" />
                                        <script src="vendor/jquery/jquery.min.js"></script>
                                        <script>
                                            $(document).ready(function () {
                                                $(".razorpay-payment-button").click();
                                            });
                                        </script>
                                    </form>
                                </div>

                            </div>
                        </div>

                    </div>

                </div>
            </div>
        </div>


        <footer id="footer">
            <div class="footer-center">
                <div class="container">
                    <div class="row">

                        <div class="col-lg-3 col-md-3 col-sm-3 col-xs-12 col-sp-12">
                            <div class="footer-block block">
                                <h4 class="title_block">Quick Links</h4>
                                <ul class="toggle-footer list-group bullet">
                                    <li><a href="#" title="Our Policy">About</a></li>
                                    <li><a href="#" title="Gurantees">Contact</a></li>
                                    <li><a href="#" title="Gurantees">Blogs</a></li>
                                </ul>
                            </div>
                        </div>
                        <div class="col-lg-3 col-md-3 col-sm-3 col-xs-12 col-sp-12">
                            <div class="footer-block block">
                                <h4 class="title_block">Policies</h4>
                                <ul class="toggle-footer list-group bullet">
                                    <li><a href="#" title="Shipping Policy">Shipping Policy</a></li>
                                    <li><a href="#" title="Privacy Policy">Privacy Policy</a></li>
                                    <li><a href="#" title="Über uns">Terms & Conditions</a></li>
                                    <li><a href="#" title="Impressum">Disclaimer</a></li>
                                </ul>
                            </div>
                        </div>

                        <div class="col-lg-3 col-md-3 col-sm-3 col-xs-12 col-sp-12">
                            <div class="footer-block block">
                                <h4 class="title_block">Top Categories</h4>
                                <ul class="toggle-footer list-group bullet">
                                    <li><a href="#" title="Kanchipuram silk">Kanchipuram silk</a></li>
                                    <li><a href="#" title="Banaras silk">Banaras silk</a></li>
                                    <li><a href="#" title="Mysore silk">Mysore silk</a></li>
                                    <li><a href="#" title="Chanderi silk">Chanderi silk</a>
                                </ul>
                            </div>
                        </div>

                        <div class="col-lg-3 col-md-3 col-sm-3 col-xs-12 col-sp-12">
                            <div class="block-keep block">
                                <h4 class="title_block">Folloe us on</h4>

                            </div>
                            <div class="social_block">
                                <ul class="links">
                                    <li><a href="#" target="_blank"><em class="fa fa-facebook"></em><span class="unvisible">facebook</span> </a></li>
                                    <li><a href="#" target="_blank"><em class="fa fa-twitter"></em><span class="unvisible">twitter</span> </a></li>
                                    <li><a href="#" target="_blank"><em class="fa fa-google-plus"></em><span class="unvisible">google</span> </a></li>
                                    <li class="last"><a href="#" target="_blank"><em class="fa fa-instagram"></em><span class="unvisible">instagram</span> </a></li>
                                </ul>
                            </div>
                            <!-- end social_block -->
                        </div>
                    </div>
                </div>
            </div>
            <div class="footer-copyright">
                <div class="container">
                    <div class="row">
                        <div class="text-center col-lg-6 col-md-6 col-sm-6 col-xs-12 col-sp-12">
                            Copyrights © 2020 - All rights reserved.
                        </div>
                        <div class="text-center col-lg-6 col-md-6 col-sm-6 col-xs-12 col-sp-12">
                            Website designed by <a href="https://www.nextwebi.com/" title="Nextwebi IT Solutions Pvt. Ltd.">Nextwebi IT Solutions Pvt. Ltd.</a>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
        <div class="go-up">
            <a href="#"><i class="fa fa-chevron-up"></i></a>
        </div>
        <script src="vendor/jquery/jquery.min.js"></script>
        <script src="vendor/jquery/jquery-ui.min.js"></script>
        <script src="vendor/owl.carousel/owl.carousel.min.js"></script>
        <script src="vendor/magnific-popup/jquery.magnific-popup.js"></script>
        <script src="vendor/bootstrap/js/bootstrap.min.js"></script>
        <script src="vendor/nivo-slider/js/jquery.nivo.slider.js"></script>
        <script src="vendor/slider-range/js/tmpl.js"></script>
        <script src="vendor/slider-range/js/jquery.dependClass-0.1.js"></script>
        <script src="vendor/slider-range/js/draggable-0.1.js"></script>
        <script src="vendor/slider-range/js/jquery.slider.js"></script>
        <script src="js/theme.js"></script>
        <script src="js/custom.js"></script>
        <script type="text/javascript">

            var $video = $('video'),
                $window = $(window);

            $(window).resize(function () {
                var height = $window.height();
                $video.css('height', height);

                var videoWidth = $video.width(),
                    windowWidth = $window.width(),
                    marginLeftAdjust = (windowWidth - videoWidth) / 2;

                $video.css({
                    'height': height,
                    'marginLeft': marginLeftAdjust
                });
            }).resize();

            $('#search_block_top').click(function () {
                $("html, body").css({ "overflow-y": "hidden" });
            });
            $('.close1').click(function () {
                $("html, body").css({ "overflow-y": "visible" });
            });
        </script>
        <script>
            var modal = document.getElementById('id01');
            var modal1 = document.getElementById('id02');
            window.onclick = function (event) {
                if (event.target == modal1 || event.target == modal) {
                    modal1.style.display = "none";
                    modal.style.display = "none";
                }
            }
        </script>
    </div>

</body>
</html>
