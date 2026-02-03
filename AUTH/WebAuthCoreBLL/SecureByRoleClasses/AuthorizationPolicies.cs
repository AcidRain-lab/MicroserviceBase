using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using AlexSecurity;

namespace WebAuthCoreBLL.SecureByRoleClasses
{
    public static class AuthorizationPolicies
    {
        public static void ConfigureAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("RequireGuest", policy =>
                    policy.RequireAssertion(_ => true));

                options.AddPolicy("RequireRegisteredUser", policy =>
                    policy.RequireAuthenticatedUser());

                options.AddPolicy("RequireClient", policy =>
                    policy.RequireRole(AlxRoles.UserClient, AlxRoles.Registered));

                options.AddPolicy("RequireChef", policy =>
                    policy.RequireRole(AlxRoles.UserCook, AlxRoles.Administrator));

                options.AddPolicy("RequireAdminStaff", policy =>
                    policy.RequireRole(
                        AlxRoles.UserCook,
                        AlxRoles.ItemCategoriesAdmin,
                        AlxRoles.Administrator));

                options.AddPolicy("RequireAdmin", policy =>
                    policy.RequireRole(
                        AlxRoles.Administrator,
                        AlxRoles.ItemCategoriesAdmin));

                options.AddPolicy("RequireClientOrAdmin", policy =>
                    policy.RequireRole(
                        AlxRoles.UserClient,
                        AlxRoles.Registered,
                        AlxRoles.UserCook,
                        AlxRoles.Administrator,
                        AlxRoles.ItemCategoriesAdmin));

                options.AddPolicy("RequireCourier", policy =>
                    policy.RequireRole(AlxRoles.Courier));
            });
        }
    }
}
