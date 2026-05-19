<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage2.master" AutoEventWireup="true" CodeFile="product-detail.aspx.cs" Inherits="product_detail" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href="<%=Request.Url.ToString().ToLower() %>" />

    <script type="application/ld+json">
{
  "@context": "https://schema.org/", 
  "@type": "Product", 
  "name": "<%=strProductName %>",
  "image": "<%=strPImage %>",
  "description": "<%=Page.MetaDescription %>",
  "brand": "Glutamart",
  "sku": "<%=strItemNo1 %>",
  "offers": {
    "@type": "Offer",
    "url": "https://www.Glutamart.in<%=Request.Url.PathAndQuery %>",
    "priceCurrency": "INR",
    "price": "<%=strDiscount %>",
    "priceValidUntil": "2022-05-12",
    "availability": "https://schema.org/InStock",
    "itemCondition": "https://schema.org/NewCondition"
  },
  "aggregateRating": {
    "@type": "AggregateRating",
    "ratingValue": "4.8",
    "bestRating": "5",
    "worstRating": "3.5",
    "ratingCount": "1486"
  },
  "review": {
    "@type": "Review",
    "name": "Renuka",
    "reviewBody": "Very impressive <%=strProductName %>, I got expected result after using this.A big Thanks to Glutamart.in",
    "datePublished": "2020-10-11",
    "author": {"@type": "Person", "name": "Fatema"},
    "publisher": {"@type": "Organization", "name": "Aditya"}
  }
}
    </script>

    <style>
        /*.modal-backdrop.in {
    filter: alpha(opacity=50);
    opacity: 0;
}*/
        /*.modal-backdrop {
   
    background-color: #fff;
}*/
        .filter-form {
            background: #3C3C3B;
            padding: 12px 20px;
        }

        .blankstar {
            background-image: url(/img/blank_star.png);
            width: 16px;
            height: 16px;
        }

        .waitingstar {
            background-image: url(/img/half_star.png);
            width: 16px;
            height: 16px;
        }

        .shiningstar {
            background-image: url(/img/shining_star.png);
            width: 16px;
            height: 16px;
        }

        .rating {
            display: inline-block;
            width: 100%;
        }

        .rating_star {
            font-size: 0pt;
            width: 20px;
            height: 20px;
            margin: 0px;
            padding: 0px;
            cursor: pointer;
            display: block;
            background-repeat: no-repeat;
        }

        .rating_filled {
            background-image: url(/img/filled_star.png);
        }

        .rating_empty {
            background-image: url(/img/empty_star.png);
        }

        .panel-body p {
            padding-left: 10px;
        }

        .modal-content {
            width: 50%;
            margin: 0 auto;
        }

        .btn-default {
            margin: 0 auto;
        }

        .new-form {
            margin-top: 30px;
        }

        form label {
            font-weight: 600;
        }

        .new-form .form-control {
            width: 90%;
        }
        /*
        .modal {
    background: rgba(0,0,0,0.5);
}
        .form-sec input {
    width: 100%;
    margin: 10px 0px;
    
}*/
        .desc {
            margin-top: -66px;
        }

        hr.hr1 {
            margin-top: -3px;
            margin-bottom: 20px;
            border: 0;
            border-top: 2px solid #de6961;
            width: 9%;
            /* left: 0!important; */
            /* right: 0; */
            margin-left: auto;
            margin-right: auto;
        }
    </style>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:ScriptManager ID="jh" runat="server"></asp:ScriptManager>--%>

    <cc1:ToolkitScriptManager ID="tsm1" runat="server"></cc1:ToolkitScriptManager>
    <div id="breadcrumb" class="clearfix">
        <div class="container">
            <div class="breadcrumb clearfix">
                <ul class="ul-breadcrumb">
                    <li><a href="/Default.aspx" title="Home">Home</a></li>
                    <li><a href="/category/<%=strCatUrl %>" title="<%=strCategoryName %>"><%=strCategoryName %></a></li>
                    <li><span><%=strProductName %></span></li>
                </ul>
            </div>
        </div>
    </div>
    <!-- end breadcrumb -->

    <div id="columns" class="columns-container">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div class="pb-left-column col-xs-12 col-sm-12 col-md-6">
                    <div id="image-block" class="clearfix">
                        <div id="view_full_size">
                            <%=strBigImage %>
                            <%--<img src='/img/products/v1.jpg' alt='The Cottage Bouquet' class='img-responsive' width='470' height='627'>--%>
                        </div>
                    </div>
                    <!-- end #image-block -->
                    <div id="views_block" class="clearfix">
                        <div id="thumbs_list">
                            <ul id="thumbs_list_frame" class="list-inline">
                                <%=strGalleryImage %>
                                <%-- <li class='first'>
                                    <img src='/img/products/v1.jpg' alt='The Cottage Bouquet' class='img-responsive' width='102' height='136'>
                                </li>
                                <li>
                                    <img src="/img/products/v2.jpg" alt="The Cottage Bouquet" class="img-responsive" width="102" height="136">
                                </li>
                                <li>
                                    <img src="/img/products/v3.jpg" alt="The Cottage Bouquet" class="img-responsive" width="102" height="136">
                                </li>

                                <li class="last">
                                    <img src="/img/products/v4.jpg" alt="The Cottage Bouquet" class="img-responsive" width="102" height="136">
                                </li>--%>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="pb-center-column col-xs-12 col-sm-12 col-md-6">
                    <div class="pb-centercolumn">
                        <h1><%=strProductName %></h1>

                        <div class="price clearfix">
                            <p class="our_price_display" id="prcDiscount">
                                <%=strDiscountPrice %>
                            </p>
                            <p class="old_price" id="prcActual">
                                <%=strActualPrice %>
                            </p>
                        </div>
                        <!-- end price -->
                        <div class="product-boxinfo">
                            <%=strItemNo %>
                            <%=strStatus %>
                            <%=strStock %>
                            <%=strDurability %>
                            <%=strDeliveryTime %>
                            <%=strForm %>
                            <%=strColor %>
                        </div>
                        <!-- end product-boxinfo -->
                        <div id="short_description_block">
                            <%=strShortDesc %>
                        </div>

                        <!-- end short_description_block -->
                        <div class="box-info-product clearfix">
                            <%--<div id="attributes">

                                <div class="attribute_fieldset clearfix">
                                    <label class="attribute_label">Size</label>
                                    <div class="attribute_list">
                                        <select class="form-control changePrice" id="ddlPriceSize">
                                            <%=strPrices %>
                                            <%-- <option value='1'>M (15cm Durchmesser) 12xRosen</option>
                                            <option value="2">L (20cm Durchmesser) 18xRosen </option>
                                        </select>
                                    </div>
                                </div>
                            </div>--%>
                            <%--<div id="quantity_wanted_p">
                                <label>Quantity</label>
                                <div class="group-quantity">
                                    <a href="javascript:void();" class="btn status-enable btn-sm product_quantity_down qMinus">
                                        <i class="fa fa-caret-down"></i>
                                    </a>
                                    <input type="number" min="1" id="product_quantity" class="text form-control" value="1">
                                    <a href="javascript:void();" class="btn status-enable btn-sm product_quantity_down qPlus">
                                        <i class="fa fa-caret-up"></i>
                                    </a>
                                </div>
                            </div>--%>
                        </div>
                        <!-- end box-info-product -->
                        <%-- <div class="box-cart-bottom clearfix">
                            <%=strAddToCart %>
                        </div>--%>
                        <%--<div class="share-social" visible="false">
                            <span>Share this on:</span>
                            <div id="share"></div>
                        </div>--%>
                    </div>
                </div>
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                    <div class="desc">
                        <h3>DESCRIPTION</h3>
                    </div>
                    <div class="para">
                        <%-- <p>Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book.</p>
                        <p>Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book.</p>--%>
                        <%=strFullDesc %>
                    </div>
                </div>
            </div>
            <div class="row text-center">
                <h2>FAQ's</h2>

                <div class="panel-group" id="accordion" role="tablist" aria-multiselectable="true">
                    <%=strFaqs %>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4"></div>
                <div class="col-md-4 new-phone-sec">
                    <ul>
                        <li>
                            <a href="tel:+919663977155">
                                <img src="/img/category/phone-icon.png" alt="Alternate Text" /></a>
                            <a href="https://wa.me/+919663977155" target="_blank">
                                <img src="/img/category/whatsapp-new.png" alt="Alternate Text" /></a>

                        </li>
                        <li class="margin-top-10">
                            <span class="names">Sahil:</span> <a href="tel:+919663977155">+91 9663977155</a>

                        </li>
                        <%--  <li>
                            <span class="names">Zoya:</span> <a href="https://api.whatsapp.com/send?1=pt_BR&amp;phone=+919663977155&amp;text=Hi Glutamart, I am looking for your services. please contact me.">+91 7022277050</a>

                        </li>--%>
                    </ul>
                </div>
                <div class="col-md-4"></div>
                <div class="new-form">
                    <%--                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>--%>
                    <asp:Label ID="lblStat" runat="server" Width="100%" Visible="false"></asp:Label>
                    <div class="col-md-12 text-center">
                        <h3>Quick Enquiry</h3>

                        <hr class="hr1" />
                    </div>
                </div>
                <div class="col-md-3"></div>
                <div class="col-md-6">

                    <div class="form-group">
                        <label>Name*</label>
                        <asp:TextBox runat="server" CssClass="form-control" ID="txtName" placeholder="Enter Your Name*" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ControlToValidate="txtName" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>


                    </div>
                    <div class="form-group">
                        <label>Email</label>
                        <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" placeholder="Enter Your Email" />
                        <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Invalid Email address" ValidationGroup="contact" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>

                    </div>
                    <div class="form-group">
                        <label>Contact Number*</label>
                        <asp:TextBox runat="server" ID="txtNum" CssClass="form-control" placeholder="Enter Contact Number*" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" Display="Dynamic" ControlToValidate="txtNum" runat="server" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+" ValidationGroup="contact"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ControlToValidate="txtNum" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>

                        <%--        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txtNum" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>--%>
                    </div>
                    <div class="form-group">
                        <label>Message</label>
                        <asp:TextBox TextMode="MultiLine" runat="server" CssClass="form-control" placeholder="Message" ID="txtMessg"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <%--    <asp:Button ID="btnSub" Text="Submit" CssClass="btn btn-primary" runat="server" OnClick="btnSubmit_Click1"/>--%>
                        <asp:Button ID="btnSubmit" CssClass="btn btn-primary" ValidationGroup="contact" runat="server" Text="Submit" OnClick="btnSubmit_Click" />

                    </div>
                </div>
                <div class="col-md-3"></div>
            </div>

            <%--<div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                    <div class="tabs-top accordion-info">
                        <ul id="myTabs" class="nav nav-tabs" role="tablist">
                            <li role="presentation" class="active"><a href="#description" aria-controls="description" role="tab" data-toggle="tab">Description</a></li>
                            <li role="presentation"><a href="#additional-info" aria-controls="additional-info" role="tab" data-toggle="tab">Additional infomation</a></li>
                            <li role="presentation"><a href="#reviews" aria-controls="reviews" role="tab" data-toggle="tab">Reviews</a></li>
                            <li role="presentation"><a href="#faqs" aria-controls="faqs" role="tab" data-toggle="tab">FAQ's</a></li>
                        </ul>
                        <div class="tab-content">
                            <div role="tabpanel" class="tab-pane active" id="description">
                                <div class="panel-body">
                                    <%=strFullDesc %>
                                </div>
                            </div>
                            <%--<div role="tabpanel" class="tab-pane" id="additional-info">
                                <div class="panel-body">
                                    <div class="table-responsive">
                                        <table class="table table-bordered">
                                            <tbody>
                                                <tr class="odd">
                                                    <td>Artikel-Nr.</td>
                                                    <td>2309</td>
                                                </tr>
                                                <tr class="even">
                                                    <td>Zustand</td>
                                                    <td>Neuer Artikel</td>
                                                </tr>
                                                <tr class="odd">
                                                    <td>Haltbarkeit</td>
                                                    <td>ca. 1-3 Jahre.</td>
                                                </tr>
                                                <tr class="even">
                                                    <td>Form</td>
                                                    <td>rund-kompakt-gemischter Blumenstrauß</td>
                                                </tr>
                                                <tr class="odd">
                                                    <td>Farbe</td>
                                                    <td>rot-pink-grün</td>
                                                </tr>
                                                <tr class="even">
                                                    <td>Form</td>
                                                    <td>rund-kompakt-gemischter Blumenstrauß</td>
                                                </tr>
                                                <tr class="odd">
                                                    <td>Lieferzeit</td>
                                                    <td>2 - 3 Werktage</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                </div>
                            </div>
                            <div role="tabpanel" class="tab-pane" id="reviews">
                                <div class="panel-body">
                                    <div class="comments-review">
                                        <%=strReviews %>
                                        <%--<div class='comments-list'>
                                            <div class='media comments'>
                                                <div class='pull-left'>
                                                    <p class='avatar'>
                                                        <img src='img/default/avatar/avatar1.jpg' alt='' width='70' height='70'>
                                                    </p>
                                                    <div class='star_content'>
                                                        <div class='star star_on'></div>
                                                        <div class='star star_on'></div>
                                                        <div class='star star_on'></div>
                                                        <div class='star star_on'></div>
                                                        <div class='star star_on'></div>
                                                    </div>
                                                    <p class='author'>Tiva</p>
                                                </div>
                                                <div class='media-body'>
                                                    <p class='comment-datetime'>June 17, 2017</p>
                                                    <div class='comment-desc'>Look at the sunset, life is amazing, life is beautiful, life is what you make it. To succeed you must believe. When you believe, you will succeed. In life there will be road blocks but we will over come it. Celebrate success right, the only way, apple. The ladies always say Khaled you smell good, I use no cologne. Cocoa butter is the key. </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="comments-list">
                                            <div class="media comments">
                                                <div class="pull-left">
                                                    <p class="avatar">
                                                        <img src="img/default/avatar/avatar2.jpg" alt="" width="70" height="70">
                                                    </p>
                                                    <div class="star_content clearfix">
                                                        <div class="star star_on"></div>
                                                        <div class="star star_on"></div>
                                                        <div class="star star_on"></div>
                                                        <div class="star star_on"></div>
                                                        <div class="star star_on"></div>
                                                    </div>
                                                    <p class="author">Tiva</p>
                                                </div>
                                                <div class="media-body">
                                                    <p class="comment-datetime">June 17, 2017</p>
                                                    <div class="comment-desc">Look at the sunset, life is amazing, life is beautiful, life is what you make it. To succeed you must believe. When you believe, you will succeed. In life there will be road blocks but we will over come it. Celebrate success right, the only way, apple. The ladies always say Khaled you smell good, I use no cologne. Cocoa butter is the key. </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="review-form">
                                            <h4 class="title_block">Write a review</h4>
                                            <div class="reviews">
                                                <div id="form_review" class="form-validate width_common">
                                                    <div class="form-group">
                                                        <div class="col-md-12">
                                                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="form-group">
                                                        <label>Your rating</label>

                                                        <cc1:Rating ID="rating" CurrentRating="5" MaxRating="5"
                                                            StarCssClass="rating_star" CssClass="rating"
                                                            FilledStarCssClass="rating_filled"
                                                            EmptyStarCssClass="rating_empty"
                                                            WaitingStarCssClass="rating_empty"
                                                            runat="server">
                                                        </cc1:Rating>

                                                        <%-- <div class="star_content clearfix">
                                                            <div class="star"></div>
                                                            <div class="star"></div>
                                                            <div class="star"></div>
                                                            <div class="star"></div>
                                                            <div class="star"></div>
                                                        </div>
                                                    </div>
                                                    <div class="form-group">
                                                        <label>Your review<sup class="required">*</sup></label>
                                                        <asp:TextBox ID="comment" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="comment" SetFocusOnError="true" ValidationGroup="Review" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="form-group btn-send">
                                                        <asp:Button ID="btnReview" runat="server" ValidationGroup="Review" Text="Send your review" OnClick="btnReview_Click" class="btn btn-default" />

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div role="tabpanel" class="tab-pane" id="faqs">
                                <div class="panel-body">
                                     <div class="container">
  <div class="panel-group" id="accordion" role="tablist" aria-multiselectable="true">
      <%=strFaqs %>
   <%-- <div class='panel panel-default'>
      <div class='panel-heading' role='tab' id='headingOne'>
        <h4 class='panel-title'>
        <a role='button' data-toggle='collapse' data-parent='#accordion' href='#collapseOne' aria-expanded='true' aria-controls='collapseOne'>
          Collapsible Group Item #1
        </a>
      </h4>
      </div>
      <div id='collapseOne' class='panel-collapse collapse in' role='tabpanel' aria-labelledby='headingOne'>
        <div class='panel-body'>
          Anim pariatur cliche reprehenderit, enim eiusmod high life accusamus terry richardson ad squid. 3 wolf moon officia aute, non cupidatat skateboard dolor brunch. Food truck quinoa nesciunt laborum eiusmod. Brunch 3 wolf moon tempor, sunt aliqua put a bird
          on it squid single-origin coffee nulla assumenda shoreditch et. Nihil anim keffiyeh helvetica, craft beer labore wes anderson cred nesciunt sapiente ea proident. Ad vegan excepteur butcher vice lomo. Leggings occaecat craft beer farm-to-table,
          raw denim aesthetic synth nesciunt you probably haven't heard of them accusamus labore sustainable VHS.
        </div>
      </div>
    </div>
    <div class="panel panel-default">
      <div class="panel-heading" role="tab" id="headingTwo">
        <h4 class="panel-title">
        <a class="collapsed" role="button" data-toggle="collapse" data-parent="#accordion" href="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">
          Collapsible Group Item #2
        </a>
      </h4>
      </div>
      <div id="collapseTwo" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingTwo">
        <div class="panel-body">
          Anim pariatur cliche reprehenderit, enim eiusmod high life accusamus terry richardson ad squid. 3 wolf moon officia aute, non cupidatat skateboard dolor brunch. Food truck quinoa nesciunt laborum eiusmod. Brunch 3 wolf moon tempor, sunt aliqua put a bird
          on it squid single-origin coffee nulla assumenda shoreditch et. Nihil anim keffiyeh helvetica, craft beer labore wes anderson cred nesciunt sapiente ea proident. Ad vegan excepteur butcher vice lomo. Leggings occaecat craft beer farm-to-table,
          raw denim aesthetic synth nesciunt you probably haven't heard of them accusamus labore sustainable VHS.
        </div>
      </div>
    </div>
    <div class="panel panel-default">
      <div class="panel-heading" role="tab" id="headingThree">
        <h4 class="panel-title">
        <a class="collapsed" role="button" data-toggle="collapse" data-parent="#accordion" href="#collapseThree" aria-expanded="false" aria-controls="collapseThree">
          Collapsible Group Item #3
        </a>
      </h4>
      </div>
      <div id="collapseThree" class="panel-collapse collapse" role="tabpanel" aria-labelledby="headingThree">
        <div class="panel-body">
          Anim pariatur cliche reprehenderit, enim eiusmod high life accusamus terry richardson ad squid. 3 wolf moon officia aute, non cupidatat skateboard dolor brunch. Food truck quinoa nesciunt laborum eiusmod. Brunch 3 wolf moon tempor, sunt aliqua put a bird
          on it squid single-origin coffee nulla assumenda shoreditch et. Nihil anim keffiyeh helvetica, craft beer labore wes anderson cred nesciunt sapiente ea proident. Ad vegan excepteur butcher vice lomo. Leggings occaecat craft beer farm-to-table,
          raw denim aesthetic synth nesciunt you probably haven't heard of them accusamus labore sustainable VHS.
        </div>
      </div>
    </div>
  </div>
</div>
                                </div>
                            </div>
                        </div>
                        <!-- end tab-content -->
                    </div>
                    <!-- end  accordion-info-->
                </div>--%>
        </div>
        <!-- end row -->
        <div class="blockproductscategory related-products block">
            <h4 class="title_block">Our Top Products</h4>
            <div class="block_content">
                <div class="owl-row">
                    <div class="blockproductscategory_grid">
                        <%=strTop5Result %>
                        <%-- <div class='item'>
                                <div class='product-container'>
                                    <div class='left-block'>
                                        <div class='product-image-container'>
                                            <a class='product_img_link' href='page-detail.html' title='Tulipa floriade - red'>
                                                <img src='img/cate1/1.jpg' alt='Tulipa floriade - red' class='img-responsive image-effect' width='480' height='640'>
                                            </a>
                                            <span class='label-sale label'>Sale</span><span class='label-reduction label'>-5%</span>
                                        </div>

                                    </div>
                                    <div class='right-block'>
                                        <div class='product-box'>
                                            <h5 class='name'>
                                                <a class='product-name' href='page-detail.html' title='Tulipa floriade - red'>Tulipa floriade - red
                                                </a>
                                            </h5>
                                            <div class='content_price'>
                                                <span class='price product-price'>€28.98</span>
                                                <span class='old-price product-price'>€30.51</span>
                                            </div>
                                            <div class='product_comments clearfix'>
                                                <asp:Button ID='Button1' runat='server' class='exclusive btn button btn-primary' Text='Add to cart' />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="item">
                                <div class="product-container">
                                    <div class="left-block">
                                        <div class="product-image-container">
                                            <a class="product_img_link" href="page-detail.html" title="Queen rose - yellow">
                                                <img src="img/cate1/2.jpg" alt="Queen rose - yellow" class="img-responsive image-no-effect" width="480" height="640">
                                            </a>
                                            <span class="label-new label">New</span>
                                        </div>
                                    </div>
                                    <div class="right-block">
                                        <div class="product-box">
                                            <h5 class="name">
                                                <a class="product-name" href="page-detail.html" title="Queen rose - yellow">Queen rose - yellow
                                                </a>
                                            </h5>
                                            <div class="content_price">
                                                <span class="price product-price">€98.98</span>
                                            </div>
                                            <div class="product_comments clearfix">
                                                <asp:Button ID="Button2" runat="server" class="exclusive btn button btn-primary" Text="Add to cart" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="item">
                                <div class="product-container">
                                    <div class="left-block">
                                        <div class="product-image-container">
                                            <a class="product_img_link" href="page-detail.html" title="Flowers Bouquet - pink">
                                                <img src="img/cate1/3.jpg" alt="Flowers Bouquet - pink" class="img-responsive image-effect" width="480" height="640">
                                            </a>
                                            <span class="label-new label">New</span>
                                        </div>
                                    </div>
                                    <div class="right-block">
                                        <div class="product-box">
                                            <h5 class="name">
                                                <a class="product-name" href="page-detail.html" title="Flowers Bouquet - pink">Flowers Bouquet - pink</a>
                                            </h5>
                                            <div class="content_price">
                                                <span class="price product-price">€68.68</span>
                                            </div>
                                            <div class="product_comments clearfix">
                                                <asp:Button ID="Button3" runat="server" class="exclusive btn button btn-primary" Text="Add to cart" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="item">
                                <div class="product-container">
                                    <div class="left-block">
                                        <div class="product-image-container">
                                            <a class="product_img_link" href="page-detail.html" title="Tulipa floriade - yellow">
                                                <img src="img/cate1/4.jpg" alt="Tulipa floriade - yellow" class="img-responsive image-effect" width="480" height="640">
                                            </a>
                                            <span class="label-new label">New</span>
                                        </div>
                                    </div>
                                    <div class="right-block">
                                        <div class="product-box">
                                            <h5 class="name">
                                                <a class="product-name" href="page-detail.html" title="Tulipa floriade - yellow">Tulipa floriade - yellow
                                                </a>
                                            </h5>
                                            <div class="content_price">
                                                <span class="price product-price">€56.28</span>
                                            </div>
                                            <div class="product_comments clearfix">
                                                <asp:Button ID="Button4" runat="server" class="exclusive btn button btn-primary" Text="Add to cart" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="item">
                                <div class="product-container">
                                    <div class="left-block">
                                        <div class="product-image-container">
                                            <a class="product_img_link" href="page-detail.html" title="Queen rose">
                                                <img src="img/cate1/5.jpg" alt="Queen rose" class="img-responsive image-effect" width="480" height="640">
                                            </a>
                                            <span class="label-new label">New</span>
                                        </div>
                                    </div>
                                    <div class="right-block">
                                        <div class="product-box">
                                            <h5 class="name">
                                                <a class="product-name" href="page-detail.html" title="Queen rose">Queen rose
                                                </a>
                                            </h5>
                                            <div class="content_price">
                                                <span class="price product-price">€26.28</span>
                                            </div>
                                            <div class="product_comments clearfix">
                                                <asp:Button ID="Button5" runat="server" class="exclusive btn button btn-primary" Text="Add to cart" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                    </div>
                </div>
            </div>
        </div>



        <div class="container">
            <div class="modal fade" id="myModal" role="dialog">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <%--          <button type="button" class="close" id="btnClose" data-dismiss="modal">&times;</button>--%>
                            <h4 class="modal-title">Quick Enquiry Form</h4>

                        </div>
                        <div class="modal-body">
                            <%--<asp:TextBox runat="server" ID="txtName" placeholder="Enter Your Name*" />
            <asp:TextBox runat="server" ID="txtEmail" placeholder="Enter Your Email*" />
            <asp:TextBox runat="server" ID="txtNum" placeholder="Enter Your Number*" />
            <asp:TextBox TextMode="MultiLine" runat="server" placeholder="Message" ID="txtMessg"></asp:TextBox>--%>
                            <%--<div class="form-group">
        <label>Name*</label>
        <asp:TextBox runat="server" CssClass="form-control" ID="txtName" placeholder="Enter Your Name*"/>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ControlToValidate="txtName" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>


    </div>
        <div class="form-group">
        <label>Email</label>
        <asp:TextBox runat="server" ID="txtEmail" CssClass="form-control" placeholder="Enter Your Email"/>
        <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Invalid Email address" ValidationGroup="contact" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txtEmail" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>

    </div>
      <div class="form-group">
      <label>Contact Number*</label>
        <asp:TextBox runat="server" ID="txtNum" CssClass="form-control" placeholder="Enter Contact Number*"/>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" Display="Dynamic" ControlToValidate="txtNum" runat="server" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+" ValidationGroup="contact"></asp:RegularExpressionValidator>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ControlToValidate="txtNum" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>

<%--        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txtNum" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>--%>
                        </div>
                        <%--<div class="form-group">
      <label>Message</label>
      <asp:TextBox TextMode="MultiLine" runat="server" CssClass="form-control" placeholder="Message" ID=""></asp:TextBox>
    </div>--%>
                    </div>
                    <div class="modal-footer text-center">
                        <%--<button type="button" class="btn btn-primary" data-dismiss="modal">Submit</button>--%>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
