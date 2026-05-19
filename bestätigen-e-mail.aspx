<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="bestätigen-e-mail.aspx.cs" Inherits="email_verify" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="columns" class="columns-container section-padding-md">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div class="col-xs-12 col-sm-12  col-md-12 text-center ">
                    <br />
                    <br />
                    <%=strStatus %>
                    <%--<h3 class='main-heading text-danger'>Es gibt ein Problem. Bitte versuchen Sie es nach einiger Zeit.</h3>--%>   
                    <%--<h3 class='main-heading text-success'>Ihre E-Mail wurde erfolgreich überprüft.<br />Bitte klicken Sie <a href='/Anmeldung.aspx'>hier</a>, um sich anzumelden.</h3>--%>
                    <br />
                    <br />

                 
                    <!--end form -->
                </div>
            </div>
        </div>
        <!-- end container -->
    </div>
</asp:Content>

