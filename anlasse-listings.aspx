<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage2.master" AutoEventWireup="true" CodeFile="anlasse-listings.aspx.cs" Inherits="anlasse_listings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <div id="breadcrumb" class="clearfix">
        <div class="container">
            <div class="breadcrumb clearfix">
                <ul class="ul-breadcrumb">
                    <li><a href="/Default.aspx" title="Home">Home</a></li>
                    <li><a href="javascript:void();" title="Anlässe">Category </a></li>
                    <li><span><%=strTagName %></span></li>
                </ul>
                <h2 class="bread-title"><%=strTagName %></h2>
            </div>
        </div>
    </div>

    <div id="columns" class="columns-container">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div id="left_column" class="sidebar col-lg-3 col-md-3">
                    <div id="categories_block_left" class="block">
                        <h4 class="title_block">Shop by category</h4>
                        <div class="block_content">
                            <ul class="list-block">
                                <%=strTags %>
                                <%--<li>
                                    <a href='#' title='Loose Flowers'>Infinity Collection <span class='count'>(15)</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#" title="Weddings">Blumenstraus<span class="count">(15)</span>
                                    </a>
                                </li>
                                <li>
                                    <a href="#" title="Clearance">Lowerbox Mit Frischen Blumen<span class="count">(15)</span>
                                    </a>
                                </li>--%>
                            </ul>
                        </div>
                    </div>
                    <!-- end categories_block_left -->
                    <div id="block_price_filter" class="block">
                        <h4 class="title_block">Shop by price range</h4>
                        <div class="block_content">
                            <%--<div id="slider-range" class="tiva-filter">
                                <label>Range:</label>
                                <div class="filter-item price-filter">
                                    <div class="layout-slider">
                                        <input id="price-filter" name="price" value="0;10000" />
                                    </div>
                                    <div class="layout-slider-settings"></div>
                                </div>
                            </div>--%>
                            <div class="widget-price-slider float-left">
                    <%--    <label>Price Range</label>--%>
                        <div  >
                            <div class="price_slider_wrapper">
                                <div aria-disabled="false" class="price_slider price_slider_amount ui-slider ui-slider-horizontal ui-widget ui-widget-content ui-corner-all">
                                    <div class="ui-slider-range ui-widget-header ui-corner-all"></div>
                                    <a href="#" class="ui-slider-handle ui-state-default ui-corner-all">
                                        <div style="" class="price_label"><span class="from"></span></div>
                                    </a>
                                    <a href="#" class="ui-slider-handle ui-state-default ui-corner-all">
                                        <div style="" class="price_label"><span class="to"></span></div>
                                    </a>
                                </div>
                                <div class="price_slider_amount addon">
                                    <input id="min_price" type="text" name="min_price" value="0" data-min="0" placeholder="Min price" style="display: none;">
                                    <input id="max_price" type="text" name="max_price" value="500000" data-max="500000" placeholder="Max price" style="display: none;">
                                    <input type="hidden" name="post_type" value="product">
                                </div>
                            </div>
                        </div>
                    </div>
                        </div>
                    </div>
                    
                        <div class="clearfix"></div>
                    <!-- end block_price_filter -->
                    <div id="block_color_filter" class="block">
                        <h4 class="title_block">Select by color</h4>
                        <div class="block_content">
                            <div class="list-block">
                                <asp:CheckBoxList ID="chkColor" runat="server">
                                </asp:CheckBoxList>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- end left_column -->
                <div id="center_column" class="col-lg-9 col-md-9">

                    <div class="content_sortPagiBar top clearfix">
                        <div class="pull-left hidden-xs">
                            <nav class="tiva-nav-tabs-box">
                                <ul class="nav tiva-nav-tabs" role="tablist">
                                    <li class=""><a href="#tiva-list" data-toggle="tab" id="noOfList" class="noOfList" aria-expanded="false">(0) Results found</a></li>
                                </ul>
                            </nav>
                        </div>
                        <div class="sort pull-right">
                            <div id="productsSortForm" class="form-inline pull-right">
                                <div class="select">
                                    <label for="selectProductSort">Sort by</label>
                                    <select id="selectProductSort" class="selectProductSort form-control">
                                        <option value="name" selected="selected">Name</option>
                                        <option value="Price Low">Price: Low to High</option>
                                        <option value="Price High">Price:  High to Low</option>
                                        <option value="Product Name Asc">Product name: A to Z</option>
                                        <option value="Product Name Desc">Product name: Z to A</option>
                                        <option value="Stock">In stock</option>
                                    </select>
                                </div>
                            </div>

                        </div>
                    </div>
                    <div class="tab-content">
                        <div class="tab-pane fade active in" id="tiva-grid">
                            <div class="row plist">
                                <%--<div class='type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4'>
                                    <div class='product-container'>
                                        <div class='left-block'>
                                            <div class='product-image-container'>
                                                <a class='product_img_link' href='product-detail.aspx' title='Queen rose - yellow'>
                                                    <img src='img/cate1/1.jpg' alt='Queen rose - yellow' class='img-responsive image-no-effect' width='480' height='640'>
                                                </a>
                                                <span class='label-new label'>New</span>
                                            </div>

                                        </div>
                                        <div class='right-block'>
                                            <div class='product-box'>
                                                <h5 class='name'>
                                                    <a class='product-name' href='product-detail.aspx' title='Queen rose - yellow'>Blumengruß „Dornröschen“
                                                    </a>
                                                </h5>
                                                <div class='content_price'>
                                                    <span class='price product-price'>€98.98</span>
                                                </div>
                                                <div class='product-detail'>
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class='delivery-time'><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class='product_comments clearfix'>
                                                    <a class='exclusive btn button btn-primary'><i class='zmdi zmdi-shopping-cart'></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Tulipa floriade - red">
                                                    <img src="img/cate1/2.jpg" alt="Tulipa floriade - red" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-sale label">Sale</span><span class="label-reduction label">-5%</span>
                                            </div>

                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Tulipa floriade - red">Blumengruß ,,Gloria"
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€28.98</span><span class="old-price product-price">€30.51</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Flowers Bouquet - pink">
                                                    <img src="img/cate1/3.jpg" alt="Flowers Bouquet - pink" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Flowers Bouquet - pink">Blumengruß ,,Rosy"
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€68.68</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Tulipa floriade - yellow">
                                                    <img src="img/cate1/4.jpg" alt="Tulipa floriade - yellow" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>

                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Tulipa floriade - yellow">Blumengruß ,,Katharina"
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€56.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Queen rose - pink">
                                                    <img src="img/cate1/5.jpg" alt="Queen rose - pink" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Queen rose - pink">Blumengruß ,,Bollywood"
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€26.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Bouquet rose">
                                                    <img src="img/cate1/6.jpg" alt="Bouquet rose" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Bouquet rose">Blumengruß ,,Rosalia
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€26.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Bouquet lavender">
                                                    <img src="img/cate1/7.jpg" alt="Bouquet lavender" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Bouquet lavender">Blumengruß ,,Stockholm"
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€56.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Bouquet Hydrangea - white">
                                                    <img src="img/cate1/8.jpg" alt="Bouquet Hydrangea - white" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Bouquet Hydrangea - white">Blumengruß „Moncheri“
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€26.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4">
                                    <div class="product-container">
                                        <div class="left-block">
                                            <div class="product-image-container">
                                                <a class="product_img_link" href="product-detail.aspx" title="Bouquet Hydrangea - violet white">
                                                    <img src="img/cate1/9.jpg" alt="Bouquet Hydrangea - violet white" class="img-responsive image-effect" width="480" height="640">
                                                </a>
                                                <span class="label-new label">New</span>
                                            </div>
                                        </div>
                                        <div class="right-block">
                                            <div class="product-box">
                                                <h5 class="name">
                                                    <a class="product-name" href="product-detail.aspx" title="Bouquet Hydrangea - violet white">Blumengruß „Leonardo“
                                                    </a>
                                                </h5>
                                                <div class="content_price">
                                                    <span class="price product-price">€26.28</span>
                                                </div>
                                                <div class="product-detail">
                                                    <p>inkl. MwSt. zzgl. Versandkosten</p>
                                                    <p class="delivery-time"><span>Lieferzeit</span>: 2 - 3 Werktage</p>
                                                </div>
                                                <div class="product_comments clearfix">
                                                    <a class="exclusive btn button btn-primary"><i class="zmdi zmdi-shopping-cart"></i>Add to cart</a>
                                                </div>
                                            </div>
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                            <!-- end row -->
                        </div>
                        <!-- end tiva-grid -->

                    </div>

                </div>
                <!-- end center_column -->
            </div>
        </div>
</asp:Content>

