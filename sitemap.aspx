<%@ Page Title="Sitemap Page | Glutamart" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="sitemap.aspx.cs" Inherits="sitemap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="section">
        <div class="container">
            <div class="row">
                <%=strAllTestCenters %>
            </div>
        </div>
    </section>
</asp:Content>