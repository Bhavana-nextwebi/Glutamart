<%@ Page Title="Glutamart Blogs - Our Expert Guides on Whitening and Wellness Products" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="blogs.aspx.cs" Inherits="blogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="description" content="Explore Glutamart's Blogs on Skin Whitening Pills, Skin Whitening Creams, Skin Whitening Injections, and Weight Loss & Weight Gain Capsules for insights and tips">
     <meta name="keywords" content="Buy Skin whitening Creams, skin whitening Soaps, skin whitening Injections & Pills In India, Glutathione injections, Skin whitening cream, Glutathione Skin whitening capsules, Glutathione soap,Best skin whitening cream ,skin whitening products , beauty products">
      <link rel="canonical" href="https://www.glutamart.com/blogs.aspx" />
    <style>
        .post-content {
            min-height: 225px;
        }

        .btn-readmore {
            position: absolute;
            bottom: 50px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="breadcrumb" class="clearfix">
        <div class="container">
            <div class="breadcrumb clearfix">
                <ul class="ul-breadcrumb">
                    <li><a href="index.html" title="Home">Home</a></li>
                    <li><span>blogs</span></li>
                </ul>
            </div>
        </div>
    </div>
    <div id="columns" class="columns-container">
        <div class="container">
            <div class="row">
                <div id="center_column" class="col-lg-12 col-md-12">
                    <div class="blog-posts clearfix">
                        <h1 class="title_block title-blog">Blogs</h1>
                        <div class="row">

                            <%=strBlogs %>
                            <%--   <div class="col-md-4">
                                <div class='post post-large margin-bottom-30'>
                                    <div class='post-image'>
                                        <a href='blog-detail.aspx'>
                                            <img src='img/blog/870x578/1.jpg' alt='' class='img-responsive'>
                                        </a>
                                        <div class='post-meta'>
                                            <div class='post-meta-lr'>
                                                <span class='post-author'>
                                                    <i class='zmdi zmdi-account'></i>
                                                    By <a href='#'>Admin</a>
                                                </span>
                                                <span class='post-date'><i class='zmdi zmdi-calendar'></i>10 oct, 2017</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class='post-content'>
                                        <h4 class='title_block title-blog'><a href='blog-detail.aspx' title='Nullam ullamcorper nisl quis ornare molestie'>Nullam ullamcorper nisl quis ornare molestie</a></h4>
                                        <div class='des'>Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</div>
                                        <a class='btn-readmore' href='blog-detail.aspx' title='Read more'>Read more <i class='zmdi zmdi-chevron-right'></i></a>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="post post-large margin-bottom-30">
                                    <div class="post-image">
                                        <a href="blog-detail.aspx">
                                            <img src="img/blog/870x578/1.jpg" alt="" class="img-responsive">
                                        </a>
                                        <div class="post-meta">
                                            <div class="post-meta-lr">
                                                <span class="post-author">
                                                    <i class="zmdi zmdi-account"></i>
                                                    By <a href="#">Admin</a>
                                                </span>
                                                <span class="post-date"><i class="zmdi zmdi-calendar"></i>10 oct, 2017</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="post-content">
                                        <h4 class="title_block title-blog"><a href="blog-detail.aspx" title="Nullam ullamcorper nisl quis ornare molestie">Nullam ullamcorper nisl quis ornare molestie</a></h4>
                                        <div class="des">Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</div>
                                        <a class="btn-readmore" href="blog-detail.aspx" title="Read more">Read more <i class="zmdi zmdi-chevron-right"></i></a>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">

                                <div class="post post-large margin-bottom-30">
                                    <div class="post-image">
                                        <a href="blog-detail.aspx">
                                            <img src="img/blog/870x578/1.jpg" alt="" class="img-responsive">
                                        </a>
                                        <div class="post-meta">
                                            <div class="post-meta-lr">
                                                <span class="post-author">
                                                    <i class="zmdi zmdi-account"></i>
                                                    By <a href="#">Admin</a>
                                                </span>
                                                <span class="post-date"><i class="zmdi zmdi-calendar"></i>10 oct, 2017</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="post-content">
                                        <h4 class="title_block title-blog"><a href="blog-detail.aspx" title="Nullam ullamcorper nisl quis ornare molestie">Nullam ullamcorper nisl quis ornare molestie</a></h4>
                                        <div class="des">Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</div>
                                        <a class="btn-readmore" href="blog-detail.aspx" title="Read more">Read more <i class="zmdi zmdi-chevron-right"></i></a>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="post post-large margin-bottom-30">
                                    <div class="post-image">
                                        <a href="blog-detail.aspx">
                                            <img src="img/blog/870x578/1.jpg" alt="" class="img-responsive">
                                        </a>
                                        <div class="post-meta">
                                            <div class="post-meta-lr">
                                                <span class="post-author">
                                                    <i class="zmdi zmdi-account"></i>
                                                    By <a href="#">Admin</a>
                                                </span>
                                                <span class="post-date"><i class="zmdi zmdi-calendar"></i>10 oct, 2017</span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="post-content">
                                        <h4 class="title_block"><a href="blog-detail.aspx" title="Nullam ullamcorper nisl quis ornare molestie">Nullam ullamcorper nisl quis ornare molestie</a></h4>
                                        <div class="des">Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.</div>
                                        <a class="btn-readmore" href="blog-detail.aspx" title="Read more">Read more <i class="zmdi zmdi-chevron-right"></i></a>
                                    </div>
                                </div>
                            </div>--%>
                        </div>
                    </div>
                </div>
                <%--<div id="right_column" class="sidebar col-lg-3 col-md-3">
                    <div id="recent-posts" class="block recent-posts margin-top-30">
                        <h4 class="title_block title-blog">Recent posts</h4>
                        <div class="block_content">
                            <ul class="posts-list margin-top-15">
                                <%=strTop5Blogs %>
                                <%--<li>
                                    <div class='media'>
                                        <div class='post-image pull-left'>
                                            <a href='blog-detail.aspx'>
                                                <img class='img-responsive' src='img/blog/870x578/1.jpg' alt='' width='90' height='54'>
                                            </a>
                                        </div>
                                        <div class='post-info media-body'>
                                            <h5><a href='blog-detail.aspx' title='Nullam ullamcorper'>Nullam ullamcorper</a></h5>
                                            <div class='post-meta'>
                                                <span class='post-date'>
                                                    <i class='zmdi zmdi-calendar'></i>10 oct, 2017
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>
                                <li>
                                    <div class="media">
                                        <div class="post-image pull-left">
                                            <a href="blog-detail.aspx">
                                                <img class="img-responsive" src="img/blog/870x578/2.jpg" alt="" width="90" height="54">
                                            </a>
                                        </div>
                                        <div class="post-info media-body">
                                            <h5><a href="blog-detail.aspx" title="Turpis at eleifend">Turpis at eleifend</a></h5>
                                            <div class="post-meta">
                                                <span class="post-date">
                                                    <i class="zmdi zmdi-calendar"></i>10 oct, 2017
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>
                                <li>
                                    <div class="media">
                                        <div class="post-image pull-left">
                                            <a href="blog-detail.aspx">
                                                <img class="img-responsive" src="img/blog/870x578/3.jpg" alt="" width="90" height="54">
                                            </a>
                                        </div>
                                        <div class="post-info media-body">
                                            <h5><a href="blog-detail.aspx" title="Aenean porta ac">Aenean porta ac</a></h5>
                                            <div class="post-meta">
                                                <span class="post-date">
                                                    <i class="zmdi zmdi-calendar"></i>10 oct, 2017
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>
                                <li>
                                    <div class="media">
                                        <div class="post-image pull-left">
                                            <a href="blog-detail.aspx">
                                                <img class="img-responsive" src="img/blog/870x578/4.jpg" alt="" width="90" height="54">
                                            </a>
                                        </div>
                                        <div class="post-info media-body">
                                            <h5><a href="blog-detail.aspx" title="Porta ac sed faucibus">Porta ac sed faucibus</a></h5>
                                            <div class="post-meta">
                                                <span class="post-date">
                                                    <i class="zmdi zmdi-calendar"></i>10 oct, 2017
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>
                                <li>
                                    <div class="media">
                                        <div class="post-image pull-left">
                                            <a href="blog-detail.aspx">
                                                <img class="img-responsive" src="img/blog/870x578/5.jpg" alt="" width="90" height="54">
                                            </a>
                                        </div>
                                        <div class="post-info media-body">
                                            <h5><a href="blog-detail.aspx" title="Eleifend elit aenean">Eleifend elit aenean</a></h5>
                                            <div class="post-meta">
                                                <span class="post-date">
                                                    <i class="zmdi zmdi-calendar"></i>10 oct, 2017
                                                </span>
                                            </div>
                                        </div>
                                    </div>
                                </li>
                            </ul>
                        </div>
                    </div>

                </div>--%>
            </div>
        </div>
    </div>
    <script src="/vendor/jquery/jquery.min.js"></script>
    <script>
        $(document).ready(function () {
            var maxHeight = Math.max.apply(null, $(".post-large").map(function () {
                return $(this).innerHeight();
            }).get());
            $(".post-large").css("min-height", maxHeight + 30);
        });
    </script>
</asp:Content>

