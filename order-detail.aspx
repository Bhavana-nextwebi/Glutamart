<%@ Page Title="" Language="C#" MasterPageFile="~/user.master" AutoEventWireup="true" CodeFile="order-detail.aspx.cs" Inherits="order_detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>meine bestellungen</h4>
                    <hr>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="responsive-table1">
                                <table>
                                    <thead>
                                        <tr>
                                            <th>Beschreibung </th>
                                            <th>Stückpreis</th>
                                            <th>Menge</th>
                                            <th>Gesamt</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <%=strUserOrders %>
                                        <%--<tr style='border: 2px solid #d8d2d2;'>
                                            <td>Blumengruß „Moncheri“</td>
                                            <td>€299</td>
                                            <td>2</td>
                                            <td>€598</td>
                                        </tr>
                                        <tr style="border: 2px solid #d8d2d2;">
                                         <td>Blumengruß „Moncheri“</td>
                                            <td>€299</td>
                                            <td>2</td>
                                            <td>€598</td>
                                        </tr>
                                        <tr style="border: 2px solid #d8d2d2;">
                                           <td>Blumengruß „Moncheri“</td>
                                            <td>€299</td>
                                            <td>2</td>
                                            <td>€598</td>
                                        </tr>
                                         <tr style="border: 2px solid #d8d2d2;">
                                         <td>Blumengruß „Moncheri“</td>
                                            <td>€299</td>
                                            <td>2</td>
                                            <td>€598</td>
                                        </tr>--%>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-5 pull-right">
                            <table class="table table-bordered">
                                <tbody>
                                    <tr>
                                        <td class="text-right"><strong>Gesamt Artikel (inkl. MwSt.):</strong></td>
                                        <td class="text-right">€<%=strSubTotal %></td>
                                    </tr>
                                    <tr>
                                        <td class="text-right"><strong>Versand (inkl. MwSt.):</strong></td>
                                        <td class="text-right">€<%=strDelivery %></td>
                                    </tr>

                                    <tr>
                                        <td class="text-right"><strong>GESAMT:</strong></td>
                                        <td class="text-right">€<%=strFinal %></td>
                                    </tr>

                                </tbody>
                            </table>


                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

