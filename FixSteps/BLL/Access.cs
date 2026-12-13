using System;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public static class Access
    {
        public static void Require(UserSession user, params string[] roles)
        {
            if (user == null || Array.IndexOf(roles,user.Role)<0)
                throw new UnauthorizedAccessException("Your role cannot perform this action.");
        }
    }
}
