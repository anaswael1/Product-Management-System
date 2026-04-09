using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models;
using ProductManagmentSystem.Models.Repositories;
using ProductManagmentSystem.Models.ViewModels;

namespace ProductManagmentSystem.Controllers
{
    public class AccountController : Controller
    {
        IAccountRepository _accountRepository;
        IUserRepository _userRepository;
        public AccountController(IAccountRepository accountRepository, IUserRepository userRepository)
        {
            _accountRepository = accountRepository;
            _userRepository = userRepository;
        }
        
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }
        public IActionResult CheckLogin(Account account)
        {
            var userAccount = _accountRepository.GetAccountByUserName(account.UserName);
            if (userAccount is null)
            {
                ModelState.AddModelError("UserName", "Invalid UserName");
                return View("Login", account);
            }
            if (userAccount.Password != account.Password)
            {
                ModelState.AddModelError("Password", "Invalid Password");
                return View("Login", account);
            }

             TempData["UserId"] = userAccount.UserId;
             return RedirectToAction("Index", "Product", new { id = userAccount.UserId });
        }
        public IActionResult Register()
        {
            return View("Register");
        }
        public JsonResult CheckConfirmPassword(string ConfirmPassword, string NewPassword)
        {
            if (ConfirmPassword == NewPassword)
            {
                return Json(true);
            }
            return Json(false);
        }
        
        [HttpPost]
        public IActionResult AddNewCustomer(RegisterModel customerData)
        {
            if (!ModelState.IsValid)
                return View("Register", customerData);

            User newCustomer = new Customer()
            {
                Name = customerData.Name,
                Email = customerData.Email,
                PhoneNumber = customerData.PhoneNumber,
                Address = customerData.Address,
                Balance = 5000
            };

            //UserRepository userService = new UserRepository();
            _userRepository.AddUser(newCustomer, customerData.UserName, customerData.Password);

            return RedirectToAction("Index");
        }
    }
}
