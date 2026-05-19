<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="blog-detail.aspx.cs" Inherits="blog_detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link rel="canonical" href="<%=Request.Url.ToString().ToLower() %>" />
    <style>
        .post-content {
     width: 100%; 
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="breadcrumb" class="clearfix">
        <div class="container">
            <div class="breadcrumb clearfix">
                <ul class="ul-breadcrumb">
                    <li><a href="/Default.aspx" title="Home">Home</a></li>
                    <li><span>blogs Details</span></li>
                </ul>
                
            </div>
        </div>
    </div>

    <div id="columns" class="columns-container">
        <!-- container -->
        <div class="container">
            <div class="row">
                <!-- end left_column -->
                <div class="col-lg-2 col-md-2"></div>
                <div id="center_column" class="col-lg-8 col-md-8">
                    <div class="single-post">
                        <div class="blog-detail">
                            <h2 class="bread-title"><%=strBlogName %></h2>
                            <div class="blog-image">
                                 <img src="<%=strBlogImage %>" class="img-responsive">
                                <img src="" alt="" title="" class="img-responsive">
                                <div class="post-meta">
                                    <div class="post-meta-lr">
                                        <span class="post-author">
                                            <i class="zmdi zmdi-account"></i>
                                            By <%=strPostedBy %>
                                        </span>
                                        <span class="post-date"><i class="zmdi zmdi-calendar"></i> <%=strPostedOn %></span>
                                        
                                    </div>
                                    <!-- end post-meta-left -->
                                </div>
                                <!-- end post-meta -->
                            </div>

                            <div class="post-content">
                                <%=strBlogDesc %>
                               <%-- <p>
                                    Lorem ipsum dolor sit amet, consectetuer adipiscing elit, sed diam nonummy nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat. Ut wisi enim ad minim veniam, quis nostrud exerci tation ullamcorper suscipit lobortis nisl ut aliquip ex ea commodo consequat. Duis autem vel eum iriure dolor in hendrerit in vulputate velit esse molestie consequat, vel illum dolore eu feugiat nulla facilisis at vero eros et accumsan et iusto odio dignissim qui blandit praesent luptatum zzril delenit augue duis dolore te feugait nulla facilisi. Lorem ipsum dolor sit amet, consectetuer adipiscing elit, sed diam nonummy nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat. Ut wisi enim ad minim veniam, quis nostrud exerci tation ullamcorper suscipit lobortis nisl ut aliquip ex ea
                                </p>
                                <p>
                                    Lorem ipsum dolor sit amet, consectetuer adipiscing elit, sed diam nonummy nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat. Ut wisi enim ad minim veniam, quis nostrud exerci tation ullamcorper suscipit lobortis nisl ut aliquip ex ea commodo consequat. Duis autem vel eum iriure dolor in hendrerit in vulputate velit esse molestie consequat, vel illum dolore eu feugiat nulla facilisis at vero eros et accumsan et iusto odio dignissim qui blandit praesent luptatum zzril delenit augue duis dolore te feugait nulla facilisi. Lorem ipsum dolor sit amet, consectetuer adipiscing elit, sed diam nonummy nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat. Ut wisi enim ad minim veniam, quis nostrud exerci tation ullamcorper suscipit lobortis nisl ut aliquip ex ea
                                </p>--%>
                            </div>

                        </div>
                    </div>
                </div>
                
            </div>
        </div>
        <!-- end container -->
    </div>
</asp:Content>

