using FixSteps.DAL;
using FixSteps.Helpers;
using FixSteps.Models;

namespace FixSteps.BLL
{
    public sealed class AuthService
    {
        public UserSession Login(string username,string password) { return new AuthRepository().Login(Validator.Required(username,"Username",30),password??""); }
    }
}
