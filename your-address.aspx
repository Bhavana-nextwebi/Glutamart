<%@ Page Title="Glutamart - Your Orders" Language="C#" MasterPageFile="~/user.master" AutoEventWireup="true" CodeFile="your-address.aspx.cs" Inherits="ihre_adresses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <style>
        .form-group tr td {
            float: none !important;
            margin-right: 15px;
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>Your address</h4>
                    <hr>

                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive">
                                    <table class="table table-bordered">
                                        <thead>
                                            <tr>
                                                <th>Address</th>
                                                <th>Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><%=strAddress %></tbody>
                                    </table>
                                </div>

                            </div>
                        </div>
                    </div>


                    <div class="clearfix">&nbsp;</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

