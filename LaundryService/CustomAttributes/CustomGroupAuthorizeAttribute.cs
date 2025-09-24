using LaundryService.CustomAttributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using static LaundryService.CustomAttributes.enumsexample;

public class CustomGroupAuthorizeAttribute : TypeFilterAttribute
{
    public CustomGroupAuthorizeAttribute(params string[] rolenames) : base(typeof(CustomGroupAuthorizeFilter))
    {
        Arguments = new object[] { rolenames };

        //var roleStrings = rolenames.Select(r => r.ToString()).ToArray(); // convert to string here
        //Arguments = new object[] { roleStrings };
        
      //  Arguments = new object[] { rolenames.Select(r => r.ToString()).ToArray() };
    }

    private class CustomGroupAuthorizeFilter : IAuthorizationFilter
    {
        private readonly string[] _requiredRoles;
        private readonly IMemoryCache _cache;

        public CustomGroupAuthorizeFilter(string[] requiredRoles, IMemoryCache cache)
        {
            _requiredRoles = requiredRoles;
            _cache = cache;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;

            var groupId = httpContext.Session.GetInt32("GroupId");
            if (groupId == null)
            {
                context.Result = new RedirectToActionResult("Login", "Login", null);
                return;
            }

            string cacheKey = $"GroupRoles_{groupId}";
            if (!_cache.TryGetValue(cacheKey, out List<string> cachedRoles))
            {
                context.Result = new RedirectToActionResult("Index", "AccessDenied", null);
                return;
            }

            
            bool hasPermission = _requiredRoles.Any(role => cachedRoles.Contains(role, StringComparer.OrdinalIgnoreCase));

            if (!hasPermission)
            {
                context.Result = new RedirectToActionResult("Index", "AccessDenied", null);
            }
        }
    }
}
