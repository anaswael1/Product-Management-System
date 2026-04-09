using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models;
using ProductManagmentSystem.Models.Repositories;
using ProductManagmentSystem.Models.ViewModels;

namespace ProductManagmentSystem.Controllers
{
    public class UserController : Controller
    {
        IUserRepository _userRepository;
        IAccountRepository _accountRepository;
        public UserController(IUserRepository userRepository, IAccountRepository accountRepository)
        {
            _userRepository = userRepository;
            _accountRepository = accountRepository;
        }
        public IActionResult Index(int id)
        {
            var user = _userRepository.GetUserById(id);
            var accountData = _accountRepository.GetAccountByID(id);

            TempData["UserName"] = accountData?.UserName;
            TempData["Password"] = accountData?.Password;


            return View("User", user);
        }

        public IActionResult EditProfile(int id)
        {
            var user = _userRepository.GetUserById(id);

            return user is Customer ? View("EditCustomerProfile", user) : View("EditAdminProfile", user);
        }

        public IActionResult SaveProfile(Customer updatedUser)
        {
            User user;
            if (updatedUser?.PhoneNumber is null)
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("Email", "Invalid Email Address");
                    RedirectToAction("EditProfile", updatedUser?.Id);
                }
                user = new Admin
                {
                    Id = updatedUser.Id,
                    Name = updatedUser.Name,
                    Email = updatedUser.Email,
                };
            }
            else
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("Email", "Invalid Email Address");
                    RedirectToAction("EditProfile", updatedUser.Id);
                }
                user = new Customer
                {
                    Id = updatedUser.Id,
                    Name = updatedUser.Name,
                    Email = updatedUser.Email,
                    PhoneNumber = updatedUser.PhoneNumber,
                    Address = updatedUser.Address,
                    Balance = updatedUser.Balance,
                };
            }
            _userRepository.UpdateUser(user);
            
            return RedirectToAction("Index", new { id = user.Id });
        }

        public IActionResult EditPassword(int id)
        {
            TempData.Keep("UserName");
            TempData.Keep("Password");
            return View("ChangePasswordView", new EditPasswordViewModel { Id = id });
        }
        public IActionResult SavePassword(EditPasswordViewModel accountData)
        {
            if (accountData.OldPassword != TempData.Peek("Password")?.ToString())
            {
                ModelState.AddModelError("OldPassword", "Password Not Correct");
                return View("ChangePasswordView", accountData);
            }
            _accountRepository.ChangePassword(accountData.Id, accountData.NewPassword);
            return RedirectToAction("Index", new { id = accountData.Id });
        }
    }
}
