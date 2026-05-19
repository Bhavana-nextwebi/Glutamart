<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="reset-password.aspx.cs" Inherits="passwort_zurücksetzen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="columns" class="columns-container section-padding-md">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div class="col-xs-12 col-sm-8 col-sm-offset-2 col-md-6 col-md-offset-3">
                    <h2 class="main-heading">Reset Password</h2>

                    <div id="form-account-creation" class="form-horizontal box shadow-box">
                        <div class="form_content panel-body clearfix">
                            <div class="form-group">
                                <div class="col-md-12">
                                    <asp:label id="lblStatus" runat="server" visible="false" width="100%"></asp:label>
                                </div>
                            </div>
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">Enter password <sup>*</sup></label>
                                    <asp:textbox id="txtPassword" textmode="Password" class="form-control" runat="server" />
                                    <asp:regularexpressionvalidator id="RegExp1" runat="server" display="Dynamic" forecolor="Red" setfocusonerror="true" validationgroup="Reset"
                                        errormessage="The password length must be at least 5 characters"
                                        controltovalidate="txtPassword"
                                        validationexpression="^.{5,}" />
                                    <asp:requiredfieldvalidator id="RequiredFieldValidator2" runat="server" display="Dynamic" forecolor="Red" controltovalidate="txtPassword" setfocusonerror="true" validationgroup="Reset" errormessage="Field can't be empty"></asp:requiredfieldvalidator>
                                </div>
                            </div>
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">Enter password again <sup>*</sup></label>
                                    <asp:textbox id="txtPasswordConfirm" textmode="Password" class="form-control" runat="server"></asp:textbox>
                                    <asp:comparevalidator id="cfv1" runat="server" display="Dynamic" forecolor="Red" controltocompare="txtPassword" controltovalidate="txtPasswordConfirm" setfocusonerror="true" validationgroup="Reset" errormessage="Password does not match"></asp:comparevalidator>
                                    <asp:requiredfieldvalidator id="RequiredFieldValidator5" runat="server" display="Dynamic" forecolor="Red" controltovalidate="txtPasswordConfirm" setfocusonerror="true" validationgroup="Reset" errormessage="Field can't be empty"></asp:requiredfieldvalidator>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="col-lg-12">

                                    <asp:button id="btnSubmit" runat="server" validationgroup="Reset" text="Change Password" onclick="btnSubmit_Click" class="btn button btn-default" />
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

