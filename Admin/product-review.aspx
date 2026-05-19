<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="product-review.aspx.cs" Inherits="Admin_product_review" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="widget-content widget-content-area layout-top-spacing mb-2">
            <div class="row">
                <div class="col-lg-12 ">
                    <h4>Product Review</h4>
                </div>
                <div class="col-lg-12">
                    <div class="row">
                        <div class="col-lg-2">
                            <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true" class="form-control mb-2 mr-sm-2" ID="ddlStatus">
                                <asp:ListItem Value="">Select Status</asp:ListItem>
                                <asp:ListItem>Approved</asp:ListItem>
                                <asp:ListItem>Pending</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                </div>
            </div>

            <div class="row ">
                <div class="col-lg-12">
                    <div class="table-responsive mb-4 mt-4">
                        <asp:GridView ID="myTable" CssClass=" table table-hover  table-bordered table-striped" runat="server" AllowPaging="true" PageSize="50" OnRowUpdating="myTable_RowUpdating" OnRowDeleting="myTable_RowDeleting" OnPageIndexChanging="myTable_PageIndexChanging" DataKeyNames="Id" AutoGenerateColumns="False">
                            <Columns>

                                <asp:TemplateField HeaderText="Sl. No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text="<%# Container.DataItemIndex + 1 %>" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Id" Visible="false" HeaderText="id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />

                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" SortExpression="ProductName" />
                                <asp:BoundField DataField="UserName" HeaderText="Name" SortExpression="UserName" />
                                <asp:BoundField DataField="EmailId" HeaderText="Email Id" SortExpression="EmailId" />
                                <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
                                <asp:TemplateField HeaderText="Review">
                                    <ItemTemplate>
                                        <a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='<%# Convert.ToString( Eval("Comments"))  %>'>
                                            <%# Eval("Ratings") %>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="AddedOn" DataFormatString="{0:dd/MMM/yyyy HH:mm tt}" HeaderText="Reviewed On" SortExpression="AddedOn" />
                                <asp:TemplateField HeaderText="Approve">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LinkButton2" CausesValidation="false" class="bs-tooltip" data-toggle="tooltip" data-placement="top" title="" data-original-title="Approve" OnClientClick="return confirm('Are you sure to approve this?');" CommandName="Update" runat="server"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-check-square"><polyline points="9 11 12 14 22 4"></polyline><path d="M21 12v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11"></path></svg></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LinkButton1" CausesValidation="false" class="bs-tooltip" data-toggle="tooltip" data-placement="top" title="" data-original-title="Delete" style="color:red;" OnClientClick="return confirm('Are you sure you want to delete this entry?');" CommandName="Delete" runat="server"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-trash-2"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path><line x1="10" y1="11" x2="10" y2="17"></line><line x1="14" y1="11" x2="14" y2="17"></line></svg></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                            <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                        </asp:GridView>

                    </div>
                </div>
            </div>

        </div>
    </div>
</asp:Content>

