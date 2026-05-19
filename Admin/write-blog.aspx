<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="write-blog.aspx.cs" Inherits="Admin_write_blog" %>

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
                                <h4>Write Blogs</h4>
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
                                <label>Blog Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtBlogName" ID="txtBlogName" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtBlogName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Blog URL</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Posted By</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtPostedBy" />
                            </div>
                            <div class="col-lg-3">
                                <label>Posted On</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 datepicker" ID="txtDate" />

                            </div>
                        </div>
                        <div class="row  mb-2">
                            <div class="col-lg-3">
                                <label>Short Descriptions</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtShortDesc" />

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
                                <label>Page Title</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtPageTitle" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-lg-8">
                                <label>Descriptions</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtDesc" />
                              
                            </div>
                            <div class="col-lg-4">
                                <label>Thumb Image</label>
                                <asp:FileUpload ID="FileUpload1" runat="server" ToolTip="Maxmimum 1 MB file size" CssClass="form-control"></asp:FileUpload>
                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats are required, Image Size Should be 870*578 px</small><br />
                                <%=strThumbImage %>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" Style="margin-top: 35px;" />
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
            $(".txtBlogName").change(function () {
                $(".txtURL").val($(".txtBlogName").val().toLowerCase().replace("-", " ").replace(".", " ").replace("?", " "));
            });
        });
    </script>
</asp:Content>

