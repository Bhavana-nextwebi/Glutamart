<%@ Page Title="Glutamart : India's #1 Source Of Skin Care & Health Products." Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <meta name="keywords" content="Buy Skin whitening Creams, skin whitening Soaps, skin whitening Injections & Pills In India, Glutathione injections, Skin whitening cream, Glutathione Skin whitening capsules, Glutathione soap,Best skin whitening cream ,skin whitening products , beauty products">
    <link rel="canonical" href="https://www.glutamart.com/Default.aspx" />
   
    <style>
		.centered-div {
  
    margin-top: 21px;
}
		@media only screen and (min-width: 990px) and (max-width:1360px){
			#myTabs li a {
   
    margin: 0px -8px;
}
.head1 h3 {
    margin-left: 108px!important;
}
.para1 p {
	margin-left: 105px!important;
}
hr {
   
    margin-left: 108px!important;
}
		}
@media only screen and (min-width: 768px) and (max-width:1023px){
	#myTabs li a {
		margin: 0px -34px;
}
.img-1 img {
    margin-left: 143px;
}
.para1 p {
    
    margin-left: 134px!important;
    margin-top: -16px!important;
}
.head1 {
    margin-left: -11px!important;
}


}
        #gdpr-cookie-message {
            display: none !important
        }
		ul#myTabs li {
   
    margin: 0px 20px;
    background-color: #de6961;
    color: white;
	border-radius: 7px;
}
		@media only screen and (min-width: 320px) and (max-width:767px){
		
		ul#myTabs li a {
   
    margin: 0px 20px;
    background-color:  #9c4944;
    color: white;
    border-radius: 7px;
  
}
	.para1 {
    padding-left: 153px;
}
	.head1 h3 {
   
    padding-left: 151px;
}
	hr {
    
    margin-left: 150px;
}
		}
		ul#myTabs {
 /* background-color: #9c4944;*/
    padding-top: 34px;
    background-color:  #de6961;
      padding-bottom: 10px;
    padding-top: 10px;
}

	ul#myTabs li a {
    color: white;
}
	#myTabs li a {
    background-color: none;
       padding: 0px 3px;
    border-radius: none;
}
	
	.para1  a {
    color: #eaa49f;
}
	.para1 a:hover {
    color: blue;
}
  

  .head1 {
    margin-left: -149px;
}

	.mb-40{
		margin-bottom:40px;
	}
	.img-1 img {
    
    box-shadow: 0px 0px 8px 0px;
}
	.para1{
		text-align:justify;
		    margin-left: -145px;
			    
		
	}
        hr {
            width: 14%;
            border-top: 4px solid #de6961;
            margin-top: -18px;
        }

    </style>
	<meta name="description" content="Buy Natural Products like Skin Whitening Creams & Pills, Skin Whitening Injections & Soap. Also, Buy Weight Loss & Weight Gain Capsules at Glutamart">
   
	<meta name="language" content="EN">
	<script type="application/ld+json">
{
  "@context" : "http://schema.org",
  "@type" : "LocalBusiness",
  "name" : "Glutamart",
  "image" : "https://www.Glutamart.in/img/logo.png",
  "telephone" : "+91 9980 273747",
  "email" : "Glutamart.in@gmail.com",
  "address" : {
    "@type" : "PostalAddress",
    "addressLocality" : "Bengaluru",
    "addressRegion" : "Karnataka",
    "addressCountry" : "India"
  },
  "url" : "https://www.Glutamart.in/",
  "review" : {
    "@type" : "Review",
    "author" : {
      "@type" : "Person",
      "name" : "Abdul"
    },
    "reviewBody" : "No 1 cosmetic online store in Bangalore"
  }
}
</script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="tiva-slideshow-wrapper">
        <div id="tiva-slideshow" class="nivoSlider">
            <%=strHomeBanner %>
            <%-- <a href="www.glutamart.com" title="Slideshow image">
                <img class="img-responsive" src="img/b1.jpg" title="#caption1" alt="Slideshow image"></a>
			 <a href="www.glutamart.com" title="Slideshow image">
                <img class="img-responsive" src="img/b2.jpg" title="#caption2" alt="Slideshow image"></a>
           
            <a href="www.glutamart.com" title="Slideshow image">
                <img class="img-responsive" src="img/banner/banner2.jpg" title="#caption2" alt="Slideshow image"></a>
            <a href="www.glutamart.com" title="Slideshow image">
                <img class="img-responsive" src="img/banner/banner3.jpg" title="#caption2" alt="Slideshow image"></a>--%>
        </div>
    </div>
    <!--  <div class="shipping-wrap" >
        <span class="announcement">Customer Service <span class="tel-num"><a href="tel:+4906990437143" style="color: white">+91 (91) 69 904 37143</a></span> Mon - Sat 08:00 - 20:00
            
        </span>
    </div>-->

    
    <div id="columns" class="columns-container shop-by-collection">
        <div class="section section-tabsproduct products-sec top-category">
            <div class="container">
                <!-- tabs-top -->
                <div class="tabs-top block">
                    <div class="block-title">
                        <h1 class="title_block home-head">Top Categories </h1>
                        <center><hr class="new-hr hrr-1"/></center>
                        <div class="container">
                            <div class="tab-content">
                            <div class="row second">
                                <%=strCategory %>
                                <%--<div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Punjabi-Aloo-Samosa.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Punjabi Aloo Samosa (500grams, 16-17pcs)- Frozen</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Aloo-Paratha.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Aloo Paratha (1000grams,6pcs)-Frozen</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Onion-Pakoda.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Onion Pakoda (500grams, 50pcs) - Frozen</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Frozen-Tortilla-All-purpose-flour.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Frozen Tortilla - All purpose flour</h4>
                                    </div>
                                </div>--%>
                            </div>
                            </div>

                            <%-- <div class="row second">
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Tandoori-Paneer-Filling.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Tandoori Paneer Filling</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Instant-Mix-Poha.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Instant Mix Poha</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Crispy-Paneer-Patty.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Crispy Paneer Patty</h4>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="new-category">
                                        <img src="img/category/Whole-wheat-Peanut-Butter-Cookies.png" alt="Alternate Text" class="img-responsive">
                                        <h4>Whole wheat Peanut Butter Cookies</h4>
                                    </div>
                                </div>
                            </div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--  <div class="section section-tabsproduct products-sec top-category">
            <div class="container">
                <!-- tabs-top -->
                <div class="tabs-top block">
                    <div class="block-title">
                        <h1 class="title_block home-head">Top Categories </h1>
                        <center><hr class="new-hr hrr-1"/></center>
                        <!-- Nav tabs -->
                        <ul id="myTabs" class="nav nav-tabs" role="tablist">
                            <%=strCategory %>
                        </ul>
                    </div>
                    <!--end title -->
                    <!-- Tab panes -->
                    <div class="tab-content">
                        <%=strProducts %>
                    </div>
                </div>
            </div>
        </div>--%>
        
    </div>
    <section class="abt-sec1">
			<div class="container">
				<div class="row">
					<div class="col-md-6 mb-40">
						<div class="img-1">
							<img src="img/beauty-face.jpg" class="img-responsive"/>
						</div>
					</div>
					<div class="col-md-6 mb-40">
						<div class="head1">
							<h3>ABOUT US</h3>
							<hr class="hr1"/>
						</div>
						<div class="para1">
							<p ><span>Glutamart</span> is the number one choice of skin care professionals and wellness advisors worldwide. We are the specialists and extremely eager in directing you to an entirely new level of skin, health and body physical fitness. Using products from glutamart can constantly make certain that the ingredients we use will certainly work, as it is the confidence given by thousands of customers and professionals worldwide that utilize it each day obtaining effective results.......<a href="about-us.aspx">Read More</a></p>
     
							
<%--      <p >We have different item categories like skin whitening tablets, skin lightening shots, skin whitening lotions, skin whitening creams, skin whitening soaps, weight gain capsules and weight-loss capsules. All our items are 100% safe for each age group. By using our products, you will achieve flawless beauty and also fitness that you always preferred together with the feel of well-being and also self-confidence that goes along with it.</p>
      <p >All the items glutamart deals are at justified and minimal prices. Our quick selling productss include Dr.James Glutathione whitening pills, Vita Glow skin whitening cream, Health Tone weight gain pills as well as weight loss pills. All the products are properly examined by our professionals with outstanding as well as positive outcomes.</p>
      <p >Order now and we will deliver the item according to your comfort to any part of the world. We also advise you to fill up the online form we provide to you and also our representative will certainly contact you regarding your query. We deal in both wholesale and also retail items. So why delay, order now from one of the most dependable and reliable source glutamart.com</p>--%>
						</div>
					</div>
					
				</div>
			</div>
		</section>
    <div class="elfsight-app-36fad0a7-63d6-4b66-8dec-bb29aadf94e0"></div>
        <div class="section section-newsletter ptb0">
            <div class="container">
                <!-- start newsletter -->
                <div class="block-newsletter" id="block-newsletter">
                    <h3 class="heading-font">CONNECT WITH US ON WHATSAPP</h3>
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                        </div>
                    </div>
                    <div class="form-inline">
                        <div class="">
                            <asp:TextBox runat="server" placeholder="Enter your whatsapp no" MaxLength="100" class="form-control  inputNew form-control grey newsletter-input" ID="txtEmail" />

                            <asp:LinkButton runat="server" ID="btnSubscribe" class="btn-style btn button button-small" ValidationGroup="Subs" OnClick="btnSubscribe_Click">
                                <span class="submit-icon"></span>
                                <span class="submit-text">Subscribe</span>
                            </asp:LinkButton>
                        </div>
                        <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Subs" ErrorMessage="Invalid E-Mail-Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Subs" ErrorMessage="Firld can't be empty"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <!-- end block-newsletter -->
            </div>
        </div>
    </div>
	<%--<section class="abt-sec">
		<div class="container">
			<div class="row">
				<div class="col-md-12">
					<div class="head1">
						<h1>Top Categories</h1>
					</div>
					<div class="category">
						<ul>
							<li><a href="#"></a></li>
							<li><a href="#"></a></li>
							<li><a href="#"></a></li>
							<li><a href="#"></a></li>
						</ul>
					</div>
				</div>
			</div>
		</div>
	</section>--%>

</asp:Content>

