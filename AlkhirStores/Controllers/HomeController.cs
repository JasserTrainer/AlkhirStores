using AlkhirStores.DTO;
using AlkhirStores.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AlkhirStores.Controllers
{
    public class HomeController : Controller
    {

        private readonly AlkhairStoresContext _context;
        private readonly IWebHostEnvironment  _webHostEnvironment;
        public HomeController(AlkhairStoresContext context,
            IWebHostEnvironment webHostEnvironment)
        {
           _context = context;
           _webHostEnvironment = webHostEnvironment;
        }

        #region Pages
        public IActionResult Index()
        {
            var categorty = _context.ItemCategory.ToList();
            return View(categorty);
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }


        public IActionResult Register()
        {
            return View(_context.UserType.Where(x=>x.UserTypeId!=2).ToList());
        }

       

        public IActionResult Products(int? categoryId)
        {

           
           
            
            if (categoryId != null)
            {
                var product = _context.Items.ToList();
                
                var categories = _context.ItemCategory.Where(x => x.ItemCategoryId == categoryId).ToList();
                ViewBag.categorty = categories;
                var productsJoin = from c in categories
                                   join
                                 p in product on c.ItemCategoryId equals p.ItemCategoryId
                                 select new ProductDTO
                                 {
                                     ItemId = p.ItemId,
                                     Name = p.Name,
                                     Price = (double)p.Price,
                                     Quantity = (int)p.Quantity,
                                     Description = p.Description,
                                     ItemCategoryId = (int)p.ItemCategoryId,
                                     ItemCategoryName = c.Name,
                                     ImagePath = p.ImagePath
                                 };
                return View(productsJoin);
            }
            else
            {
                var product = _context.Items.ToList();
                var itemCategories = _context.ItemCategory.ToList();
                ViewBag.categorty = itemCategories;
                var productsJoin = from c in itemCategories
                                   join
                                   p in product on c.ItemCategoryId equals p.ItemCategoryId
                                   select new ProductDTO
                                   {
                                       ItemId = p.ItemId,
                                       Name = p.Name,
                                       Price = p.Price,
                                       Quantity = p.Quantity,
                                       Description = p.Description,
                                       ItemCategoryId = p.ItemCategoryId,
                                       ItemCategoryName = c.Name,
                                       ImagePath = p.ImagePath
                                   };
                return View(productsJoin);
            }

        }
        #endregion


        #region Actions
        [HttpPost]
        public IActionResult Search(int? categoryId, string name)
        {
            var categorty = _context.ItemCategory.ToList();
            var product = _context.Items.ToList();
            ViewBag.categorty = categorty;
            if (categoryId != null)
            {
                categorty = _context.ItemCategory.Where(x => x.ItemCategoryId == categoryId).ToList();
            }
            if (name != null)
            {
                product = _context.Items.Where(x => x.Name.Contains(name)).ToList();
            }
            var productsJoin = from c in categorty
                               join
                               p in product on c.ItemCategoryId equals p.ItemCategoryId
                               select new ProductDTO
                               {
                                   ItemId = p.ItemId,
                                   Name = p.Name,
                                   Price = p.Price,
                                   Quantity = p.Quantity,
                                   Description = p.Description,
                                   ItemCategoryId = p.ItemCategoryId,
                                   ItemCategoryName = c.Name,
                                   ImagePath = p.ImagePath
                               };
            productsJoin = productsJoin == null ? new List<ProductDTO>() : productsJoin;
            return View("Products", productsJoin);
        }

        [HttpPost]
        public IActionResult Login(string email,string password)
        {
            var user = _context.User.Where(x => x.Email == email && x.Password == password).SingleOrDefault();
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetInt32("UserTypeId", (int)user.UserTypeId);
                if (user.UserTypeId != null)
                {
                    if (user.UserTypeId == 1)
                    {
                        var cart = _context.Cart
                            .Where(x => x.UserId == user.UserId && x.IsActive == true).SingleOrDefault();
                        if (cart == null)
                        {
                            Cart cart1 = new Cart();
                            cart1.IsActive = true;
                            cart1.UserId = user.UserId;
                            _context.Add(cart1);
                            _context.SaveChanges();
                        }
                        HttpContext.Session.SetInt32("CartId", _context.Cart
                            .Where(x => x.UserId == user.UserId && x.IsActive == true).SingleOrDefault().CartId);
                        return RedirectToAction("Index", "User");
                    }else if(user.UserTypeId == 3)
                    {
						return RedirectToAction("Index", "Giver");
					}
                    else
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                }
            }
            return View(_context.UserType.ToList());
        }

        [HttpPost]
        public IActionResult Register(string email, string password, int userTypeId,string phone
            ,string firstname,string lastname,string nationalId, int numberofMember,double salary)
        {
            User user = new User();
            user.Email = email;
            user.Password = password;
            user.UserTypeId = userTypeId;
            user.PhoneNumber = phone;
            user.FirstName = firstname;
            user.LastName = lastname;
            user.NationalId = nationalId;
            user.Salary = salary;
            user.NumberOfFamilyMembers = numberofMember;
            _context.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        
        
        #endregion

    }
}
