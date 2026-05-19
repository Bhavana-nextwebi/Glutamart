<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-product.aspx.cs" Inherits="Admin_add_product" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .chks label {
            margin-left: 3px;
            margin-right: 5px;
        }

        .chks td {
            display: inline-block;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Add Products</h4>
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
                            <div class="col-lg-3">
                                <label>Category</label>
                                <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlCategory">
                                    <asp:ListItem Value="">Select Category</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3">
                                <label>Product Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtProduct" ID="txtProduct" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtProduct" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Product URL</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Page Title</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtPageTitle" />
                            </div>
                            <div class="col-lg-3" style="display: none">
                                <label>Item Code</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtItemNo" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3" style="display: none">
                                <label>Durability</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtDurability" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom" TargetControlID="txtDurability" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-lg-3" style="display: none">
                                <label>Form</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtForm" />

                            </div>
                            <div class="col-lg-3" style="display: none">
                                <label>Delivery Time</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtDTime" />

                            </div>
                            
                            <div class="col-lg-3" style="display: none">
                                <label>Tax Group</label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2" ID="ddlTax">
                                    <asp:ListItem Value="5">5%</asp:ListItem>
                                    <asp:ListItem Value="12">12%</asp:ListItem>
                                    <asp:ListItem Value="18">18%</asp:ListItem>
                                </asp:DropDownList>

                            </div>
                        </div>
                        <div class="row  mb-2">
                            <div class="col-lg-6" style="display: none">
                                <label>Short Descriptions</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtShortDesc" />

                            </div>
                            <div class="col-lg-3">
                                <label>Metakeys</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaKeys" />
                            </div>
                            <div class="col-lg-3">
                                <label>Meta Descriptions</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaDesc" />
                            </div>
                            <div class="col-lg-3">
                                <label>Thumb Image</label>
                                <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Maxmimum 1 MB file size" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats are required, Image Size Should be 262*300 px</small><br />
                                <%=strThumbImage %>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-lg-6" style="display: none">
                                <label>Tags</label>
                                <asp:CheckBoxList RepeatDirection="Horizontal" runat="server" CssClass="chks" ID="chkTags"></asp:CheckBoxList>
                            </div>
                            <div class="col-lg-3" style="display: none">
                                <label>Stock</label>
                                <asp:CheckBox runat="server" class="form-control mb-2 mr-sm-2" ID="chkStock" />
                            </div>
                            <div class="col-lg-3" style="display: none">
                                <label>Featured</label>
                                <asp:CheckBox runat="server" class="form-control mb-2 mr-sm-2" ID="chkFeatured" />

                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6" style="display: none">
                                <label>Colors</label>
                                <asp:CheckBoxList RepeatDirection="Horizontal" runat="server" class="chks" ID="chkColor"></asp:CheckBoxList>
                            </div>

                            <div class="col-lg-3" style="display: none">
                                <label>Status</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtStatus" />

                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-9">
                                <label>Descriptions</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtDesc" />
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Add Gallery</label>
                                <div class="custom-file-container" data-upload-id="mySecondImage">
                                    <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                    <label class="custom-file-container__custom-file">
                                        <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp" multiple>
                                        <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                        <span class="custom-file-container__custom-file__custom-file-control"></span>
                                    </label>
                                    <span>.png, .jpeg, .jpg, .gif formats are required, Image Size Should be 533*800 px</span>
                                    <%=strPreviewDiv %>
                                    <div class="custom-file-container__image-preview">
                                    </div>

                                </div>
                            </div>
                            <div class="col-lg-5">
                                <a id="btnSavee" class="btn btn-primary" style="margin-top: 66px;">Upload</a>
                                <input type="hidden" id="pid" value="<%=strMaxId %>" />
                            </div>
                            <%--<div class="col-lg-4 layout-top-spacing" id="idTableDisplay" runat="server">
                                <div class="statbox widget box box-shadow">
                                    <div class="widget-content widget-content-area">
                                        <div class="row">
                                            <div class="col-lg-12">
                                                <div class="table-responsive mb-4 mt-4">
                                                    <table class="table table-hover" style="width: 100%">
                                                        <thead>
                                                            <tr>
                                                                <th>#</th>
                                                                <th>Image</th>
                                                                <th>Added On</th>
                                                                <th class="text-center">Action</th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <%=strImages %>
                                                        </tbody>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>--%>
                        </div>
                        <div class="row">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save & Add Price" OnClick="btnSave_Click" ValidationGroup="Save" Style="margin-top: 35px;" />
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
            $(".txtProduct").change(function () {
                $(".txtURL").val($(".txtProduct").val().toLowerCase().replace("-", " ").replace(".", " ").replace("?", " "));
            });
        });
        $('#btnSavee').on('click', function () {
            $('#btnSavee').empty();
            $('#btnSavee').append("Please wait...");
            var pid = $("#pid").val();
            var fileUpload = $("#fileUp").get(0);
            var files = fileUpload.files;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append(files[i].name, files[i]);
            }
            data.append("pid", pid);
            $.ajax({
                url: "product-images.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (result) {
                    if (result.split('|')[0] == "Success") {
                        const toast = swal.mixin({
                            toast: true,
                            position: 'top-end',
                            showConfirmButton: false,
                            timer: 3000,
                            padding: '2em'
                        });
                        toast({
                            type: 'success',
                            title: 'Uploaded successfully',
                            padding: '2em',
                        })
                        <%--setTimeout(function () { window.location.href = "add-product.aspx?id=" + <%=strMaxId%>; }, 3000);--%>
                        //setTimeout(function () { window.location.reload(); }, 3000);
                    }
                    else {
                        alert("error");
                        $('#btnSave').empty();
                        $('#btnSave').append("Upload");
                    }
                },
                error: function (err) {
                    $('#btnSave').empty();
                    $('#btnSave').append("Upload");
                    //alert(err.statusText)
                }
            });
        });


        $('.deleteItem').on('click', function () {
            var id = $(this).attr('data-id');
            var pid = $("#pid").val();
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
                        url: "add-product.aspx/Delete",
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
                                setTimeout(function () { window.location.reload(); }, 2000);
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
    </script>
</asp:Content>

