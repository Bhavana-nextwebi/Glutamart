<%@ Page Title="MY PERSONAL INFORMATION" Language="C#" MasterPageFile="./user.master" AutoEventWireup="true" CodeFile="my-profile.aspx.cs" Inherits="my_profile" %>
<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>MY PERSONAL INFORMATION</h4>
                    <hr>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <label class="bold-label">Gender</label>
                                    <asp:RadioButtonList ID="rblTitle" RepeatDirection="Horizontal" runat="server">
                                        <asp:ListItem Selected="True">Male</asp:ListItem>
                                        <asp:ListItem>Female</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">First name <sup>*</sup></label>
                                    <asp:TextBox runat="server" MaxLength="50" CssClass="form-control" ID="txtFName" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">Last name <sup>*</sup></label>
                                    <asp:TextBox runat="server" MaxLength="50" class="form-control" ID="txtLName" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtLName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group">
                                <div class="col-lg-12">
                                    <label class="bold-label">Mobile number<sup>*</sup></label>
                                    <asp:TextBox ID="txtMobile" MaxLength="20" CssClass="form-control" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom" TargetControlID="txtMobile" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtMobile" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group required">
                                <div class="col-lg-12">
                                    <label class="bold-label">E-Mail <sup>*</sup></label>
                                    <asp:TextBox runat="server" MaxLength="100" class="form-control" ID="txtEmail" />
                                    <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Invalis E-mail Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group">
                                <div class="col-md-12">
                                    <label class="bold-label">Date of birth</label>
                                </div>
                                <div class="col-lg-4 col-md-4 col-sm-4">
                                    <asp:DropDownList ID="ddlDay" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">Day</asp:ListItem>
                                        <asp:ListItem>1</asp:ListItem>
                                        <asp:ListItem>2</asp:ListItem>
                                        <asp:ListItem>3</asp:ListItem>
                                        <asp:ListItem>4</asp:ListItem>
                                        <asp:ListItem>5</asp:ListItem>
                                        <asp:ListItem>6</asp:ListItem>
                                        <asp:ListItem>7</asp:ListItem>
                                        <asp:ListItem>8</asp:ListItem>
                                        <asp:ListItem>9</asp:ListItem>
                                        <asp:ListItem>10</asp:ListItem>
                                        <asp:ListItem>11</asp:ListItem>
                                        <asp:ListItem>12</asp:ListItem>
                                        <asp:ListItem>13</asp:ListItem>
                                        <asp:ListItem>14</asp:ListItem>
                                        <asp:ListItem>15</asp:ListItem>
                                        <asp:ListItem>16</asp:ListItem>
                                        <asp:ListItem>17</asp:ListItem>
                                        <asp:ListItem>18</asp:ListItem>
                                        <asp:ListItem>19</asp:ListItem>
                                        <asp:ListItem>20</asp:ListItem>
                                        <asp:ListItem>21</asp:ListItem>
                                        <asp:ListItem>22</asp:ListItem>
                                        <asp:ListItem>23</asp:ListItem>
                                        <asp:ListItem>24</asp:ListItem>
                                        <asp:ListItem>25</asp:ListItem>
                                        <asp:ListItem>26</asp:ListItem>
                                        <asp:ListItem>27</asp:ListItem>
                                        <asp:ListItem>28</asp:ListItem>
                                        <asp:ListItem>29</asp:ListItem>
                                        <asp:ListItem>30</asp:ListItem>
                                        <asp:ListItem>31</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-4 col-md-4 col-sm-4">
                                    <asp:DropDownList ID="ddlMonth" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">Month</asp:ListItem>
                                        <asp:ListItem Value="Jan">Jan</asp:ListItem>
                                        <asp:ListItem Value="Feb">Feb</asp:ListItem>
                                        <asp:ListItem Value="Mar">Mar</asp:ListItem>
                                        <asp:ListItem Value="Apr">Apr</asp:ListItem>
                                        <asp:ListItem Value="May">May</asp:ListItem>
                                        <asp:ListItem Value="Jun">Jun</asp:ListItem>
                                        <asp:ListItem Value="Jul">Jul</asp:ListItem>
                                        <asp:ListItem Value="Aug">Aug</asp:ListItem>
                                        <asp:ListItem Value="Sep">Sep</asp:ListItem>
                                        <asp:ListItem Value="Oct">Oct</asp:ListItem>
                                        <asp:ListItem Value="Nov">Nov</asp:ListItem>
                                        <asp:ListItem Value="Dec">Dec</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-4 col-md-4 col-sm-4">
                                    <asp:DropDownList ID="ddlYear" CssClass="form-control" runat="server">
                                        <asp:ListItem Value="">-</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb1">
                        <div class="col-md-12">
                            <div class="form-group ">
                                <div class="col-lg-12">
                                    <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Register" Text="Aktualisieren" OnClick="btnSubmit_Click" class="btn button btn-default margin-top-30" />
                                    <p class="pull-right required"><span><sup>*</sup>Required field</span></p>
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

