<%@ Application Language="C#" %>

<%@ Import Namespace="System.Web.Routing" %>
<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup
        RegisterProducts(RouteTable.Routes);
    }

    void RegisterProducts(RouteCollection routes)
    {
        routes.Clear();
        routes.Ignore("{resource}.axd/{*pathInfo}");
        routes.MapPageRoute("/Category", "category/{CName}", "~/product-listing.aspx");
        routes.MapPageRoute("/Anlasse", "brand/{AName}", "~/anlasse-listings.aspx");//
        routes.MapPageRoute("/Blog", "blog/{BName}", "~/blog-detail.aspx");
        routes.MapPageRoute("/Product", "shop/{ProductName}", "~/product-detail.aspx");
    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }

</script>
