<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="tag-order.aspx.cs" Inherits="Admin_tag_order" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="plugins/jquery-ui/jquery-ui.min.css" rel="stylesheet" />
    <style>
        .sortablev {
            list-style-type: none;
            margin: 0;
            float: left;
            margin-right: 10px;
            background-color: #efefef;
            border: 1px solid #ccc;
            padding: 5px;
            width: 100%;
            min-height: 300px;
            border-radius: 5px;
        }

            .sortablev li {
                margin: 5px;
                padding: 5px;
                font-size: 1.2em;
                width: 400px;
                cursor: pointer;
                background-color: green;
                color: #fff;
                border-radius: 5px;
                box-shadow: 5px 10px 8px #888888;
            }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Re-Arrange Tag Display Order</h4>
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
                            <div class="col-lg-12">
                                <ul id='left-defaults' class='dragula sortablev'>
                                </ul>
                            </div>

                        </div>
                        <div class="row">


                            <div class="col-lg-12">
                                <input type="button" style="margin-top: 10px;" value="Update Order" id="Update" class="btn btn-primary" />

                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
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
            PopulateCategory();
            var category = "";
            $("#Update").click(function (e) {
                e.preventDefault();
                $.each($('#left-defaults').find('li'), function () {
                    if (category == "") {
                        category = category + $(this).text();
                    }
                    else {
                        category = category + "," + $(this).text();
                    }
                });

                ArrengeCategory(category);
            });
        });
        function ArrengeCategory(category) {
            var parameter = { "category": category };
            $.ajax({
                type: 'POST',
                url: "tag-order.aspx/TagOrderUpdate",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                success: function (data) {
                    if (data.d == 0) {
                        alert("Tag Arrenged Successfully");
                        PopulateCategory();

                    }
                    else {
                        alert("Something went wrong ! please try again later ..");
                    }
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                }

            });
        }
        function PopulateCategory() {

            $.ajax({
                type: 'POST',
                url: "tag-order.aspx/TagOrder",
                data: "{}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data) {
                    var str = "";
                    for (var i = 0; i < data.d.length; i++) {
                        str = str + "<li class='ui-state-default media  d-md-flex d-block text-sm-left text-center'>" + data.d[i] + "</li>";
                    }
                    $("#left-defaults").html(str);
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                }

            });
        }

    </script>
</asp:Content>

