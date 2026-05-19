<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="service.aspx.cs" Inherits="service" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        h1.title_block {
            font-size: 52px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="section bg-theme">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h1 class="title_block">Service</h1>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <a href="eventfloristik.aspx">
                        <div class="service">
                            <img src="img/service/eventfloristik.jpg" class="img-responsive" />
                            <div class="service-name">
                                Eventfloristik
                            </div>
                        </div>
                    </a>
                </div>
                <div class="col-md-4">
                    <a href="hochzeitsfloristik.aspx">
                        <div class="service">
                            <img src="img/service/hochzeitsfloristik.jpg" class="img-responsive" />
                            <div class="service-name">
                                Hochzeitsfloristik
                            </div>
                        </div>
                    </a>
                </div>
                <div class="col-md-4">
                    <a href="firmenfloristik.aspx">
                        <div class="service">
                            <img src="img/service/firmenabo.jpg" class="img-responsive" />
                            <div class="service-name">
                                Firmen Abo
                            </div>
                        </div>
                    </a>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <a href="muttertag.aspx">
                        <div class="service">
                            <img src="img/service/muttertag.jpg" class="img-responsive" />
                            <div class="service-name">
                                Muttertag
                            </div>
                        </div>
                    </a>
                </div>
                <div class="col-md-4">
                    <a href="trauerfloristik.aspx">
                        <div class="service">
                            <img src="img/service/trauerfloristik.jpg" class="img-responsive" />
                            <div class="service-name">
                                Trauerfloristik
                            </div>
                        </div>
                    </a>
                </div>
                <div class="col-md-4">
                    <a href="adventfloristik.aspx">
                        <div class="service">
                            <img src="img/service/adventsfloristik.jpg" class="img-responsive" />
                            <div class="service-name">
                                Adventfloristik
                            </div>
                        </div>
                    </a>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4">
                    <a href="valentinstag.aspx">
                    <div class="service">
                        <img src="img/service/valentinstag.jpg" class="img-responsive" />
                        <div class="service-name">
                            Valentinstag
                        </div>
                    </div>
                        </a>
                </div>

            </div>
    </section>
</asp:Content>

