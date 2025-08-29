using AspnetcoreIdentity.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspnetcoreIdentity.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _usermanager;
        private readonly SignInManager<IdentityUser> _signinmanger;
        public AccountController(UserManager<IdentityUser> usermanager, SignInManager<IdentityUser> signinmanager)
        {
            _usermanager = usermanager;
            _signinmanger = signinmanager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {


            return View();
        }

        /// <summary>
        /// Register 
        /// </summary>
        /// <param name="registermodel"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registermodel)
        {
            if(ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = registermodel.Email,
                    Email = registermodel.Email
                };


             var result = await  _usermanager.CreateAsync(user, registermodel.Password);
            
            if(result.Succeeded)
                {
                    await _signinmanger.SignInAsync(user, isPersistent: true);
                    return RedirectToAction("index", "Home");

                }
              foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            
            }


            return View(registermodel);
        }

        /// <summary>
        /// Logout post
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signinmanger.SignOutAsync();

            return RedirectToAction("index", "home");
        }

        /// <summary>
        /// Login Get
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Login Page Post
        /// </summary>
        /// <param name="loginmodel"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginmodel,string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var result = await _signinmanger.PasswordSignInAsync(loginmodel.Email, loginmodel.Password, loginmodel.RememberMe, false);
                if (result.Succeeded)
                {
                    if (string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {

                        return LocalRedirect(returnUrl);
                      

                    }
                    else
                    {
                        return RedirectToAction("index", "home");

                    }

                }
                ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
            }
            return View(loginmodel);
        }
    }
}
