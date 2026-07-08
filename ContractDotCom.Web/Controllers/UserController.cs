using ContractDotCom.DataAccess;
using ContractDotCom.DataAccess.Entities;
using ContractDotCom.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractDotCom.Web.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserRepository userRepository, ILogger<UserController> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        // GET: /User/RegisterUser
        // To create new user details.
        [HttpGet]
        public IActionResult RegisterUser()
        {
            return View(new UserDetailsViewModel());
        }

        // POST: /User/RegisterUser
        // To get user details from page and insert into database using data access layer.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterUser(UserDetailsViewModel ud)
        {
            if (!ModelState.IsValid)
            {
                return View(ud);
            }

            try
            {
                var entity = new UserDetails
                {
                    User_First_Name = ud.User_First_Name,
                    User_Last_Name = ud.User_Last_Name,
                    User_Emaild = ud.User_Emaild,
                    User_Password = ud.User_Password
                };

                var success = _userRepository.RegiserUser(entity);

                if (!success)
                {
                    ModelState.AddModelError(string.Empty, "Unable to register user. The username may already be taken.");
                    return View(ud);
                }

                TempData["Message"] = "Registration successful. Please log in.";
                return RedirectToAction(nameof(AuthenticateUser));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user {Email}", ud.User_Emaild);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View(ud);
            }
        }

        // GET: /User/AuthenticateUser
        // To display login page.
        [HttpGet]
        public IActionResult AuthenticateUser()
        {
            return View(new LoginViewModel());
        }

        // POST: /User/AuthenticateUser
        // To validate user using data access layer.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AuthenticateUser(string uEmail, string uPass)
        {
            if (string.IsNullOrWhiteSpace(uEmail) || string.IsNullOrWhiteSpace(uPass))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return View(new LoginViewModel { UEmail = uEmail });
            }

            try
            {
                var validatedEmail = _userRepository.ValidateUser(uEmail, uPass);

                if (string.IsNullOrEmpty(validatedEmail))
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    return View(new LoginViewModel { UEmail = uEmail });
                }

                HttpContext.Session.SetString("UserEmail", validatedEmail);

                // After successful login it should redirect to Search list of all employees.
                return RedirectToAction("ListAllEmployee", "CET");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating user {Email}", uEmail);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View(new LoginViewModel { UEmail = uEmail });
            }
        }

        // GET: /User/UpdateProfile
        // Display user details to update the data.
        [HttpGet]
        public IActionResult UpdateProfile()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(AuthenticateUser));
            }

            var user = _userRepository.GetUser(email);
            if (user is null)
            {
                return RedirectToAction(nameof(AuthenticateUser));
            }

            var vm = new UserDetailsViewModel
            {
                User_ID = user.User_ID,
                User_First_Name = user.User_First_Name,
                User_Last_Name = user.User_Last_Name,
                User_Emaild = user.User_Emaild,
                User_Password = user.User_Password
            };

            return View(vm);
        }

        // POST: /User/UpdateProfileConfirm
        // Update user details to the table using data access layer.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfileConfirm(UserDetailsViewModel ud)
        {
            // Email ID is read-only on this screen; force it back to the session value.
            var sessionEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(sessionEmail))
            {
                return RedirectToAction(nameof(AuthenticateUser));
            }
            ud.User_Emaild = sessionEmail;

            if (!ModelState.IsValid)
            {
                return View("UpdateProfile", ud);
            }

            try
            {
                var entity = new UserDetails
                {
                    User_ID = ud.User_ID,
                    User_First_Name = ud.User_First_Name,
                    User_Last_Name = ud.User_Last_Name,
                    User_Emaild = ud.User_Emaild,
                    User_Password = ud.User_Password
                };

                var success = _userRepository.UpdateUser(entity);
                if (!success)
                {
                    ModelState.AddModelError(string.Empty, "Unable to update profile.");
                    return View("UpdateProfile", ud);
                }

                TempData["Message"] = "Profile updated successfully.";
                return RedirectToAction(nameof(UpdateProfile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for {Email}", sessionEmail);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again.");
                return View("UpdateProfile", ud);
            }
        }

        // GET: /User/Logout
        // Link on menu bar; redirects to authenticate user after clearing the session.
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(AuthenticateUser));
        }
    }
}
