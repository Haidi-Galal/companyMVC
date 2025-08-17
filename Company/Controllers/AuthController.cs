using Company.ViewModels.User;
using Linkdev.Ikea.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Company.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthController(UserManager<ApplicationUser> userManager ,SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult SignUp()
        {
            ViewData["isActive"] = false;

            return View("SignUp");
        }

        [HttpPost]
        public async Task< IActionResult> SignUp(User user)
        {
            ViewData["isActive"] = false;

            if (ModelState.IsValid)
            {
                var email = await userManager.FindByEmailAsync(user.Email??"");
                if(email is null)
                {
                    var applicationUser = new ApplicationUser()
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        IsAgree = user.IsAgree,
                        UserName=user.UserName,
                        PasswordHash=user.Password
                        
                       

                    };
                 var result=  await userManager.CreateAsync(applicationUser, user?.Password??"");

                if(result.Succeeded)
                    {
                        ViewData["isActive"] = true;

                        return View("SignUp");


                    }
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(error.Code, error.Description);
                        ViewData["isActive"] = false;

                        return View("SignUp");

                    }

                }
                ModelState.AddModelError("error", "email already exists");
                return View(user);
               

            }
            ModelState.AddModelError("error", "Invalid data");
            return View(user);


        }

        [HttpGet]
        public IActionResult SignIn()
        {
            ViewData["isActive"] = true;

            return View("SignUp");
        }

        public async Task<IActionResult> SignIn(User user)
        {
            ViewData["isActive"] = true;

            if (user?.SignInModel?.UserEmail is not null && user.SignInModel.UserPassword is not null )
            {
              var returnedUser= await   this.userManager.FindByEmailAsync(user.SignInModel.UserEmail);
            if(returnedUser is not null)
                {
                 var result=  await this.userManager.CheckPasswordAsync(returnedUser, user.SignInModel.UserPassword);
                    if (result)
                    
                    {
                        

                        var resultLogin = await signInManager.PasswordSignInAsync(returnedUser, user.SignInModel.UserPassword, user.SignInModel.RememberMe, false);

                        if (resultLogin.IsLockedOut)
                        {
                           ModelState.AddModelError("", "User is locked out. Please try again later.");
                            return View("SignUp");
                        
                        }
                        //if(resultLogin.IsNotAllowed)
                        //{
                        //    ModelState.AddModelError("", "email is not confirmed yet");

                        //    return View("SignUp");
                        //}
                        if(resultLogin.Succeeded)
                        {

                            return RedirectToAction("Index", "Home");


                        }


                    }
                    ModelState.AddModelError("", "Invalid Data. Please try again.");
                    return View("SignUp");
                }
                ModelState.AddModelError("", "Invalid Data. Please try again.");
                return View("SignUp");

            }
            ModelState.AddModelError("", "Invalid Data. Please try again.......");
            return View("SignUp");

        }


        [HttpGet]
        public new  async Task<IActionResult> SignOut()
        {
           await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");

        }
    
    }
}
