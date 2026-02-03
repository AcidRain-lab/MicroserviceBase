using AlexSecurity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebAuthCoreBLL.SecureByRoleClasses;

namespace WebAuthCoreBLL.Helpers
{
    /// <summary>
    /// Centralized configuration for JWT/Cookie auth and policies.
    /// </summary>
    public static class UnifiedAuthHelper
    {
        public static void Configure(IServiceCollection services, IConfiguration config,
            bool enableJwt, bool enableCookie, bool requireHttps = false)
        {
            services.AddSingleton<AlxPermissionService>();

            if (enableJwt)
            {
                JwtAuthHelper.ConfigureJwt(services, config, requireHttps);
            }

            if (enableCookie)
            {
                CookieAuthHelper.ConfigureCookies(services, config, requireHttps);
            }

            services.AddAuthorization(options =>
            {
                if (enableJwt)
                {
                    options.AddPolicy("JwtPolicy", policy =>
                    {
                        policy.RequireAuthenticatedUser()
                              .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
                    });
                }

                if (enableCookie)
                {
                    options.AddPolicy("CookiePolicy", policy =>
                    {
                        policy.RequireAuthenticatedUser()
                              .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme);
                    });
                }

                // Legacy role-based policies for compatibility
                options.AddPolicy("RequireGuest", policy =>
                {
                    policy.RequireAssertion(ctx =>
                        (ctx.User?.Identity?.IsAuthenticated != true) ||
                        ctx.User.IsInRole(AlxRoles.Guest));
                });

                options.AddPolicy("RequireRegisteredUser", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    if (enableJwt && enableCookie)
                    {
                        policy.AddAuthenticationSchemes(
                            JwtBearerDefaults.AuthenticationScheme,
                            CookieAuthenticationDefaults.AuthenticationScheme);
                    }
                });

                options.AddPolicy("RequireClient", policy =>
                {
                    policy.RequireRole(
                        AlxRoles.Client,
                        AlxRoles.Registered)
                        .RequireAuthenticatedUser();
                });

                options.AddPolicy("RequireChef", policy =>
                {
                    policy.RequireRole(
                        AlxRoles.UserCook,
                        AlxRoles.Administrator)
                        .RequireAuthenticatedUser();
                });

                options.AddPolicy("RequireAdminStaff", policy =>
                {
                    policy.RequireRole(
                        AlxRoles.Administrator,
                        AlxRoles.ItemCategoriesAdmin,
                        AlxRoles.UserCook)
                        .RequireAuthenticatedUser();
                });

                options.AddPolicy("RequireAdmin", policy =>
                {
                    policy.RequireRole(
                        AlxRoles.Administrator,
                        AlxRoles.ItemCategoriesAdmin)
                        .RequireAuthenticatedUser();
                });

                options.AddPolicy("RequireClientOrAdmin", policy =>
                {
                    policy.RequireRole(
                        AlxRoles.Client,
                        AlxRoles.Registered,
                        AlxRoles.UserCook,
                        AlxRoles.Administrator,
                        AlxRoles.ItemCategoriesAdmin)
                        .RequireAuthenticatedUser();
                });

                options.AddPolicy("RequireCourier", policy =>
                {
                    policy.RequireRole(AlxRoles.Courier)
                        .RequireAuthenticatedUser();
                });

                // Permission-based policies (new)
                AddPermissionPolicy(options, AlxPolicies.CanViewDishes, AlxPermission.ViewDishes);
                AddPermissionPolicy(options, AlxPolicies.CanViewMenus, AlxPermission.ViewMenus);
                AddPermissionPolicy(options, AlxPolicies.CanRequestChef, AlxPermission.RequestChef);
                AddPermissionPolicy(options, AlxPolicies.CanManageOwnMenus, AlxPermission.ManageOwnMenus);
                AddPermissionPolicy(options, AlxPolicies.CanManageOwnProfile, AlxPermission.ManageOwnProfile);
                AddPermissionPolicy(options, AlxPolicies.CanManageChefClients, AlxPermission.ManageChefClients);
                AddPermissionPolicy(options, AlxPolicies.CanManageChefMenus, AlxPermission.ManageChefMenus);
                AddPermissionPolicy(options, AlxPolicies.CanManageChefDishes, AlxPermission.ManageChefDishes);
                AddPermissionPolicy(options, AlxPolicies.CanViewSharedDishes, AlxPermission.ViewSharedDishes);
                AddPermissionPolicy(options, AlxPolicies.CanUseAiForDishes, AlxPermission.UseAiForDishes);
                AddPermissionPolicy(options, AlxPolicies.CanManageChefAssets, AlxPermission.ManageChefAssets);
                AddPermissionPolicy(options, AlxPolicies.CanManageShopping, AlxPermission.ManageShopping);
                AddPermissionPolicy(options, AlxPolicies.CanManageDashboards, AlxPermission.ManageDashboards);
                AddPermissionPolicy(options, AlxPolicies.CanAdminCatalog, AlxPermission.AdminCatalog);
                AddPermissionPolicy(options, AlxPolicies.CanAdminSystem, AlxPermission.AdminSystem);
                AddPermissionPolicy(options, AlxPolicies.CanDeleteUsers, AlxPermission.DeleteUsers);
            });
        }

        private static void AddPermissionPolicy(AuthorizationOptions options, string policyName, AlxPermission required)
        {
            options.AddPolicy(policyName, policy =>
            {
                policy.RequireAssertion(ctx =>
                {
                    var httpContext = ctx.Resource as HttpContext;

                    // MVC filter context fallback
                    if (httpContext == null && ctx.Resource is AuthorizationFilterContext filterContext)
                    {
                        httpContext = filterContext.HttpContext;
                    }

                    var svc = httpContext?.RequestServices.GetService(typeof(AlxPermissionService)) as AlxPermissionService;
                    return svc != null && svc.PrincipalHas(ctx.User, required);
                });
            });
        }
    }
}