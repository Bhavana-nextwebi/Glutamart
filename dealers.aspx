<%@ Page Title="Dealers Page | Glutamart" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="dealers.aspx.cs" Inherits="Dealer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href="<%=Request.Url.ToString().ToLower() %>" />
    <style>
        section {
            padding-top: 3.75pc;
            padding-bottom: 70px;
        }

        .terms-title {
            font-size: 42px !important;
            color: #082235 !important;
            letter-spacing: 0px !important;
            font-weight: 300 !important;
            text-align: center !important;
            font-family: 'Libre Caslon Display', serif !important;
        }

        .new-area {
            padding: 4px;
            border-radius: 5px;
            min-height: 200px;
            box-shadow: 0 5px 25px 0 rgba(0,0,0,.13);
            cursor: pointer;
            background: white;
            transition: all .5s;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 10px 15px;
            color:white;
           background-color: #d6edf6;
        }

            .new-area h5 {
                border: none;
                font-size: 20px;
                font-weight: 600;
                margin-bottom: 0;
                font-family: system-ui !important;
               color: black;
            }

                

                .new-area h5 span1 {
                    padding-right: 5px;
                   
                }

            .new-area h4 {
                border: none;
                font-size: 18px;
                margin-bottom: 0;
                font-family: system-ui !important;
                margin-bottom: 10px;
                font-weight: 500;
                    color: #9c4944;
                border-bottom: 1px solid #9c4944;
               
            }

            .new-area p {
               
                margin-top: 8px;
                line-height: 18px;
                margin-bottom: 14px;
                color: black;
            }
            .new-area a{
                color:black;
            }
            .new-area p span{
                font-weight:600;
                padding-right:2px;
            }

        .mb {
            padding-bottom: 30px;
        }
        .fa {
    
    font-size: 20px;
    
}
	@media only screen and (min-width: 990px) and (max-width:1360px){
        .new-area h4 {
  
    font-size: 15px;
   
}
	}
    .bg-theme {
    background: white;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="section bg-theme">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h1 class="title_block">Our Dealers</h1>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Bangalore &amp; All Over Karnataka</h4>
                            
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Mr. Sahil</h5>
                            <%--<p><a href="tel:+919980273747"><span>Phone</span>: +91 9980273747</a> </p>--%>
                            <p><a href="tel:+919663977155"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 9663977155</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Hindi, English & Kannada</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                           <h4>Chennai &amp; All Over Tamil Nadu</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Ms. Sharon</h5>
                           <%-- <p><a href="tel:+919901924175"><span>Phone</span>: +919901924175</a> </p>--%>
                             <p><a href="tel:+919901924175"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 9901924175</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Tamil & English</p> 
                        </div>
                    </div>
                </div>

                     <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                           <h4>Telangana & Andhra Pradesh</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Mr. Raju</h5>
                             <p><a href="tel:+917550144298"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 7550144298</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span>  Telugu, Tamil & English</p> 
                        </div>
                    </div>
                </div>
                <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Mumbai &amp; Nashik</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Mr. Abhijeet</h5>
                           <%-- <p><a href="tel:+918015332143"><span>Phone</span>: +91 8015332143</a> </p>--%>
                             <p><a href="tel:+919223268630"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 9223268630</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Hindi, English & Marathi</p>
                            
                        </div>
                    </div>
                </div>
		        <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Kozhikode &amp; All Over Kerala</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Mr. Shaan</h5>
                           <%-- <p><a href="tel: +91 7676763231"><span>Phone</span>: +91 8015332143</a> </p>--%>
                             <p><a href="tel: +91 7676763231"><span><i class="fa fa-mobile" aria-hidden="true"></i></span>  +91 7676763231</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Malayalam, Telagu & English</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Delhi  & NCR</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Ms. Kally</h5>
                            <%--<p><a href="tel:+917715072779"><span>Phone</span>: +91 7715072779</a> </p>--%>
                            <p><a href="tel:+917715072779"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 7715072779</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Hindi & English</p>
                        </div>
                    </div>
                </div>
               
                 <!--<div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Hyderabad &amp; All Over Andhra Pradesh</h4>
                            <h5> <i class="fa fa-user" aria-hidden="true"></i> Ms. Amrita</h5>
                            <p><a href="tel:+916309918666"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 6309918666</a> </p>  
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> English & Telugu </p>
                        </div>
                    </div>
                </div>-->
                  <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Lucknow &amp; All Over UP</h4>
                            <h5> <i class="fa fa-user" aria-hidden="true"></i> Mr. Armaan</h5>
                            <p><a href="tel:+919916130333"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 9916130333</a> </p> 
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> English, Urdu</p>
                        </div>
                    </div>
                </div>
               <!--<div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Jaipur &amp; All Over Rajasthan</h4>
                            <h5><i class="fa fa-user" aria-hidden="true"></i> Ms. Neha</h5>
                            <p><a href="tel:+917340699759"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 7340699759</a> </p>  
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> Hindi, English</p>
                        </div>
                    </div>
                </div>-->
                  <div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Dubai &amp; International Customers</h4>
                            <h5><i class="fa fa-whatsapp" aria-hidden="true"></i> Whatsapp or call </h5>
                            <p><a href="tel:+911558604002"><span><i class="fa fa-mobile" aria-hidden="true"></i></span> +91 1558604002</a> </p>
                            <p><span><i class="fa fa-globe" aria-hidden="true"></i></span> English</p>
                        </div>
                    </div>
                </div>
              
               <%--<div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Ahmedabad &amp; All Over Gujarat</h4>
                            <h5>Mr. Zara</h5>
                            <p><a href="tel:+919321404737"><span>Phone</span>: +91 9321404737</a> </p>
                            <p><span>Languages Speak</span>: Hindi , English</p>
                        </div>
                    </div>
                </div>--%>
               <%--<div class="col-md-4 mb">
                    <div class="left new-area" style="text-align:center;">
                        <div class="dealors">
                            <h4>Indore &amp; All Over Madhya Pradesh</h4>
                            <h5>Mr. Arkan</h5>
                            <p><a href="tel:+919167226165"><span>Phone</span>: +91 9167226165</a> </p>
                            <p><span>Languages Speak</span>: Hindi , English</p>
                        </div>
                    </div>
                </div>--%>

                
            </div>
            
        </div>
    </section>
    <%--<section class="secion">
        <div class="container">
            <div class="row">

                <div class="terms-title font-medium">Our Dealers</div>
                <div class="col-md-1"></div>
                <div class="col-md-10">
                    <div class="row">
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Bangalore &amp; All Over Karnataka</span></h4>
                                <h5>
                                    <a href="tel:+919980273747">Mr. Danish - +91 9980273747</a> </h5>
                                <h5>Language::English , Hindi , Kannada</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Hyderabad , Telangana &amp; All Andhra</span></h4>
                                <h5>
                                    <a href="tel:+918015332143">Mr. Raj - +91 8015332143</a> </h5> 
                                <h5>Language::Telugu , English , Hindi</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Chennai &amp; All Over Tamil Nadu</span></h4>
                                <h5>
                                    <a href="tel:+918015332143">Mr. Dinesh - +91 8015332143</a> </h5>
                                <h5>Language::Tamil , Hindi , English</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Delhi  & NCR</span></h4>
                                <h5>
                                    <a href="tel:+917715072779">Ms. Nikita - +91 7715072779</a> </h5>
                                <h5>Language::Hindi , English</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Pune &amp; All Over Maharashtra</span></h4>
                                <h5>
                                    <a href="tel:+919769021333">Mr. Abhijeet - +91 9769021333</a> </h5> 
                                <h5>Language::Marathi , English , Hindi</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Lucknow &amp; All Over UP</span></h4>
                                <h5>
                                    <a href="tel:+919916130333">Mr. Armaan - +91 9916130333</a> </h5> 
                                <h5>Language::English , Urdu</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Jaipur &amp; All Over Rajasthan</span></h4>
                                <h5>
                                    <a href="tel:+917340699759">Ms. Neha - +91 7340699759</a> </h5>  
                                <h5>Language::Hindi , English</h5>
                            </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Mumbai & Nashik</span></h4>
                                <h5>
                                    <a href="tel:+919223268630">Mr. Abhijeet - +91 9223268630</a> </h5>
                                <h5>Language::Hindi , Marathi , English</h5>
						   </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area new-area1" style="text-align: center;">
                                <h4><span>Ahmedabad &amp; All Over Gujarat</span></h4>
                                <h5>
                                    <a href="tel:+919321404737">Mr. Zara - +91 9321404737</a> </h5>
                                <h5>Language::Hindi , English</h5>
							</div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align: center;">
                                <h4><span>Indore &amp; All Over Madhya Pradesh</span></h4>
                                <h5>
                                    <a href="tel:+919167226165">Mr. Arkan - +91 9167226165</a> </h5>
                                <h5>Language::Hindi , English</h5>
							</div>
                        </div>
                    </div>
                </div>
                <div class="col-md-1"></div>
            </div>
        </div>

    </section>--%>
</asp:Content>

