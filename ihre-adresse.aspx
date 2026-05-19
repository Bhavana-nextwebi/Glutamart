<%@ Page Title="IHRE ADRESSE" Language="C#" MasterPageFile="~/user.master" AutoEventWireup="true" CodeFile="ihre-adresse.aspx.cs" Inherits="ihre_adresse" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="col-md-8">
        <div class="row">
            <div class="col-md-12">
                <div class="user-profile w-100">
                    <h4>IHRE ADRESSE</h4>
                    <hr> 
                    <div class="form-group">
                        <div class="col-md-12">
                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Vorname<sup>*</sup></label>
                                <asp:TextBox ID="txtAFName"  MaxLength="50"  CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAFName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Nachname <sup>*</sup></label>
                                <asp:TextBox ID="txtALName"  MaxLength="50"  CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtALName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Firma</label>
                                <asp:TextBox ID="txtCompany" CssClass="form-control" MaxLength="200"  runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCompany" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Adresse <sup>*</sup></label>
                                <asp:TextBox ID="txtAddress1" CssClass="form-control" MaxLength="200"  runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress1" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Adresszusatz <sup>*</sup></label>
                                <asp:TextBox ID="txtAddress2" CssClass="form-control" MaxLength="200" runat="server"></asp:TextBox>
                                <p class="small-font">Wohnung, Einheit, Gebäude, Stockwerk, usw.</p>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddress2" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Stadt <sup>*</sup></label>
                                <asp:TextBox ID="txtCity" CssClass="form-control" MaxLength="50" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCity" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">PLZ <sup>*</sup></label>
                                <asp:TextBox ID="txtZip" CssClass="form-control" MaxLength="10" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCity" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Land <sup>*</sup></label>
                                <asp:DropDownList ID="ddlCountry" CssClass="form-control" runat="server">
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
                            </div>
                        </div>
                    </div>

                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Ergänzende Angaben <sup>*</sup></label>
                                <asp:TextBox ID="txtAddlInfo" TextMode="MultiLine" MaxLength="200" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtAddlInfo" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                     <div class="row">   <div class="col-lg-12">
                            <label class="bold-label">Festnetznummer</label>
                            <asp:TextBox ID="txtLandline" CssClass="form-control" MaxLength="20" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom" TargetControlID="txtLandline" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                        </div></div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Mobilfunknummer</label>
                                <asp:TextBox ID="txtMobile" CssClass="form-control" MaxLength="20" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom" TargetControlID="txtMobile" FilterMode="ValidChars" ValidChars="+ 0123456789"></asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <label class="bold-label">Geben Sie eine Kurzbezeichnung für diese Adresse ein, um sie künftig leichter zu finden  <sup>*</sup></label>
                                <asp:TextBox ID="txtShortName" CssClass="form-control" MaxLength="50" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtShortName" SetFocusOnError="true" ValidationGroup="Register" ErrorMessage="Feld kann nicht leer sein"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="Register" Text="Aktualisieren" OnClick="btnSubmit_Click" class="btn button btn-default margin-top-30" />
                                <p class="pull-right required"><span><sup>*</sup>Required field</span></p>
                            </div>
                        </div>
                    </div>

                    <div class="clearfix">&nbsp;</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

