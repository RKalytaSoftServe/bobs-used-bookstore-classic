using Microsoft.AspNetCore.Http;

namespace Bookstore.Web.Helpers
{
    public static class HttpRequestExtensions
    {
        /// <summary>
        /// Gets the return URL for use as redirect_uri in OpenID Connect flows.
        /// </summary>
        public static string GetReturnUrl(this HttpRequest request)
        {
            return $"{request.Scheme}://{request.Host}/signin-oidc";
        }
    }
}
