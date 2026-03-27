namespace Bookstore.Web.Areas.Admin
{
    /// <summary>
    /// In ASP.NET Core, area registration is handled via endpoint routing.
    /// Areas are configured using MapAreaControllerRoute in Program.cs / RouteConfig.
    /// The [Area("Admin")] attribute on controllers and MapAreaControllerRoute route pattern
    /// replace the legacy AreaRegistration.RegisterAllAreas() mechanism.
    /// </summary>
    public static class AdminAreaRegistration
    {
        public const string AreaName = "Admin";
    }
}
