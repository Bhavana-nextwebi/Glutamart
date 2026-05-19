<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-coupon.aspx.cs" Inherits="Admin_add_coupon" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Coupon Code</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-2">
                                <label>Coupon Type</label>
                                <asp:DropDownList runat="server"  class="form-control mb-2 mr-sm-2" ID="ddlType" > 
                                    <asp:ListItem>Percentage</asp:ListItem>
                                    <asp:ListItem>Value</asp:ListItem>
                                </asp:DropDownList>
                               
                            </div>
                            <div class="col-lg-2">
                                <label>Coupon Value</label>
                                <asp:TextBox runat="server" MaxLength="20" class="form-control mb-2 mr-sm-2" ID="txtValue" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtValue" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                             <div class="col-lg-2">
                                <label>Coupon Code</label>
                                <asp:TextBox runat="server" MaxLength="50" class="form-control mb-2 mr-sm-2" ID="txtCode" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCode" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                             <div class="col-lg-2">
                                <label>Expiry Date</label>
                                <asp:TextBox runat="server" MaxLength="20" class="form-control mb-2 mr-sm-2 datepicker" ID="txtDate" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDate" Display="Dynamic" ForeColor="Red"  ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-2">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" Style="margin-top: 35px;" />

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Coupons</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table id="myTable" class="table table-hover" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Coupon Type</th>
                                                <th>Coupon Value</th>
                                                <th>Coupon Code</th>
                                                <th>Expiry Date</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strColors %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Coupon Type</th>
                                                <th>Coupon Value</th>
                                                <th>Coupon Code</th>
                                                <th>Expiry Date</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $('.deleteItem').on('click', function () {
                var id = $(this).attr('data-id');
                swal({
                    title: 'Are you sure to delete?',
                    text: "You won't be able to revert this!",
                    type: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Delete',
                    padding: '2em'
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            type: 'POST',
                            url: "add-coupon.aspx/Delete",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "Success") {
                                    swal(
                                        'Deleted!',
                                        'Your file has been deleted.',
                                        'success'
                                    );
                                    setTimeout(function () { window.location.href = "add-coupon.aspx"; }, 3000);
                                }
                                else {
                                    swal(
                                        'Error !',
                                        'There is some problem now.',
                                        'error'
                                    );
                                }
                            }
                        });

                    }
                })
            });
        });
    </script>
</asp:Content>

