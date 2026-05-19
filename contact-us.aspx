<%@ Page Title="Contact Us Page | Glutamart" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="contact-us.aspx.cs" Inherits="kontakt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link rel="canonical" href="<%=Request.Url.ToString().ToLower() %>" />
    <style>
        .phone-number {
    font-size: 20px;
    margin-top: 10px;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Event snippet for Submit lead form conversion page -->
<script>
  gtag('event', 'conversion', {'send_to': 'AW-951342023/LBGhCIWRmNIDEMen0cUD'});
</script>

    <section class="section bg-theme">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h1 class="title_block">Contact Us</h1>
                </div>
            </div>
            <div class="row margin-top-30">
                <div class="col-lg-6">
                    <div class="contact-info text-center">
                        <p class="require margin-bottom-30">To inquire about us, please call us:</p>
                        <div class="support">
                            <p class="v-color1 margin-bottom-0"> now if you have any enquiries regarding our products. We are available from 9:00 AM to 9:00 PM anytime</p>
                            <div class="phone-number">
                            <span> Wholesale Orders (Mr.Sahil):</span> <a href="tel:06990437143">
                                    <img src="img/call-icon.png" width="25" alt="">
                                    +91 9663977155</a>
                            </div>
                        </div>
                        <div class="support-email">
                            <p>or please send an email to:</p>
                            <p class="c-font-24"><a href="mailto:glutamart@gmail.com" class="v-color1">glutamart@gmail.com</a></p>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 br-left">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="support-email text-center">
                                <p class="c-font-24"><a class="v-color1">Send us an email</a></p>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:TextBox ID="txtName" placeholder="Name*" MaxLength="100" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtName" SetFocusOnError="true" ValidationGroup="CRequest" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">

                                <asp:TextBox ID="txtEmail" runat="server" MaxLength="200" placeholder="E-Mail*" CssClass="form-control"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="CRequest" ErrorMessage="Invalid Email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="CRequest" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:TextBox ID="txtSubject" MaxLength="100" placeholder="City*" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtSubject" SetFocusOnError="true" ValidationGroup="CRequest" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:TextBox ID="txtMessage" TextMode="MultiLine" placeholder="Message" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:Button ID="btnSubmit" CssClass="btn-style padding-top-0px padding-bottom-0px" ValidationGroup="CRequest" OnClick="btnSubmit_Click" runat="server" Text="Submit" />

                            </div>
                        </div>
                    </div>
                </div>
                
            </div>


        </div>
    </section>

    <%--<section class="section contact-form-section">
        <div class="container">
            <div class="row">
                <div class="col-md-6">
                    <div class="support-email text-center">
                        <p class="c-font-24"><a class="v-color1">Pay through Paytm</a></p>
                       <div class="row">
                           <div class="col-md-3">
                               <img src="img/paytm.png" class="img-responsive" />
                           </div>
                            <div class="col-md-3">
                               <img src="img/payumoney.png" class="img-responsive" />
                           </div>
                       </div>

                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="contact-address-info">
                        <img src="img/logo.png" class="img-responsive" />
                        <p class="address">
                            Horst-Schulmann-Straße.9<br />
                            <span>60314 Frankfurt am Main</span>
                        </p>
                    </div>

                </div>

            </div>

        </div>
    </section>--%>
</asp:Content>

