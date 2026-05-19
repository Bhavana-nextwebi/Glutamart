<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Dealer.aspx.cs" Inherits="Dealer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link rel="canonical" href="<%=Request.Url.ToString().ToLower() %>" />
    <style>
       section{
            padding-top: 3.75pc;
            padding-bottom: 70px;
           
        }
            .terms-title {
            font-size: 42px!important;
    color: #082235!important;
    letter-spacing: 0px!important;
    font-weight: 300 !important;
    text-align:center!important;
    font-family: 'Libre Caslon Display', serif !important;
        }
        
        .new-area {
    padding: 4px;
    border-radius: 5px;
    min-height: 200px;
    box-shadow:  0 5px 25px 0 rgba(0,0,0,.13);
    cursor: pointer;
    transition: all .5s;
}
.new-area h4 {
    border: none;
    font-weight: 600;
    font-size: 18px;
    margin-bottom: 0;
    padding-top: 20%;
    font-family: system-ui!important;
}

        .mb{
            
            padding-bottom: 30px;
        }
      
h5, h4 {
    text-transform: none;
    font-weight: 500!important;
    font-family: system-ui!important;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="secion">
        <div class="container">
            <div class="row">
               
                <div class="terms-title font-medium">Our Dealers</div>
                <div class="col-md-1"></div>
                <div class="col-md-10">
                    <div class="row">
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Bangalore &amp; All Over Karnataka</span></h4>
                                <h5>
                                <a href="tel:+919980273747">  Mr. Danish - +91 9980273747</a> </h5>
                                <h5>Language:&nbsp;Hindi , English , Kannada</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Chennai &amp; All Over Tamil Nadu</span></h4>
                                <h5>
                                <a href="tel:+917676763231">  Mr. Shaan - +91 7676763231</a> </h5>
                                <h5>Language:&nbsp;English , Tamil</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Hyderabad , Telangana &amp; All Andhra</span></h4>
                                <h5>
                                <a href="tel:+916309918666">  Ms. Amrita - +91 6309918666</a> </h5>
                                <h5>Language:&nbsp;English , Telugu</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Delhi  & NCR</span></h4>
                                <h5>
                                <a href="tel:+917715072779">  Ms. Nikita - +91 7715072779</a> </h5>
                                <h5>Language:&nbsp;Hindi , English</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Lucknow &amp; All Over UP</span></h4>
                                <h5>
                                <a href="tel:+919916130333">  Mr. Armaan - +91 9916130333</a> </h5>
                                <h5>Language:&nbsp;Hindi , English</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Jaipur &amp; All Over Rajasthan</span></h4>
                                <h5>
                                <a href="tel:+917340699759">  Ms. Neha - +91 7340699759</a> </h5>
                                <h5>Language:&nbsp;Hindi , English</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Mumbai & Nashik</span></h4>
                                <h5>
                                <a href="tel:+917340699759">  Mr. Abhijeet - +91 9223268630</a> </h5>
                                <h5>Language:&nbsp;Hindi , Marathi , English</h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Pune &amp; All Over Maharashtra</span></h4>
                                <h5>
                                <a href="tel:+919769021333"> Mr. Sahil - +91 9769021333</a> </h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area new-area1" style="text-align:center;">
                                <h4><span>Ahmedabad &amp; All Over Gujarat</span></h4>
                                <h5>
                                <a href="tel:+919321404737"> Mr. Zara - +91 9321404737</a> </h5>
                               </div>
                        </div>
                        <div class="col-md-4 mb">
                            <div class="left new-area" style="text-align:center;">
                                <h4><span>Indore &amp; All Over Madhya Pradesh</span></h4>
                                <h5>
                                <a href="tel:+919167226165"> Mr. Arkan +91 9167226165</a> </h5>
                               </div>
                        </div>
                    </div>
                </div>
                <div class="col-md-1"></div>
            </div>
        </div>

    </section>
</asp:Content>

