<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="forgot-password.aspx.cs" Inherits="passwort_vergessen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="columns" class="columns-container section-padding-md">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div class="col-xs-12 col-sm-8 col-sm-offset-2 col-md-6 col-md-offset-3">
                    <h2 class="main-heading">FORGOT YOUR PASSWORD?</h2>

                    <div id="form-account-creation" class="form-horizontal box shadow-box">
                        <div class="form_content panel-body clearfix">
                            <p>Please enter the e-mail address with which you have registered. We will send your new password to this address.</p>

                              <div class="form-group">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                            </div>
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">E-Mail <sup>*</sup></label>
                                    <asp:TextBox runat="server" class="form-control" ID="txtEmail" />
                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Invalid E-mail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>

                            </div>

                            <div class="form-group">
                                <div class="col-lg-12">
                                    <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Reset" Text="Submit" OnClick="btnSubmit_Click" class="btn button btn-default" />

                                </div>
                            </div>
                        </div>
                    </div>
                    <!--end form -->
                </div>
            </div>
        </div>
        <!-- end container -->
    </div>
</asp:Content>

