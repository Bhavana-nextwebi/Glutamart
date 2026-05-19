<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="registration.aspx.cs" Inherits="registration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="columns" class="columns-container" style="padding-bottom: 50px; padding-top: 50px;">
        <div class="container">
            <div class="page-checkout checkout-page">
                <div class="row">
                    <div class="col-lg-3"></div>
                    <div class="checkoutleft address-detail col-lg-6 col-md-7 col-sm-12 col-xs-12">

                        <h4>ERSTELLEN SIE EIN KONTO</h4>

                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                                        <asp:ListItem>Frau</asp:ListItem>
                                        <asp:ListItem>Herr</asp:ListItem>
                                        <asp:ListItem>Keine</asp:ListItem>
                                        <asp:ListItem>Firma</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox1" CssClass="form-control" placeholder="Vorname*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox2" CssClass="form-control" placeholder="Nachname*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox3" CssClass="form-control" placeholder="Firma" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="row">
                                    <div class="col-md-8">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox4" CssClass="form-control" placeholder="Straße*" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox5" CssClass="form-control" placeholder="Hausnr*" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox6" CssClass="form-control" placeholder="Adresszusatz (optional)" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox7" CssClass="form-control" placeholder="PLZ*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox8" CssClass="form-control" placeholder="Ort*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server">
                                        <asp:ListItem>Land*</asp:ListItem>
                                        <asp:ListItem>Deutschland</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox9" CssClass="form-control" placeholder="Telefonnummer" runat="server"></asp:TextBox>
                                </div>
                            </div>


                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="checkbox-style1">
                                    <asp:CheckBox ID="CheckBox1" CssClass="checkbox-margin" runat="server" />Absender ist nicht der Empfänger
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <h5>Absender und Rechnungsadresse</h5>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:DropDownList ID="DropDownList3" CssClass="form-control" runat="server">
                                        <asp:ListItem>Frau</asp:ListItem>
                                        <asp:ListItem>Herr</asp:ListItem>
                                        <asp:ListItem>Keine</asp:ListItem>
                                        <asp:ListItem>Firma</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox10" CssClass="form-control" placeholder="Vorname*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox11" CssClass="form-control" placeholder="Nachname*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox12" CssClass="form-control" placeholder="Firma" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="row">
                                    <div class="col-md-8">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox13" CssClass="form-control" placeholder="Straße*" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <asp:TextBox ID="TextBox14" CssClass="form-control" placeholder="Hausnr*" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox15" CssClass="form-control" placeholder="Adresszusatz (optional)" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox16" CssClass="form-control" placeholder="PLZ*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox17" CssClass="form-control" placeholder="Ort*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:DropDownList ID="DropDownList4" CssClass="form-control" runat="server">
                                        <asp:ListItem>Land*</asp:ListItem>
                                        <asp:ListItem>Deutschland</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox18" CssClass="form-control" placeholder="Telefonnummer" runat="server"></asp:TextBox>
                                </div>
                            </div>


                        </div>
                     

                         <h4>Ihre Zugangsdaten</h4>
                        <p>Mit Ihren Zugangsdaten behalten Sie alle Bestellungen in Ihrem Konto im Überblick und können auf Lieferzeiten individuell Einfluss nehmen.</p>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox28" CssClass="form-control" placeholder="Email-Adresse*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox19" CssClass="form-control" placeholder="Passwort*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox30" CssClass="form-control" placeholder="Passwort*" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:TextBox ID="TextBox29" CssClass="form-control" placeholder="Ihr Geburtsdatum TT.MM.JJJJ" runat="server"></asp:TextBox>
                                </div>
                            </div>
                          

                        </div>
                           <div class="row">
                            <div class="col-md-6">
                                <p>Pflichtfelder*</p>
                            </div>
                               <div class="col-md-6"> <div class="actions-continue pull-right">
                            <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-proceed" Text="Registrieren" />
                        
                        </div></div>
                        </div>
                       
                    </div>
                    


                </div>
            </div>
        </div>
    </div>
</asp:Content>

