<%@ Page Title="Login with Us | Glutamart" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="Anmeldung" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="columns" class="columns-container section-padding-md bg-theme">
        <div class="container">
            <div class="row">
                <div class="col-lg-6">
                    <div id="create-account-form" class="form-horizontal box shadow-box">
                        <h3 class="panel-heading padding-bottom-0px font-weight-500">Create an Account</h3>
                        <div class="form_content panel-body clearfix padding-top-0px">
                            <p>To create an account, please enter your e-mail address</p>
                            <a href="create-an-account.aspx" class="btn button btn-default" title="Create an account" rel="nofollow"><i class="fa fa-user left"></i>Create an account</a>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div id="form-login" class="form-horizontal box shadow-box">
                        <h3 class="panel-heading padding-bottom-0px font-weight-500">Already Registered?</h3>
                        <div class="form_content panel-body clearfix padding-top-0px">
                            <div class="form-group">
                                <div class="col-md-12">
                                    <asp:Label id="lblStatus" runat="server" visible="false" width="100%"></asp:Label>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <label for="email">E-Mail</label>
                                    <asp:TextBox ID="txtEmail" class="form-control" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <label for="passwd">Password</label>
                                    <asp:TextBox ID="txtPassword" TextMode="Password" class="form-control" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtPassword" SetFocusOnError="true" ValidationGroup="Login" ErrorMessage="Field cannot be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <p class="lost_password">
                                        <a href="forgot-password.aspx" class="hyperlink" rel="nofollow">Forgot password?</a>
                                    </p>
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <asp:LinkButton ID="btnSubmit" runat="server" ValidationGroup="Login" OnClick="btnSubmit_Click" class="btn button btn-default"><i class="fa fa-lock left"></i>Login</asp:LinkButton>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

