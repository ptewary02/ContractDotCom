using ContractDotCom.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ContractDotCom.DataAccess
{
    /// <summary>
    /// Repository implementation for User_Details, backed by Entity Framework Core.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly CETDbContext _context;
        private readonly ILogger<UserRepository>? _logger;

        public UserRepository(CETDbContext context, ILogger<UserRepository>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public string ValidateUser(string uEmailID, string uPass)
        {
            try
            {
                var user = _context.UserDetails
                    .AsNoTracking()
                    .FirstOrDefault(u => u.User_Emaild == uEmailID && u.User_Password == uPass);

                return user?.User_Emaild ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error validating user {Email}", uEmailID);
                return string.Empty;
            }
        }

        public bool RegiserUser(UserDetails userDetailsObject)
        {
            try
            {
                _context.UserDetails.Add(userDetailsObject);
                return _context.SaveChanges() > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogError(ex, "Database error while registering user {Email}", userDetailsObject.User_Emaild);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while registering user {Email}", userDetailsObject.User_Emaild);
                return false;
            }
        }

        public UserDetails? GetUser(string eMailID)
        {
            try
            {
                return _context.UserDetails
                    .AsNoTracking()
                    .FirstOrDefault(u => u.User_Emaild == eMailID);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error retrieving user {Email}", eMailID);
                return null;
            }
        }

        public bool UpdateUser(UserDetails userDetailsObject)
        {
            try
            {
                var existing = _context.UserDetails
                    .FirstOrDefault(u => u.User_ID == userDetailsObject.User_ID);

                if (existing is null)
                {
                    return false;
                }

                existing.User_First_Name = userDetailsObject.User_First_Name;
                existing.User_Last_Name = userDetailsObject.User_Last_Name;
                existing.User_Password = userDetailsObject.User_Password;
                // User_Emaild intentionally left read-only per UI spec.

                return _context.SaveChanges() > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger?.LogError(ex, "Database error while updating user {Email}", userDetailsObject.User_Emaild);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while updating user {Email}", userDetailsObject.User_Emaild);
                return false;
            }
        }
    }
}
