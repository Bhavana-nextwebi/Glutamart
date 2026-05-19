<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="customers.aspx.cs" Inherits="Admin_customers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .modal-body span {
            color: #cea13d;
            font-weight: 600;
        }

        .modal-body span1 {
            color: #333;
            font-weight: 400;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="widget-content widget-content-area layout-top-spacing">
            <div class="row">
                <div class="col-lg-12">
                    <h4>Custmers</h4>
                </div>
                <div class="col-lg-12">
                    <div class="table-responsive mb-4 mt-4">
                        <table id="myTable" class="table table-bordered  table-striped" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>Name</th>
                                    <th>Contact No</th>
                                    <th>Email Id</th>
                                    <th>DOB</th>
                                    <th>Status</th>
                                    <th>AddedDateTime</th>
                                    <th>AddedIP</th> 
                                </tr>
                            </thead>
                            <tbody>
                                <%= strUsers%>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="addContactModalTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalCenterTitle">User Profile</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <svg aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-x">
                            <line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
                    </button>
                </div>
                <div class="modal-body">
                    <span class="close" data-dismiss="modal">×</span>
                    <div class="widget-content widget-content-area mb-2">
                        <h5><u>Personal Information</u></h5>

                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-name">
                                    <span>Name : 
                                        <span1 id="spName"></span1>
                                    </span>
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-email">
                                    <span>Email : 
                                        <span1 id="spEmail"></span1>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="contact-name">
                                    <span>Contact : 
                                        <span1 id="spContact"></span1>
                                    </span>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="contact-email">
                                    <span>Gender : 
                                        <span1 id="spGender"></span1>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="contact-name">
                                    <span>City : 
                                        <span1 id="spCity"></span1>
                                    </span>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="contact-email">
                                    <span>Company : 
                                        <span1 id="spCompany"></span1>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-name">
                                    <span>DOB : 
                                        <span1 id="spDOB"></span1>
                                    </span>
                                </div>
                            </div>

                        </div>

                    </div>
                    <div class="widget-content widget-content-area mb-2">
                        <h5><u>Address</u></h5>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-name">
                                    <span>Name : 
                                        <span1 id="spAName"></span1>
                                    </span>
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-name">
                                    <span>Line 1 : 
                                        <span1 id="spLine1"></span1>
                                    </span>
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="contact-name">
                                    <span>Line 2 : 
                                        <span1 id="spLine2"></span1>
                                    </span>
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="contact-name">
                                    <span>City : 
                                        <span1 id="spACity"></span1>
                                    </span>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="contact-email">
                                    <span>Country : 
                                        <span1 id="spACountry"></span1>
                                    </span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="contact-name">
                                    <span>Zip : 
                                        <span1 id="spAZip"></span1>
                                    </span>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="contact-name">
                                    <span>Contact : 
                                        <span1 id="spAContact"></span1>
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a id="btnStatus" class="changeStatus float-left btn btn-danger">Block This User</a>
                    <button class="btn btn-outline-primary" data-dismiss="modal"><i class="flaticon-delete-1"></i>Discard</button>
                </div>
            </div>
        </div>
    </div>

    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {


            $('.viewUser').on('click', function () {
                $("#exampleModalCenter").modal();
                var id = $(this).attr('data-id');
                var dTsts = $(this).attr('data-status');
                $("#spName").empty();
                $("#spEmail").empty();
                $("#spContact").empty();
                $("#spGender").empty();
                $("#spCity").empty();
                $("#spCompany").empty();
                $("#spDOB").empty();
                $("#spAName").empty();
                $("#spLine1").empty();
                $("#spLine2").empty();
                $("#spACity").empty();
                $("#spACountry").empty();
                $("#spAZip").empty();
                $("#spAContact").empty();
                $.ajax({
                    type: 'POST',
                    url: "customers.aspx/BindCustomerDetails",
                    data: "{id: '" + id + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        var dt = data2.d;
                        if (dt !== null) {

                            var stsss = dt.Status;
                            $("#btnStatus").empty();
                            $("#btnStatus").append(stsss !== "Blocked" ? "Block This User" : "Unblock This User");
                            $("#btnStatus").removeClass(stsss !== "Blocked" ? "btn-success" : "btn-danger");
                            $("#btnStatus").addClass(stsss !== "Blocked" ? "btn-danger" : "btn-success");
                            $("#btnStatus").attr("data-id", id);
                            $("#btnStatus").attr("data-status", dt.Status);

                            $("#spName").append(dt.UserName);
                            $("#spEmail").append(dt.Email);
                            $("#spContact").append(dt.Contact);
                            $("#spGender").append(dt.Gender);
                            $("#spCity").append(dt.City);
                            $("#spCompany").append(dt.Company);
                            $("#spDOB").append(dt.DOB);
                            $("#spAName").append(dt.AddressName);
                            $("#spLine1").append(dt.AddressLine1);
                            $("#spLine2").append(dt.AddressLine2);
                            $("#spACity").append(dt.AddressCity);
                            $("#spACountry").append(dt.AddressCountry);
                            $("#spAZip").append(dt.AddressZip);
                            $("#spAContact").append(dt.AddressContact);
                        }
                    }
                });
            });

            $('.changeStatus').on('click', function () {
                var sts = $(this).attr('data-status');
                var id = $(this).attr('data-id');
                var stsss = sts !== "Blocked" ? "Block" : "";
                $.ajax({
                    type: 'POST',
                    url: "customers.aspx/ChangeUserStatus",
                    data: "{id: '" + id + "',sts: '" + stsss + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        var dt = data2.d;
                        const toast = swal.mixin({
                            toast: true,
                            position: 'top-end',
                            showConfirmButton: false,
                            timer: 3000,
                            padding: '2em'
                        });
                        if (dt !== "") {
                            toast({
                                type: 'success',
                                title: 'Status Updated successfully',
                                padding: '2em',
                            })
                            if (dt === "Blocked") {
                                $('.changeStatus').removeClass("btn-danger");
                                $('.changeStatus').addClass("btn-success");
                                $('.changeStatus').empty();
                                $('.changeStatus').append("Unblock This User");
                                $('#myTable').find("#" + id).empty();
                                $('#myTable').find("#" + id).append("Blocked");
                                $('#myTable').find("#" + id).removeClass("badge-warning");
                                $('#myTable').find("#" + id).removeClass("badge-success");
                                $('#myTable').find("#" + id).addClass("badge-danger");

                            }
                            else {
                                $('.changeStatus').addClass("btn-danger");
                                $('.changeStatus').removeClass("btn-success");
                                $('.changeStatus').empty();
                                $('.changeStatus').append("Block This User");

                                $('#myTable').find("#" + id).empty();
                                $('#myTable').find("#" + id).append("Verified");
                                $('#myTable').find("#" + id).removeClass("badge-warning");
                                $('#myTable').find("#" + id).removeClass("badge-danger");
                                $('#myTable').find("#" + id).addClass("badge-success");
                            }
                        }
                        else {
                            toast({
                                type: 'error',
                                title: 'There is some error now. Please try after some time',
                                padding: '2em',
                            })
                        }
                    }
                });

            });
        });
    </script>

</asp:Content>

