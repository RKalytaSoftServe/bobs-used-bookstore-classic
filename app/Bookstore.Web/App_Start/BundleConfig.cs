namespace Bookstore.Web
{
    /// <summary>
    /// Bundling via System.Web.Optimization is not available in ASP.NET Core.
    /// Static files are served directly via UseStaticFiles() middleware.
    /// For bundling and minification, consider using WebOptimizer or similar NuGet packages.
    /// </summary>
    public class BundleConfig
    {
        public static void RegisterBundles()
        {
            // Bundling is handled via static files in ASP.NET Core.
            // See Program.cs for UseStaticFiles() configuration.
        }
    }
}
