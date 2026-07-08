using ContractDotCom.DataAccess.Entities;

namespace ContractDotCom.DataAccess
{
    public interface IUserRepository
    {
        /// <summary>Validates user login. Returns the user's email on success, empty string on failure.</summary>
        string ValidateUser(string uEmailID, string uPass);

        /// <summary>Adds user details in table.</summary>
        bool RegiserUser(UserDetails userDetailsObject);

        /// <summary>Gets user object for update profile.</summary>
        UserDetails? GetUser(string eMailID);

        /// <summary>Updates the user details according to parameter.</summary>
        bool UpdateUser(UserDetails userDetailsObject);
    }
}
