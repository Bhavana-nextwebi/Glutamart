<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Async="true" CodeFile="zurkasse.aspx.cs" Inherits="zurkasse" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div id="breadcrumb" class="clearfix">
        <div class="container">
            <div class="breadcrumb clearfix">
                <ul class="ul-breadcrumb">
                    <li><a href="/Default.aspx" title="Home">Home</a></li>
                    <li><span>Zurkasse</span></li>
                </ul>
                <h2 class="bread-title">Zurkasse</h2>
            </div>
        </div>
    </div>
    <div id="columns" class="columns-container" style="padding-bottom: 50px;">
        <div class="container">
            <div class="page-checkout">
                <div class="row">
                    <div class="checkoutleft col-lg-9 col-md-9 col-sm-9 col-xs-12">

                        <div class="row">
                            <div class="col-md-8">
                                <p class="p-semi-bold">Wiederkehrender Kunde? <a href="login.aspx">Zum Einloggen hier klicken</a>.</p>

                            </div>
                            <%--<div class="col-md-4">
                                <a href="#" class="btn button btn-default btn-right">Neue Adresse hinzufügen </a>
                            </div>--%>
                            <div class="form-group">
                                <div class="col-md-12">
                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                    <%--<asp:ValidationSummary ID="vs1" ShowSummary="true" ForeColor="Red"  runat="server" ValidationGroup="Checkout" ShowValidationErrors="true"  DisplayMode="BulletList" />--%>
                                </div>
                            </div>
                        </div>
                        <div class="panel-group" id="accordion">
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a class="accordion-toggle" data-toggle="collapse" data-parent="#accordion" href="#collapseOne">IHRE RECHNUNGSADRESSE
                                        </a>
                                    </h4>
                                </div>
                                <div id="collapseOne" class="accordion-body collapse">
                                    <div class="panel-body">
                                        <div class="form-horizontal">
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <label class="bold-label">Vorname <sup>*</sup></label>
                                                        <asp:TextBox ID="txtFName2" placeholder="Vorname" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName2" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <label class="bold-label">Nachname <sup>*</sup></label>
                                                        <asp:TextBox ID="txtLName2" placeholder="Nachname" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtLName2" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <label class="bold-label">E-Mail <sup>*</sup></label>
                                                        <asp:TextBox ID="txtEmail" placeholder="E-Mail" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Ungültige E-Mail-Adresse" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <label class="bold-label">Firma</label>
                                                        <asp:TextBox ID="txtCompany2" placeholder="Firma" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">USt-Identifikationsnummer</label>
                                                        <asp:TextBox ID="txtVat2" placeholder="USt-Identifikationsnummer" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Adresse <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtAddress11" placeholder="Adresse" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress11" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Adresszusatz </label>
                                                        <asp:TextBox ID="txtAddress22" placeholder="Adresszusatz" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Stadt <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtCity2" placeholder="Stadt" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCity2" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">PLZ  <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtZip2" placeholder="PLZ" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtZip2" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <label class="bold-label">Land <sup>*</sup></label>
                                                        <asp:DropDownList ID="ddlCountry2" CssClass="form-control" runat="server">
                                                            <asp:ListItem Value="0">Select Country</asp:ListItem>
                                                            <asp:ListItem>Afghanistan</asp:ListItem>
                                                            <asp:ListItem>Ägypten</asp:ListItem>
                                                            <asp:ListItem>Åland-Inseln</asp:ListItem>
                                                            <asp:ListItem>Albanien</asp:ListItem>
                                                            <asp:ListItem>Algerien</asp:ListItem>
                                                            <asp:ListItem>Amerikanisch-Samoa</asp:ListItem>
                                                            <asp:ListItem>Amerikanische Jungferninseln</asp:ListItem>
                                                            <asp:ListItem>Andorra</asp:ListItem>
                                                            <asp:ListItem>Angola</asp:ListItem>
                                                            <asp:ListItem>Anguilla</asp:ListItem>
                                                            <asp:ListItem>Antarktis</asp:ListItem>
                                                            <asp:ListItem>Antigua und Barbuda</asp:ListItem>
                                                            <asp:ListItem>Äquatorialguinea</asp:ListItem>
                                                            <asp:ListItem>Argentinien</asp:ListItem>
                                                            <asp:ListItem>Armenien</asp:ListItem>
                                                            <asp:ListItem>Aruba</asp:ListItem>
                                                            <asp:ListItem>Aserbaidschan</asp:ListItem>
                                                            <asp:ListItem>Äthiopien</asp:ListItem>
                                                            <asp:ListItem>Australien</asp:ListItem>
                                                            <asp:ListItem>Bahamas</asp:ListItem>
                                                            <asp:ListItem>Bahrain</asp:ListItem>
                                                            <asp:ListItem>Bangladesch</asp:ListItem>
                                                            <asp:ListItem>Barbados</asp:ListItem>
                                                            <asp:ListItem>Belgien</asp:ListItem>
                                                            <asp:ListItem>Belize</asp:ListItem>
                                                            <asp:ListItem>Benin</asp:ListItem>
                                                            <asp:ListItem>Bermuda</asp:ListItem>
                                                            <asp:ListItem>Bhutan</asp:ListItem>
                                                            <asp:ListItem>Bolivien</asp:ListItem>
                                                            <asp:ListItem>Bosnien und Herzegowina</asp:ListItem>
                                                            <asp:ListItem>Botswana</asp:ListItem>
                                                            <asp:ListItem>Bouvet-Insel</asp:ListItem>
                                                            <asp:ListItem>Brasilien</asp:ListItem>
                                                            <asp:ListItem>Britische Jungferninseln</asp:ListItem>
                                                            <asp:ListItem>Britisches Territorium im Indischen Ozean</asp:ListItem>
                                                            <asp:ListItem>Brunei Darussalam</asp:ListItem>
                                                            <asp:ListItem>Bulgarien</asp:ListItem>
                                                            <asp:ListItem>Burkina Faso</asp:ListItem>
                                                            <asp:ListItem>Burundi</asp:ListItem>
                                                            <asp:ListItem>Cayman-Inseln</asp:ListItem>
                                                            <asp:ListItem>Chile</asp:ListItem>
                                                            <asp:ListItem>China</asp:ListItem>
                                                            <asp:ListItem>Cookinseln</asp:ListItem>
                                                            <asp:ListItem>Costa Rica</asp:ListItem>
                                                            <asp:ListItem>Côte d'Ivoire</asp:ListItem>
                                                            <asp:ListItem>Dänemark</asp:ListItem>
                                                            <asp:ListItem>Demokratische Republik Kongo</asp:ListItem>
                                                            <asp:ListItem>Deutschland</asp:ListItem>
                                                            <asp:ListItem>Dominica</asp:ListItem>
                                                            <asp:ListItem>Dominikanische Republik</asp:ListItem>
                                                            <asp:ListItem>Dschibuti</asp:ListItem>
                                                            <asp:ListItem>Ecuador</asp:ListItem>
                                                            <asp:ListItem>El Salvador</asp:ListItem>
                                                            <asp:ListItem>Eritrea</asp:ListItem>
                                                            <asp:ListItem>Estland</asp:ListItem>
                                                            <asp:ListItem>Falklandinseln</asp:ListItem>
                                                            <asp:ListItem>Färöer-Inseln</asp:ListItem>
                                                            <asp:ListItem>Fidschi</asp:ListItem>
                                                            <asp:ListItem>Finnland</asp:ListItem>
                                                            <asp:ListItem>Frankreich</asp:ListItem>
                                                            <asp:ListItem>Französisch-Guyana</asp:ListItem>
                                                            <asp:ListItem>Französisch-Polynesien</asp:ListItem>
                                                            <asp:ListItem>Französische Süd- und Antarktisgebiete</asp:ListItem>
                                                            <asp:ListItem>Gabun</asp:ListItem>
                                                            <asp:ListItem>Gambia</asp:ListItem>
                                                            <asp:ListItem>Georgien</asp:ListItem>
                                                            <asp:ListItem>Ghana</asp:ListItem>
                                                            <asp:ListItem>Gibraltar</asp:ListItem>
                                                            <asp:ListItem>Grenada</asp:ListItem>
                                                            <asp:ListItem>Griechenland</asp:ListItem>
                                                            <asp:ListItem>Grönland</asp:ListItem>
                                                            <asp:ListItem>Guadeloupe</asp:ListItem>
                                                            <asp:ListItem>Guam</asp:ListItem>
                                                            <asp:ListItem>Guatemala</asp:ListItem>
                                                            <asp:ListItem>Guernsey</asp:ListItem>
                                                            <asp:ListItem>Guinea</asp:ListItem>
                                                            <asp:ListItem>Guinea-Bissau</asp:ListItem>
                                                            <asp:ListItem>Guyana</asp:ListItem>
                                                            <asp:ListItem>Haiti</asp:ListItem>
                                                            <asp:ListItem>Heard und McDonaldinseln</asp:ListItem>
                                                            <asp:ListItem>Honduras</asp:ListItem>
                                                            <asp:ListItem>Hongkong</asp:ListItem>
                                                            <asp:ListItem>Indien</asp:ListItem>
                                                            <asp:ListItem>Indonesien</asp:ListItem>
                                                            <asp:ListItem>Insel Man</asp:ListItem>
                                                            <asp:ListItem>Irak</asp:ListItem>
                                                            <asp:ListItem>Iran</asp:ListItem>
                                                            <asp:ListItem>Irland</asp:ListItem>
                                                            <asp:ListItem>Island</asp:ListItem>
                                                            <asp:ListItem>Israel</asp:ListItem>
                                                            <asp:ListItem>Italien</asp:ListItem>
                                                            <asp:ListItem>Jamaika</asp:ListItem>
                                                            <asp:ListItem>Japan</asp:ListItem>
                                                            <asp:ListItem>Jemen</asp:ListItem>
                                                            <asp:ListItem>Jersey</asp:ListItem>
                                                            <asp:ListItem>Jordanien</asp:ListItem>
                                                            <asp:ListItem>Kambodscha</asp:ListItem>
                                                            <asp:ListItem>Kamerun</asp:ListItem>
                                                            <asp:ListItem>Kanada</asp:ListItem>
                                                            <asp:ListItem>Kap Verde</asp:ListItem>
                                                            <asp:ListItem>Kasachstan</asp:ListItem>
                                                            <asp:ListItem>Katar</asp:ListItem>
                                                            <asp:ListItem>Kenia</asp:ListItem>
                                                            <asp:ListItem>Kirgisistan</asp:ListItem>
                                                            <asp:ListItem>Kiribati</asp:ListItem>
                                                            <asp:ListItem>Kokos- (Keeling-)Inseln</asp:ListItem>
                                                            <asp:ListItem>Kolumbien</asp:ListItem>
                                                            <asp:ListItem>Komoren</asp:ListItem>
                                                            <asp:ListItem>Kongo</asp:ListItem>
                                                            <asp:ListItem>Kroatien</asp:ListItem>
                                                            <asp:ListItem>Kuba</asp:ListItem>
                                                            <asp:ListItem>Kuwait</asp:ListItem>
                                                            <asp:ListItem>Laos</asp:ListItem>
                                                            <asp:ListItem>Lesotho</asp:ListItem>
                                                            <asp:ListItem>Lettland</asp:ListItem>
                                                            <asp:ListItem>Libanon</asp:ListItem>
                                                            <asp:ListItem>Liberia</asp:ListItem>
                                                            <asp:ListItem>Libyen</asp:ListItem>
                                                            <asp:ListItem>Liechtenstein</asp:ListItem>
                                                            <asp:ListItem>Litauen</asp:ListItem>
                                                            <asp:ListItem>Luxemburg</asp:ListItem>
                                                            <asp:ListItem>Macau</asp:ListItem>
                                                            <asp:ListItem>Madagaskar</asp:ListItem>
                                                            <asp:ListItem>Malawi</asp:ListItem>
                                                            <asp:ListItem>Malaysia</asp:ListItem>
                                                            <asp:ListItem>Malediven</asp:ListItem>
                                                            <asp:ListItem>Mali</asp:ListItem>
                                                            <asp:ListItem>Malta</asp:ListItem>
                                                            <asp:ListItem>Marokko</asp:ListItem>
                                                            <asp:ListItem>Marshallinseln</asp:ListItem>
                                                            <asp:ListItem>Martinique</asp:ListItem>
                                                            <asp:ListItem>Mauretanien</asp:ListItem>
                                                            <asp:ListItem>Mauritius</asp:ListItem>
                                                            <asp:ListItem>Mayotte</asp:ListItem>
                                                            <asp:ListItem>Mazedonien</asp:ListItem>
                                                            <asp:ListItem>Mexiko</asp:ListItem>
                                                            <asp:ListItem>Mikronesien</asp:ListItem>
                                                            <asp:ListItem>Monaco</asp:ListItem>
                                                            <asp:ListItem>Mongolei</asp:ListItem>
                                                            <asp:ListItem>Montenegro</asp:ListItem>
                                                            <asp:ListItem>Montserrat</asp:ListItem>
                                                            <asp:ListItem>Mosambik</asp:ListItem>
                                                            <asp:ListItem>Myanmar (Burma)</asp:ListItem>
                                                            <asp:ListItem>Namibia</asp:ListItem>
                                                            <asp:ListItem>Nauru</asp:ListItem>
                                                            <asp:ListItem>Nepal</asp:ListItem>
                                                            <asp:ListItem>Neukaledonien</asp:ListItem>
                                                            <asp:ListItem>Neuseeland</asp:ListItem>
                                                            <asp:ListItem>Nicaragua</asp:ListItem>
                                                            <asp:ListItem>Niederlande</asp:ListItem>
                                                            <asp:ListItem>Niederländische Antillen</asp:ListItem>
                                                            <asp:ListItem>Niger</asp:ListItem>
                                                            <asp:ListItem>Nigeria</asp:ListItem>
                                                            <asp:ListItem>Niue</asp:ListItem>
                                                            <asp:ListItem>Nordkorea</asp:ListItem>
                                                            <asp:ListItem>Nördliche Mariana-Inseln</asp:ListItem>
                                                            <asp:ListItem>Norfolkinsel</asp:ListItem>
                                                            <asp:ListItem>Norwegen</asp:ListItem>
                                                            <asp:ListItem>Oman</asp:ListItem>
                                                            <asp:ListItem>Österreich</asp:ListItem>
                                                            <asp:ListItem>Pakistan</asp:ListItem>
                                                            <asp:ListItem>Palästinensische Autonomiegebiete</asp:ListItem>
                                                            <asp:ListItem>Palau</asp:ListItem>
                                                            <asp:ListItem>Panama</asp:ListItem>
                                                            <asp:ListItem>Papua-Neuguinea</asp:ListItem>
                                                            <asp:ListItem>Paraguay</asp:ListItem>
                                                            <asp:ListItem>Peru</asp:ListItem>
                                                            <asp:ListItem>Philippinen</asp:ListItem>
                                                            <asp:ListItem>Pitcairn</asp:ListItem>
                                                            <asp:ListItem>Polen</asp:ListItem>
                                                            <asp:ListItem>Portugal</asp:ListItem>
                                                            <asp:ListItem>Puerto Rico</asp:ListItem>
                                                            <asp:ListItem>Republik Moldau</asp:ListItem>
                                                            <asp:ListItem>Réunion</asp:ListItem>
                                                            <asp:ListItem>Ruanda</asp:ListItem>
                                                            <asp:ListItem>Rumänien</asp:ListItem>
                                                            <asp:ListItem>Russische Föderation</asp:ListItem>
                                                            <asp:ListItem>Saint Martin</asp:ListItem>
                                                            <asp:ListItem>Saint-Barthélemy</asp:ListItem>
                                                            <asp:ListItem>Salomoninseln</asp:ListItem>
                                                            <asp:ListItem>Sambia</asp:ListItem>
                                                            <asp:ListItem>Samoa</asp:ListItem>
                                                            <asp:ListItem>San Marino</asp:ListItem>
                                                            <asp:ListItem>São Tomé und Príncipe</asp:ListItem>
                                                            <asp:ListItem>Saudi-Arabien</asp:ListItem>
                                                            <asp:ListItem>Schweden</asp:ListItem>
                                                            <asp:ListItem>Schweiz</asp:ListItem>
                                                            <asp:ListItem>Senegal</asp:ListItem>
                                                            <asp:ListItem>Serbien</asp:ListItem>
                                                            <asp:ListItem>Seychellen</asp:ListItem>
                                                            <asp:ListItem>Sierra Leone</asp:ListItem>
                                                            <asp:ListItem>Simbabwe</asp:ListItem>
                                                            <asp:ListItem>Singapur</asp:ListItem>
                                                            <asp:ListItem>Slowakei</asp:ListItem>
                                                            <asp:ListItem>Slowenien</asp:ListItem>
                                                            <asp:ListItem>Somalia</asp:ListItem>
                                                            <asp:ListItem>South Georgia und die Südlichen Sandwichinseln</asp:ListItem>
                                                            <asp:ListItem>Spanien</asp:ListItem>
                                                            <asp:ListItem>Sri Lanka</asp:ListItem>
                                                            <asp:ListItem>St. Kitts und Nevis</asp:ListItem>
                                                            <asp:ListItem>St. Lucia</asp:ListItem>
                                                            <asp:ListItem>St. Pierre und Miquelon</asp:ListItem>
                                                            <asp:ListItem>St. Vincent und die Grenadinen</asp:ListItem>
                                                            <asp:ListItem>Südafrika</asp:ListItem>
                                                            <asp:ListItem>Sudan</asp:ListItem>
                                                            <asp:ListItem>Südkorea</asp:ListItem>
                                                            <asp:ListItem>Suriname</asp:ListItem>
                                                            <asp:ListItem>Svalbard und Jan Mayen</asp:ListItem>
                                                            <asp:ListItem>Swasiland</asp:ListItem>
                                                            <asp:ListItem>Syrien</asp:ListItem>
                                                            <asp:ListItem>Tadschikistan</asp:ListItem>
                                                            <asp:ListItem>Taiwan</asp:ListItem>
                                                            <asp:ListItem>Thailand</asp:ListItem>
                                                            <asp:ListItem>Timor-Leste</asp:ListItem>
                                                            <asp:ListItem>Togo</asp:ListItem>
                                                            <asp:ListItem>Tokelau</asp:ListItem>
                                                            <asp:ListItem>Tonga</asp:ListItem>
                                                            <asp:ListItem>Trinidad und Tobago</asp:ListItem>
                                                            <asp:ListItem>Tschad</asp:ListItem>
                                                            <asp:ListItem>Tschechische Republik</asp:ListItem>
                                                            <asp:ListItem>Tunesien</asp:ListItem>
                                                            <asp:ListItem>Türkei</asp:ListItem>
                                                            <asp:ListItem>Turkmenistan</asp:ListItem>
                                                            <asp:ListItem>Turks- und Caicosinseln</asp:ListItem>
                                                            <asp:ListItem>Tuvalu</asp:ListItem>
                                                            <asp:ListItem>Uganda</asp:ListItem>
                                                            <asp:ListItem>Ukraine</asp:ListItem>
                                                            <asp:ListItem>Ungarn</asp:ListItem>
                                                            <asp:ListItem>Uruguay</asp:ListItem>
                                                            <asp:ListItem>Usbekistan</asp:ListItem>
                                                            <asp:ListItem>Vanuatu</asp:ListItem>
                                                            <asp:ListItem>Vatikanstadt</asp:ListItem>
                                                            <asp:ListItem>Venezuela</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Arabische Emirate</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Republik Tansania</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Staaten</asp:ListItem>
                                                            <asp:ListItem>Vereinigtes Königreich</asp:ListItem>
                                                            <asp:ListItem>Vietnam</asp:ListItem>
                                                            <asp:ListItem>Wallis und Futuna</asp:ListItem>
                                                            <asp:ListItem>Weihnachtsinseln</asp:ListItem>
                                                            <asp:ListItem>Weißrussland</asp:ListItem>
                                                            <asp:ListItem>Westsahara</asp:ListItem>
                                                            <asp:ListItem>Zentralafrikanische Republik</asp:ListItem>
                                                            <asp:ListItem>Zypern</asp:ListItem>


                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="ddlCountry2" InitialValue="0" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Festnetznummer </label>
                                                        <asp:TextBox ID="txtLandline2" placeholder="Festnetznummer" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom" TargetControlID="txtLandline2" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Mobilfunknummer </label>
                                                        <asp:TextBox ID="txtMobile2" placeholder="Mobilfunknummer" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom" TargetControlID="txtMobile2" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Ergänzende Angaben </label>
                                                        <asp:TextBox ID="txtSup2" placeholder="test" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <%--<div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <button class="btn btn-primary pull-right">Speichern</button>
                                                    </div>
                                                </div>
                                            </div>--%>

                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Wunschliefertermin, Grußkartentext </label>
                                                        <asp:TextBox ID="txtOtherInfo" placeholder="Wunschliefertermin, Grußkartentext" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a class="accordion-toggle" data-toggle="collapse" data-parent="#accordion" href="#collapseTwo">IHRE LIEFERADRESSE</a>
                                    </h4>
                                </div>
                                <div id="collapseTwo" class="accordion-body collapse in">
                                    <div class="panel-body">
                                        <div class="form-horizontal">
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Vorname <sup>*</sup></label>
                                                        <asp:TextBox ID="txtFName1" placeholder="Vorname" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName1" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <label class="bold-label">Nachname <sup>*</sup></label>
                                                        <asp:TextBox ID="txtLName1" placeholder="Nachname" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtFName1" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <label class="bold-label">Firma</label>
                                                        <asp:TextBox ID="txtCompany1" placeholder="Firma" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">USt-Identifikationsnummer</label>
                                                        <asp:TextBox ID="txtVat1" placeholder="12345" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Adresse <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtAddress1" placeholder="Adresse" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress1" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Adresszusatz </label>
                                                        <asp:TextBox ID="txtAddress2" placeholder="Indiranagar, Bangalore" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Stadt <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtCity1" placeholder="Stadt" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCity1" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">PLZ  <sup>*</sup> </label>
                                                        <asp:TextBox ID="txtZip1" OnTextChanged="txtZip1_TextChanged" AutoPostBack="true" placeholder="PLZ" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtZip1" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <label class="bold-label">Land <sup>*</sup></label>

                                                        <asp:DropDownList ID="ddlCountry1" CssClass="form-control" runat="server">
                                                            <asp:ListItem Value="0">Select Country</asp:ListItem>
                                                            <asp:ListItem>Afghanistan</asp:ListItem>
                                                            <asp:ListItem>Ägypten</asp:ListItem>
                                                            <asp:ListItem>Åland-Inseln</asp:ListItem>
                                                            <asp:ListItem>Albanien</asp:ListItem>
                                                            <asp:ListItem>Algerien</asp:ListItem>
                                                            <asp:ListItem>Amerikanisch-Samoa</asp:ListItem>
                                                            <asp:ListItem>Amerikanische Jungferninseln</asp:ListItem>
                                                            <asp:ListItem>Andorra</asp:ListItem>
                                                            <asp:ListItem>Angola</asp:ListItem>
                                                            <asp:ListItem>Anguilla</asp:ListItem>
                                                            <asp:ListItem>Antarktis</asp:ListItem>
                                                            <asp:ListItem>Antigua und Barbuda</asp:ListItem>
                                                            <asp:ListItem>Äquatorialguinea</asp:ListItem>
                                                            <asp:ListItem>Argentinien</asp:ListItem>
                                                            <asp:ListItem>Armenien</asp:ListItem>
                                                            <asp:ListItem>Aruba</asp:ListItem>
                                                            <asp:ListItem>Aserbaidschan</asp:ListItem>
                                                            <asp:ListItem>Äthiopien</asp:ListItem>
                                                            <asp:ListItem>Australien</asp:ListItem>
                                                            <asp:ListItem>Bahamas</asp:ListItem>
                                                            <asp:ListItem>Bahrain</asp:ListItem>
                                                            <asp:ListItem>Bangladesch</asp:ListItem>
                                                            <asp:ListItem>Barbados</asp:ListItem>
                                                            <asp:ListItem>Belgien</asp:ListItem>
                                                            <asp:ListItem>Belize</asp:ListItem>
                                                            <asp:ListItem>Benin</asp:ListItem>
                                                            <asp:ListItem>Bermuda</asp:ListItem>
                                                            <asp:ListItem>Bhutan</asp:ListItem>
                                                            <asp:ListItem>Bolivien</asp:ListItem>
                                                            <asp:ListItem>Bosnien und Herzegowina</asp:ListItem>
                                                            <asp:ListItem>Botswana</asp:ListItem>
                                                            <asp:ListItem>Bouvet-Insel</asp:ListItem>
                                                            <asp:ListItem>Brasilien</asp:ListItem>
                                                            <asp:ListItem>Britische Jungferninseln</asp:ListItem>
                                                            <asp:ListItem>Britisches Territorium im Indischen Ozean</asp:ListItem>
                                                            <asp:ListItem>Brunei Darussalam</asp:ListItem>
                                                            <asp:ListItem>Bulgarien</asp:ListItem>
                                                            <asp:ListItem>Burkina Faso</asp:ListItem>
                                                            <asp:ListItem>Burundi</asp:ListItem>
                                                            <asp:ListItem>Cayman-Inseln</asp:ListItem>
                                                            <asp:ListItem>Chile</asp:ListItem>
                                                            <asp:ListItem>China</asp:ListItem>
                                                            <asp:ListItem>Cookinseln</asp:ListItem>
                                                            <asp:ListItem>Costa Rica</asp:ListItem>
                                                            <asp:ListItem>Côte d'Ivoire</asp:ListItem>
                                                            <asp:ListItem>Dänemark</asp:ListItem>
                                                            <asp:ListItem>Demokratische Republik Kongo</asp:ListItem>
                                                            <asp:ListItem>Deutschland</asp:ListItem>
                                                            <asp:ListItem>Dominica</asp:ListItem>
                                                            <asp:ListItem>Dominikanische Republik</asp:ListItem>
                                                            <asp:ListItem>Dschibuti</asp:ListItem>
                                                            <asp:ListItem>Ecuador</asp:ListItem>
                                                            <asp:ListItem>El Salvador</asp:ListItem>
                                                            <asp:ListItem>Eritrea</asp:ListItem>
                                                            <asp:ListItem>Estland</asp:ListItem>
                                                            <asp:ListItem>Falklandinseln</asp:ListItem>
                                                            <asp:ListItem>Färöer-Inseln</asp:ListItem>
                                                            <asp:ListItem>Fidschi</asp:ListItem>
                                                            <asp:ListItem>Finnland</asp:ListItem>
                                                            <asp:ListItem>Frankreich</asp:ListItem>
                                                            <asp:ListItem>Französisch-Guyana</asp:ListItem>
                                                            <asp:ListItem>Französisch-Polynesien</asp:ListItem>
                                                            <asp:ListItem>Französische Süd- und Antarktisgebiete</asp:ListItem>
                                                            <asp:ListItem>Gabun</asp:ListItem>
                                                            <asp:ListItem>Gambia</asp:ListItem>
                                                            <asp:ListItem>Georgien</asp:ListItem>
                                                            <asp:ListItem>Ghana</asp:ListItem>
                                                            <asp:ListItem>Gibraltar</asp:ListItem>
                                                            <asp:ListItem>Grenada</asp:ListItem>
                                                            <asp:ListItem>Griechenland</asp:ListItem>
                                                            <asp:ListItem>Grönland</asp:ListItem>
                                                            <asp:ListItem>Guadeloupe</asp:ListItem>
                                                            <asp:ListItem>Guam</asp:ListItem>
                                                            <asp:ListItem>Guatemala</asp:ListItem>
                                                            <asp:ListItem>Guernsey</asp:ListItem>
                                                            <asp:ListItem>Guinea</asp:ListItem>
                                                            <asp:ListItem>Guinea-Bissau</asp:ListItem>
                                                            <asp:ListItem>Guyana</asp:ListItem>
                                                            <asp:ListItem>Haiti</asp:ListItem>
                                                            <asp:ListItem>Heard und McDonaldinseln</asp:ListItem>
                                                            <asp:ListItem>Honduras</asp:ListItem>
                                                            <asp:ListItem>Hongkong</asp:ListItem>
                                                            <asp:ListItem>Indien</asp:ListItem>
                                                            <asp:ListItem>Indonesien</asp:ListItem>
                                                            <asp:ListItem>Insel Man</asp:ListItem>
                                                            <asp:ListItem>Irak</asp:ListItem>
                                                            <asp:ListItem>Iran</asp:ListItem>
                                                            <asp:ListItem>Irland</asp:ListItem>
                                                            <asp:ListItem>Island</asp:ListItem>
                                                            <asp:ListItem>Israel</asp:ListItem>
                                                            <asp:ListItem>Italien</asp:ListItem>
                                                            <asp:ListItem>Jamaika</asp:ListItem>
                                                            <asp:ListItem>Japan</asp:ListItem>
                                                            <asp:ListItem>Jemen</asp:ListItem>
                                                            <asp:ListItem>Jersey</asp:ListItem>
                                                            <asp:ListItem>Jordanien</asp:ListItem>
                                                            <asp:ListItem>Kambodscha</asp:ListItem>
                                                            <asp:ListItem>Kamerun</asp:ListItem>
                                                            <asp:ListItem>Kanada</asp:ListItem>
                                                            <asp:ListItem>Kap Verde</asp:ListItem>
                                                            <asp:ListItem>Kasachstan</asp:ListItem>
                                                            <asp:ListItem>Katar</asp:ListItem>
                                                            <asp:ListItem>Kenia</asp:ListItem>
                                                            <asp:ListItem>Kirgisistan</asp:ListItem>
                                                            <asp:ListItem>Kiribati</asp:ListItem>
                                                            <asp:ListItem>Kokos- (Keeling-)Inseln</asp:ListItem>
                                                            <asp:ListItem>Kolumbien</asp:ListItem>
                                                            <asp:ListItem>Komoren</asp:ListItem>
                                                            <asp:ListItem>Kongo</asp:ListItem>
                                                            <asp:ListItem>Kroatien</asp:ListItem>
                                                            <asp:ListItem>Kuba</asp:ListItem>
                                                            <asp:ListItem>Kuwait</asp:ListItem>
                                                            <asp:ListItem>Laos</asp:ListItem>
                                                            <asp:ListItem>Lesotho</asp:ListItem>
                                                            <asp:ListItem>Lettland</asp:ListItem>
                                                            <asp:ListItem>Libanon</asp:ListItem>
                                                            <asp:ListItem>Liberia</asp:ListItem>
                                                            <asp:ListItem>Libyen</asp:ListItem>
                                                            <asp:ListItem>Liechtenstein</asp:ListItem>
                                                            <asp:ListItem>Litauen</asp:ListItem>
                                                            <asp:ListItem>Luxemburg</asp:ListItem>
                                                            <asp:ListItem>Macau</asp:ListItem>
                                                            <asp:ListItem>Madagaskar</asp:ListItem>
                                                            <asp:ListItem>Malawi</asp:ListItem>
                                                            <asp:ListItem>Malaysia</asp:ListItem>
                                                            <asp:ListItem>Malediven</asp:ListItem>
                                                            <asp:ListItem>Mali</asp:ListItem>
                                                            <asp:ListItem>Malta</asp:ListItem>
                                                            <asp:ListItem>Marokko</asp:ListItem>
                                                            <asp:ListItem>Marshallinseln</asp:ListItem>
                                                            <asp:ListItem>Martinique</asp:ListItem>
                                                            <asp:ListItem>Mauretanien</asp:ListItem>
                                                            <asp:ListItem>Mauritius</asp:ListItem>
                                                            <asp:ListItem>Mayotte</asp:ListItem>
                                                            <asp:ListItem>Mazedonien</asp:ListItem>
                                                            <asp:ListItem>Mexiko</asp:ListItem>
                                                            <asp:ListItem>Mikronesien</asp:ListItem>
                                                            <asp:ListItem>Monaco</asp:ListItem>
                                                            <asp:ListItem>Mongolei</asp:ListItem>
                                                            <asp:ListItem>Montenegro</asp:ListItem>
                                                            <asp:ListItem>Montserrat</asp:ListItem>
                                                            <asp:ListItem>Mosambik</asp:ListItem>
                                                            <asp:ListItem>Myanmar (Burma)</asp:ListItem>
                                                            <asp:ListItem>Namibia</asp:ListItem>
                                                            <asp:ListItem>Nauru</asp:ListItem>
                                                            <asp:ListItem>Nepal</asp:ListItem>
                                                            <asp:ListItem>Neukaledonien</asp:ListItem>
                                                            <asp:ListItem>Neuseeland</asp:ListItem>
                                                            <asp:ListItem>Nicaragua</asp:ListItem>
                                                            <asp:ListItem>Niederlande</asp:ListItem>
                                                            <asp:ListItem>Niederländische Antillen</asp:ListItem>
                                                            <asp:ListItem>Niger</asp:ListItem>
                                                            <asp:ListItem>Nigeria</asp:ListItem>
                                                            <asp:ListItem>Niue</asp:ListItem>
                                                            <asp:ListItem>Nordkorea</asp:ListItem>
                                                            <asp:ListItem>Nördliche Mariana-Inseln</asp:ListItem>
                                                            <asp:ListItem>Norfolkinsel</asp:ListItem>
                                                            <asp:ListItem>Norwegen</asp:ListItem>
                                                            <asp:ListItem>Oman</asp:ListItem>
                                                            <asp:ListItem>Österreich</asp:ListItem>
                                                            <asp:ListItem>Pakistan</asp:ListItem>
                                                            <asp:ListItem>Palästinensische Autonomiegebiete</asp:ListItem>
                                                            <asp:ListItem>Palau</asp:ListItem>
                                                            <asp:ListItem>Panama</asp:ListItem>
                                                            <asp:ListItem>Papua-Neuguinea</asp:ListItem>
                                                            <asp:ListItem>Paraguay</asp:ListItem>
                                                            <asp:ListItem>Peru</asp:ListItem>
                                                            <asp:ListItem>Philippinen</asp:ListItem>
                                                            <asp:ListItem>Pitcairn</asp:ListItem>
                                                            <asp:ListItem>Polen</asp:ListItem>
                                                            <asp:ListItem>Portugal</asp:ListItem>
                                                            <asp:ListItem>Puerto Rico</asp:ListItem>
                                                            <asp:ListItem>Republik Moldau</asp:ListItem>
                                                            <asp:ListItem>Réunion</asp:ListItem>
                                                            <asp:ListItem>Ruanda</asp:ListItem>
                                                            <asp:ListItem>Rumänien</asp:ListItem>
                                                            <asp:ListItem>Russische Föderation</asp:ListItem>
                                                            <asp:ListItem>Saint Martin</asp:ListItem>
                                                            <asp:ListItem>Saint-Barthélemy</asp:ListItem>
                                                            <asp:ListItem>Salomoninseln</asp:ListItem>
                                                            <asp:ListItem>Sambia</asp:ListItem>
                                                            <asp:ListItem>Samoa</asp:ListItem>
                                                            <asp:ListItem>San Marino</asp:ListItem>
                                                            <asp:ListItem>São Tomé und Príncipe</asp:ListItem>
                                                            <asp:ListItem>Saudi-Arabien</asp:ListItem>
                                                            <asp:ListItem>Schweden</asp:ListItem>
                                                            <asp:ListItem>Schweiz</asp:ListItem>
                                                            <asp:ListItem>Senegal</asp:ListItem>
                                                            <asp:ListItem>Serbien</asp:ListItem>
                                                            <asp:ListItem>Seychellen</asp:ListItem>
                                                            <asp:ListItem>Sierra Leone</asp:ListItem>
                                                            <asp:ListItem>Simbabwe</asp:ListItem>
                                                            <asp:ListItem>Singapur</asp:ListItem>
                                                            <asp:ListItem>Slowakei</asp:ListItem>
                                                            <asp:ListItem>Slowenien</asp:ListItem>
                                                            <asp:ListItem>Somalia</asp:ListItem>
                                                            <asp:ListItem>South Georgia und die Südlichen Sandwichinseln</asp:ListItem>
                                                            <asp:ListItem>Spanien</asp:ListItem>
                                                            <asp:ListItem>Sri Lanka</asp:ListItem>
                                                            <asp:ListItem>St. Kitts und Nevis</asp:ListItem>
                                                            <asp:ListItem>St. Lucia</asp:ListItem>
                                                            <asp:ListItem>St. Pierre und Miquelon</asp:ListItem>
                                                            <asp:ListItem>St. Vincent und die Grenadinen</asp:ListItem>
                                                            <asp:ListItem>Südafrika</asp:ListItem>
                                                            <asp:ListItem>Sudan</asp:ListItem>
                                                            <asp:ListItem>Südkorea</asp:ListItem>
                                                            <asp:ListItem>Suriname</asp:ListItem>
                                                            <asp:ListItem>Svalbard und Jan Mayen</asp:ListItem>
                                                            <asp:ListItem>Swasiland</asp:ListItem>
                                                            <asp:ListItem>Syrien</asp:ListItem>
                                                            <asp:ListItem>Tadschikistan</asp:ListItem>
                                                            <asp:ListItem>Taiwan</asp:ListItem>
                                                            <asp:ListItem>Thailand</asp:ListItem>
                                                            <asp:ListItem>Timor-Leste</asp:ListItem>
                                                            <asp:ListItem>Togo</asp:ListItem>
                                                            <asp:ListItem>Tokelau</asp:ListItem>
                                                            <asp:ListItem>Tonga</asp:ListItem>
                                                            <asp:ListItem>Trinidad und Tobago</asp:ListItem>
                                                            <asp:ListItem>Tschad</asp:ListItem>
                                                            <asp:ListItem>Tschechische Republik</asp:ListItem>
                                                            <asp:ListItem>Tunesien</asp:ListItem>
                                                            <asp:ListItem>Türkei</asp:ListItem>
                                                            <asp:ListItem>Turkmenistan</asp:ListItem>
                                                            <asp:ListItem>Turks- und Caicosinseln</asp:ListItem>
                                                            <asp:ListItem>Tuvalu</asp:ListItem>
                                                            <asp:ListItem>Uganda</asp:ListItem>
                                                            <asp:ListItem>Ukraine</asp:ListItem>
                                                            <asp:ListItem>Ungarn</asp:ListItem>
                                                            <asp:ListItem>Uruguay</asp:ListItem>
                                                            <asp:ListItem>Usbekistan</asp:ListItem>
                                                            <asp:ListItem>Vanuatu</asp:ListItem>
                                                            <asp:ListItem>Vatikanstadt</asp:ListItem>
                                                            <asp:ListItem>Venezuela</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Arabische Emirate</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Republik Tansania</asp:ListItem>
                                                            <asp:ListItem>Vereinigte Staaten</asp:ListItem>
                                                            <asp:ListItem>Vereinigtes Königreich</asp:ListItem>
                                                            <asp:ListItem>Vietnam</asp:ListItem>
                                                            <asp:ListItem>Wallis und Futuna</asp:ListItem>
                                                            <asp:ListItem>Weihnachtsinseln</asp:ListItem>
                                                            <asp:ListItem>Weißrussland</asp:ListItem>
                                                            <asp:ListItem>Westsahara</asp:ListItem>
                                                            <asp:ListItem>Zentralafrikanische Republik</asp:ListItem>
                                                            <asp:ListItem>Zypern</asp:ListItem>


                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="ddlCountry1" InitialValue="0" SetFocusOnError="true" ValidationGroup="Checkout" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Festnetznummer </label>
                                                        <asp:TextBox ID="txtLandline1" placeholder="Festnetznummer" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Custom" TargetControlID="txtLandline1" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Mobilfunknummer </label>
                                                        <asp:TextBox ID="txtMobile1" placeholder="Mobilfunknummer" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Custom" TargetControlID="txtMobile1" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <label class="bold-label">Ergänzende Angaben </label>
                                                        <asp:TextBox ID="txtSup1" placeholder="test" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <%-- <div class="form-group">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <button class="btn btn-primary pull-right">Speichern</button>
                                                    </div>
                                                </div>
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a class="accordion-toggle" data-toggle="collapse" data-parent="#accordion" href="#collapseThree">VERSAND:</a>
                                    </h4>
                                </div>
                                <div id="collapseThree" class="accordion-body collapse">
                                    <div class="panel-body">
                                        <table class="table table-bordered shop_tablecart">
                                            <thead>
                                                <tr>
                                                    <th class="product-thumbnail text-center">Artikel
                                                    </th>
                                                    <th class="product-name">Beschreibung
                                                    </th>
                                                    <th class="product-price text-right">Stückpreis
                                                    </th>
                                                    <th class="product-quantity text-center">Menge
                                                    </th>
                                                    <th class="product-subtotal text-right">Gesamt
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <%=strCarts %>
                                                <%--    <tr class="cart_table_item">
                                                    <td class="product-thumbnail text-center">
                                                        <a href="product-detail.aspx">
                                                            <img width="80" height="107" alt="" class="img-responsive" src="img/product/1.jpg">
                                                        </a>
                                                    </td>
                                                    <td class="product-name">
                                                        <a href="product-detail.aspx">Tulipa floriade - red</a>
                                                        <p><span>Artikelposition :</span> 2050</p>
                                                        <p><span>Size</span> : S</p>
                                                    </td>
                                                    <td class="product-price text-right">
                                                        <span class="amount">€299</span>
                                                    </td>
                                                    <td class="product-quantity text-center">1
                                                    </td>
                                                    <td class="product-subtotal text-right">
                                                        <span class="amount">€299</span>
                                                    </td>
                                                </tr>
                                                <tr class="cart_table_item">
                                                    <td class="product-thumbnail text-center">
                                                        <a href="product-detail.aspx">
                                                            <img width="80" height="107" alt="" class="img-responsive" src="img/product/2.jpg">
                                                        </a>
                                                    </td>
                                                    <td class="product-name">
                                                        <a href="product-detail.aspx">Tulipa floriade - red</a>
                                                        <p><span>Artikelposition :</span> 2050</p>
                                                        <p><span>Size</span> : S</p>
                                                    </td>
                                                    <td class="product-price text-right">
                                                        <span class="amount">€72</span>
                                                    </td>
                                                    <td class="product-quantity text-center">1
                                                    </td>
                                                    <td class="product-subtotal text-right">
                                                        <span class="amount">€72</span>
                                                    </td>
                                                </tr>
                                                <tr class="cart_table_item">
                                                    <td class="product-thumbnail text-center">
                                                        <a href="product-detail.aspx">
                                                            <img width="80" height="107" alt="" class="img-responsive" src="img/product/3.jpg">
                                                        </a>
                                                    </td>
                                                    <td class="product-name">
                                                        <a href="product-detail.aspx">Tulipa floriade - red</a>
                                                        <p><span>Artikelposition :</span> 2050</p>
                                                        <p><span>Size</span> : S</p>
                                                    </td>
                                                    <td class="product-price text-right">
                                                        <span class="amount">€60</span>
                                                    </td>
                                                    <td class="product-quantity text-center">1
                                                    </td>
                                                    <td class="product-subtotal text-right">
                                                        <span class="amount">€60</span>
                                                    </td>
                                                </tr>--%>
                                            </tbody>
                                        </table>

                                        <hr class="tall">

                                        <h4 class="heading-primary">Warenkorbsummen</h4>
                                        <table class="table cart-totals">
                                            <tbody>
                                                <tr class="cart-subtotal">
                                                    <th>
                                                        <strong>Gesamt Artikel (inkl. MwSt.)</strong>
                                                    </th>
                                                    <td>
                                                        <strong><span class="amount  "><%=strSubTotal %></span></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <th>Versandkosten</th>
                                                    <td class=" "><%=strShipping %><br />
                                                        <small>Die Versandkosten können sich je nach Postleitzahl ändern</small></td>

                                                </tr>
                                                <tr class="total">
                                                    <th>
                                                        <strong>GESAMT</strong>
                                                    </th>
                                                    <td>
                                                        <strong><span class="amount"><%=strTotal %></span></strong>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>

                                        <hr class="tall">

                                        <h4 class="heading-primary">Payment</h4>

                                        <div id="frmPayment">
                                            <%--<div class="row">
                                                <div class="col-md-12">
                                                    <span class="remember-box checkbox">
                                                        <label class="bold-label">
                                                            <input type="checkbox">Pay by bank wire (order processing will be longer)
                                                        </label>
                                                    </span>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <span class="remember-box checkbox">
                                                        <label class="bold-label">
                                                            <input type="checkbox">Pay by check (order processing will be longer)
                                                        </label>
                                                    </span>
                                                </div>
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="actions-continue pull-right">

                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Checkout" Text="Ich bestätige meine Bestellung" OnClick="btnSubmit_Click" class="btn btn-primary" />
                            <%--<input type="submit" value="I confirm my order" name="proceed" class="btn btn-primary">--%>
                        </div>
                    </div>
                    <div class="checkoutright col-lg-3 col-md-3 col-sm-3 col-xs-12">
                        <h4 class="title_block heading-medium">Warenkorbsummen</h4>
                        <table class="table cart-totals">
                            <tbody>
                                <tr class="cart-subtotal">
                                    <th>
                                        <strong>Gesamt Artikel (inkl. MwSt.)</strong> : <strong><span class="amount  "><%=strSubTotal %></span></strong>
                                    </th>

                                </tr>
                                <tr>
                                    <th>Versandkosten : <%=strShipping %>
                                        <br />
                                        <small>Die Versandkosten können sich je nach Postleitzahl ändern</small>
                                    </th>

                                </tr>
                                <tr class="total">
                                    <th>
                                        <strong>GESAMT</strong> : <span class="amount  "><%=strTotal %></span>
                                    </th>

                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <!-- end container -->
    </div>
</asp:Content>

