<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="pay-success.aspx.cs" Inherits="pay_success" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="columns" class="columns-container section-padding-md">
        <!-- container -->
        <div class="container">
            <div class="row">
                <div class="col-xs-12 col-sm-12  col-md-12 text-center ">
                    <br />
                    <br />
                    <%=strStatus %>    
                    <br />
                    <br />

                 
                    <!--end form -->
                </div>
            </div>
        </div>
        <!-- end container -->
    </div>
</asp:Content>

