<%@ Page Title="MEINE BESTELLUNGEN" Language="C#" MasterPageFile="~/user.master" AutoEventWireup="true" CodeFile="meine-bestellungen.aspx.cs" Inherits="meine_bestellungen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>My Orders</h4>
                    <hr>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="responsive-table">
                                <table>
                                    <thead>
                                        <tr>
                                            <th>Order Id</th>
                                            <th>Order Date</th>
                                         <%--   <th>No.Of Items</th>--%>
                                            <th>Status</th>
                                            <th>Total</th>
                                            <th></th>
                                            <th></th>
                                        </tr>
                                    </thead>
                                    <tbody>

                                        <%--<tr style='border: 2px solid #d8d2d2;'>
                                            <td><a href='receipt.aspx?o=f7d668a7-02b2-4e83-8617-2c943ab38009'>FSO0008</a></td>
                                            <td>23-Apr-2020</td>
                                            <td>3 
                                            </td>
                                            <td>In Process</td>
                                            <td>₹840</td>
                                            <td><a href='order-detail.aspx'><span class='btn-view'>View items</span></a></td>
                                            <td><a href='javascript:void();' class='btn btn-info'>Processed</a>&nbsp;</td>
                                        </tr>--%>
                                        <%=strUserOrders %>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>


            </div>

        </div>
    </div>
</asp:Content>

