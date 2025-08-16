using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace api.Extensions
{
    public static class ClaimsExtensions
    {
        public static string GetUsername(this ClaimsPrincipal user)
        {
            // Try the UniqueName claim first (this is what we set in JWT)
            var claim = user.Claims.SingleOrDefault(x => x.Type.Equals(JwtRegisteredClaimNames.UniqueName));
            if (claim != null)
                return claim.Value;

            // Fallback to the standard name claim
            claim = user.Claims.SingleOrDefault(x => x.Type.Equals(ClaimTypes.Name));
            if (claim != null)
                return claim.Value;

            // Final fallback to the Name property
            return user.Identity?.Name ?? string.Empty;
        }
    }
}