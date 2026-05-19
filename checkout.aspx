<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="checkout.aspx.cs" Inherits="checkout" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .margin-top-25 {
            margin-top: 25px !important;
            padding: 0 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div id="columns" class="columns-container" style="padding-bottom: 40px; padding-top: 40px;">
        <div class="container">
            <div class="page-checkout">
                <div class="row">
                    <div class="checkoutleft col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="row">
                            <div class="col-md-12">
                                <h2 class="margin-bottom-0">1.Checkout</h2>
                                <p class="p-semi-bold c-font-14">Returning Customer?  <a href="login.aspx" class="text-link">Click here to login </a></p>
                            </div>
                            <div class="col-md-5">
                                <div class="checkout-detail">
                                    <h2>1. BILLING</h2>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>FIRST NAME *</label>
                                                <asp:TextBox ID="txtFName1" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtFName1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>LAST NAME *</label>
                                                <asp:TextBox ID="txtLName1" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtLName1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>EMAIL ADDRESS *</label>
                                                <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Proceed" ErrorMessage="Invalid E-mail Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtEmail" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>CONTACT NUMBER *</label>
                                                <asp:TextBox ID="txtMobile1" MaxLength="10" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom" TargetControlID="txtMobile1" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Proceed"
                                                    ErrorMessage="Phone number must be 10 digits"
                                                    ControlToValidate="txtMobile1"
                                                    ValidationExpression="^.{10,}" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtMobile1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label>ADDRESS LINE1 *</label>
                                                <asp:TextBox ID="txtAddress1" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtAddress1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label>ADDRESS LINE2 *</label>
                                                <asp:TextBox ID="txtAddress2" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtAddress2" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>STATE *</label>
                                                <asp:TextBox ID="txtState1" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtState1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <label>CITY *</label>
                                            <asp:TextBox ID="txtCity1" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtCity1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>PINCODE *</label>
                                                <asp:TextBox ID="txtZip1" CssClass="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" SetFocusOnError="true" ForeColor="Red" Display="Dynamic" ControlToValidate="txtZip1" ValidationGroup="Proceed" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>LANDMARK(OPTIONAL)</label>
                                                <asp:TextBox ID="txtSup1" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="border-middle-div">
                                    <h2 class="margin-bottom-0">2.PAYMENT</h2>
                                    <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                                        <asp:ListItem Selected="True">PROCEED TO PAY</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <img src="img/payments.png" class="img-responsive" />
                                </div>
                            </div>
                            <div class="col-md-4">
                                <h2 class="margin-bottom-0">3. REVIEW</h2>
                                <%=strCarts %>
                                <%--<div class='checkout-items'>
                                    <div class='row'>
                                        <div class='col-md-3'>
                                            <img src='img/saree3.jpg' class='img-responsive' />
                                        </div>
                                        <div class='col-md-6'>
                                            <h4>Kanchipattu Women Saree</h4>
                                            <p><b>Color: </b>Orange</p>
                                        </div>
                                        <div class='col-md-3'>
                                            <p class='checkout-price'>₹2,000.00</p>
                                        </div>
                                    </div>
                                </div>

                                <div class="checkout-items">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <img src="img/saree3.jpg" class="img-responsive" />
                                        </div>
                                        <div class="col-md-6">
                                            <h4>Kanchipattu Women Saree</h4>
                                            <p><b>Color: </b>Orange</p>
                                        </div>
                                        <div class="col-md-3">
                                            <p class="checkout-price">₹2,000.00</p>
                                        </div>
                                    </div>
                                </div>--%>

                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="money-totals mb2">
                                            <div class="row">
                                                <div class="col-md-9">
                                                    <span>Enter your coupon code if you have one.</span>
                                                    <asp:TextBox ID="txtCoupon" runat="server" CssClass="form-control" placeholder="ADD COUPON CODE"></asp:TextBox>
                                                    <asp:Label ID="lblCoupon" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:Button ID="btnApply" CssClass="form-control margin-top-25 btn-primary bt-btn font-weight-600 text-uppercase" runat="server" Text="Apply" />
                                                </div>
                                            </div>
                                        </div>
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

                                        



                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-12">
                                        <asp:Button ID="btnSubmit" CssClass="form-control margin-top-15 btn-primary font-weight-600 text-uppercase" OnClick="btnSubmit_Click" ValidationGroup="Proceed" runat="server" Text="Proceed to Pay" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

