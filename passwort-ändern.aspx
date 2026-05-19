<%@ Page Title="ÄNDERE DAS PASSWORT" Language="C#" MasterPageFile="~/user.master" AutoEventWireup="true" CodeFile="passwort-ändern.aspx.cs" Inherits="passwort_ändern" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>Change Password</h4>
                    <hr>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-md-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Current password<sup>*</sup></label>
                                <asp:TextBox ID="txtOld" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegExp1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Change"
                                    ErrorMessage="Die Passwortlänge muss mindestens 5 Zeichen betragen"
                                    ControlToValidate="txtOld"
                                    ValidationExpression="^.{5,}" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtOld" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">New Password<sup>*</sup></label>
                                <asp:TextBox ID="txtNew" TextMode="Password"  CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" runat="server" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Change"
                                    ErrorMessage="Die Passwortlänge muss mindestens 5 Zeichen betragen"
                                    ControlToValidate="txtNew"
                                    ValidationExpression="^.{5,}" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtNew" SetFocusOnError="true" ValidationGroup="Change" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Change" Text="Change Password" OnClick="btnSubmit_Click" class="btn button btn-default margin-top-30" />
                                <p class="pull-right required"><span><sup>*</sup>Required field</span></p>
                            </div>
                        </div>
                    </div>

                    <div class="clearfix">&nbsp;</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

