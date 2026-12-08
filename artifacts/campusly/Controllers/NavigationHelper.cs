using Microsoft.AspNetCore.Mvc;

namespace Campusly.Controllers;

internal static class NavigationHelper
{
    /// <summary>
    /// Resolves a safe local return URL from an explicit query/form parameter or same-origin Referer,
    /// avoiding self-loops and auth pages, and falling back to <paramref name="fallbackUrl"/>.
    /// </summary>
    public static string ResolveReturnUrl(Controller controller, string? returnUrl, string fallbackUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && controller.Url.IsLocalUrl(returnUrl))
            return returnUrl;

        var referer = controller.Request.Headers.Referer.ToString();
        if (!string.IsNullOrWhiteSpace(referer)
            && Uri.TryCreate(referer, UriKind.Absolute, out var refUri)
            && string.Equals(refUri.Host, controller.Request.Host.Host, StringComparison.OrdinalIgnoreCase)
            && refUri.Port == (controller.Request.Host.Port ?? refUri.Port))
        {
            var currentPath = controller.Request.PathBase.Add(controller.Request.Path).Value ?? "";
            var candidate = refUri.PathAndQuery;

            if (!string.Equals(refUri.AbsolutePath, currentPath, StringComparison.OrdinalIgnoreCase)
                && !refUri.AbsolutePath.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase)
                && !refUri.AbsolutePath.Contains("/Account/Register", StringComparison.OrdinalIgnoreCase)
                && controller.Url.IsLocalUrl(candidate))
            {
                return candidate;
            }
        }

        return fallbackUrl;
    }
}
