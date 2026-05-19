<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="product-report.aspx.cs" Inherits="Admin_product_report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function checkAll(objRef) {

            var GridView = objRef.parentNode.parentNode.parentNode;

            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {

                //Get the Cell To find out ColumnIndex

                var row = inputList[i].parentNode.parentNode;

                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {

                    if (objRef.checked) {
                        inputList[i].checked = true;
                    }
                    else {
                        if (row.rowIndex % 2 == 0) {
                        }

                        else {
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }

    </script>
    <style>
        td, th {
            white-space: nowrap;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="widget-content widget-content-area layout-top-spacing mb-2">
            <div class="row">
                <div class="col-lg-12 ">
                    <h4>Order Reports</h4>
                </div>
                <div class="col-lg-12">
                    <div class="row">
                        <div class="col-lg-2">
                            <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" placeholder="Search by Order Id/Name/Email" ID="txtSearch" />
                        </div>
                        <div class="col-lg-2">
                            <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlDay">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Today's Order</asp:ListItem>
                                <asp:ListItem>Last 7 Days Order</asp:ListItem>
                                <asp:ListItem>Last 30 Days Order</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-2">
                            <asp:TextBox runat="server" placeholder="From Date" class="form-control mb-2 mr-sm-2 datepicker" ID="txtFrom" />
                        </div>
                        <div class="col-lg-2">
                            <asp:TextBox runat="server" placeholder="From Date" class="form-control mb-2 mr-sm-2 datepicker" ID="txtTo" />
                        </div>
                        <div class="col-lg-2">
                            <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlStatus">
                                <asp:ListItem Value="">Select Status</asp:ListItem>
                                <asp:ListItem>Initiated</asp:ListItem>
                                <asp:ListItem>Pending</asp:ListItem>
                                <asp:ListItem>In Process</asp:ListItem>
                                <asp:ListItem>Cancelled</asp:ListItem>
                                <asp:ListItem>Dispatched</asp:ListItem>
                                <asp:ListItem>Delivered</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-2">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" Text="Search" OnClick="btnSearch_Click" />

                        </div>
                    </div>

                </div>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="Courier Name" class="form-control mb-2 mr-sm-2" MaxLength="100" ID="txtCourierName" />
                    <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtCourierName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="AWB Number" class="form-control mb-2 mr-sm-2" MaxLength="50" ID="txtAwbNumber" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAwbNumber" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="Tracking Link" class="form-control mb-2 mr-sm-2" ID="txtLink" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtLink" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-12">
                    <asp:Button runat="server" ID="btnDispatch" CssClass="btn btn-info" Text="Dispatch" ValidationGroup="Dispatch" OnClick="btnDispatch_Click" />
                    <asp:Button runat="server" ID="btnDelivered" CssClass="btn btn-success" Text="Deliver" OnClick="btnDelivered_Click" />
                    <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-danger" Text="Cancel" OnClick="btnCancel_Click" />
                    <asp:Button runat="server" ID="btnDelete" CssClass="btn btn-warning" Text="Delete" OnClick="btnDelete_Click" />
                    <asp:Button runat="server" ID="btnExport" CssClass="btn btn-secondary" Text="Export to Excel" OnClick="btnExport_Click" /> 
                </div>
            </div>
            <div class="row ">
                <div class="col-lg-12">
                    <div class="table-responsive mb-4 mt-4">
                        <asp:GridView ID="myTable" CssClass=" table table-hover  table-bordered table-striped" OnRowDataBound="myTable_RowDataBound" runat="server" AllowPaging="true" PageSize="50" OnPageIndexChanging="GridView1_PageIndexChanging" DataKeyNames="OrderGuid,OrderStatus" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sl. No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text="<%# Container.DataItemIndex + 1 %>" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Id" Visible="false" HeaderText="id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />
                                <asp:TemplateField HeaderText="OrderId">
                                    <ItemTemplate>
                                        <a target="_blank" class=" shadow-none badge outline-badge-primary" href="/receipt.aspx?o=<%# Eval("OrderGuid") %>"><%# Eval("OrderId") %></a>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="UserName" HeaderText="Name" SortExpression="UserName" />
                                <asp:TemplateField HeaderText="Email Id">
                                    <ItemTemplate>
                                        <a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='<%# Convert.ToString( Eval("BillingAddress")).Replace("|", ",") %>'>
                                            <%# Eval("EmailId") %>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mobile">
                                    <ItemTemplate>
                                        <a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='<%# Convert.ToString( Eval("DeliveryAddress")).Replace("|", ",") %>'>
                                            <%# Eval("Contact") %>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="OrderOn" DataFormatString="{0:dd/MMM/yyyy HH:mm tt}" HeaderText="Ordered On" SortExpression="OrderOn" /> 
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrderStatus" runat="server"></asp:Label>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="TotalPrice" HeaderText="Total Price" SortExpression="TotalPrice" />
                                <asp:BoundField DataField="PaymentId" HeaderText="PaymentId" SortExpression="PaymentId" />
                                <asp:BoundField DataField="LastUpdatedOn" DataFormatString="{0:dd/MMM/yyyy HH:mm tt}" HeaderText="Last Updated On" SortExpression="LastUpdatedOn" />
                                 
                            </Columns>
                            <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                        </asp:GridView>

                    </div>
                </div>
            </div>

        </div>
    </div>

</asp:Content>

