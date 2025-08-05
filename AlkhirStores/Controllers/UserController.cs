using AlkhirStores.DTO;
using AlkhirStores.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AlkhirStores.Controllers
{
    public class UserController : Controller
    {
        private readonly AlkhairStoresContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public UserController(AlkhairStoresContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        #region Pages
        public IActionResult Index()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var categorty = _context.ItemCategory.ToList();
                return View(categorty);
            }
            return RedirectToAction("Index","Home");
        }

        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult Products(int? categoryId)
        {
            var categorty = _context.ItemCategory.ToList();
            var product = _context.Items.ToList();
            ViewBag.categorty = categorty;
            if (categoryId != null)
            {
                categorty = _context.ItemCategory.Where(x => x.ItemCategoryId == categoryId).ToList();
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
            return View(productsJoin);
        }
        public IActionResult PreviousOrder()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var carts = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == false).ToList();
                var sailing = _context.Order.ToList();

                var myRecentOrder = from c in customer
                                    join
                                    cat in carts on c.UserId equals cat.UserId
                                    join s in sailing on cat.CartId equals s.CartId
                                    select new OrderDetails
                                    {
                                        User = c,
                                        Cart = cat,
                                        Order = s
                                    };

                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult OrderDetails(int cartId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var ProCus = _context.Cart.Where(cart => cart.CartId == cartId && cart.IsActive == false).ToList();
                var product = _context.CartItem.Where(item => item.CartId == cartId).ToList();
                var category = _context.Items.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.ItemId equals ct.ItemId

                                select new CartItems
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Cart()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var customer = _context.User.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var ProCus = _context.Cart.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == true).ToList();
                var product = _context.CartItem.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                var category = _context.Items.ToList();

                var innerJoin = from c in customer
                                join pc in ProCus
                                on c.UserId equals pc.UserId
                                join p in product
                                on pc.CartId equals p.CartId
                                join ct in category
                                on p.ItemId equals ct.ItemId

                                select new CartItems
                                {
                                    users = c,
                                    cart = pc,
                                    items = p,
                                    Products = ct
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult CheckoutOrder()
        {
            return View();
        }
        #endregion

        #region Actions
        [HttpPost]
        public IActionResult UpdateInfo(int id, string firstname, string lastname,int numberofFM, string Phone)
        {
            var user = _context.User.Where(x => x.UserId == id).First();
            if (user != null)
            {
                user.FirstName = firstname;
                user.LastName = lastname;
                user.PhoneNumber = Phone;
                user.NumberOfFamilyMembers = numberofFM;
                _context.Update(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Search(int? categoryId, string name, double price)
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
            if (price != 0)
            {
                product = _context.Items.Where(x => x.Price >= price).ToList();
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
            return View("Products", productsJoin);
        }
        public IActionResult AddToMyCart(int productId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var checkIfAlreadyPickThisItem = _context.CartItem.Where(item =>
                     item.CartId == HttpContext.Session.GetInt32("CartId") && item.CartItemId == productId).FirstOrDefault();

                var product = _context.Items.Where(i => i.ItemId == productId).SingleOrDefault();
                if (product != null)
                {
                    if (checkIfAlreadyPickThisItem == null)
                    {
                        if (product.Quantity >= 1)
                        {
                            CartItem cartItemNew = new CartItem();
                            cartItemNew.CartId = HttpContext.Session.GetInt32("CartId");
                            cartItemNew.ItemId = productId;
                            cartItemNew.Quantity = 1;
                            cartItemNew.NetAmount = product.Price;
                            _context.Add(cartItemNew);
                            _context.SaveChanges();

                            product.Quantity -= 1;
                            _context.Items.Update(product);
                            _context.SaveChanges();
                        }

                    }
                    else
                    {
                        if (product.Quantity >= 1)
                        {
                            checkIfAlreadyPickThisItem.Quantity = ++checkIfAlreadyPickThisItem.Quantity;
                            checkIfAlreadyPickThisItem.NetAmount += product.Price;
                            _context.Update(checkIfAlreadyPickThisItem);
                            _context.SaveChanges();
                            product.Quantity -= 1;
                            _context.Items.Update(product);
                            _context.SaveChanges();
                        }
                    }
                }

                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }

        }
        public IActionResult RemoveFromMyCart(int productId)
        {

            var bouns = _context.CartItem.Where(x => x.ItemId == productId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
            if (bouns != null)
            {
                if (bouns.Quantity == 1)
                {
                    _context.Remove(bouns);
                    _context.SaveChanges();
                }
                else
                {
                    bouns.NetAmount -= (bouns.NetAmount / bouns.Quantity);
                    bouns.Quantity = --bouns.Quantity;
                    _context.Update(bouns);
                    _context.SaveChanges();
                }

            }

            _context.SaveChanges();
            return RedirectToAction("Cart", "User");
        }
        public IActionResult DeleteCartItem(int cartItemId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                var bouns = _context.CartItem.Where(x => x.CartItemId == cartItemId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                if (bouns != null)
                {
                    _context.Remove(bouns);
                    _context.SaveChanges();
                }

                _context.SaveChanges();
                return RedirectToAction("Cart", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }


        }
        [HttpPost]
        public IActionResult CheckoutOrder(string title, string note)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 1)
            {
                Order order = new Order();
                order.Title = title;
                order.Notes = note;
                order.TotalPrice = _context.CartItem.Where(cart => cart.CartId == HttpContext.Session.GetInt32("CartId"))
                    .Sum(n=>n.NetAmount);
                order.IsCompleted = false;
                order.CartId = HttpContext.Session.GetInt32("CartId");
                order.SubmitedDate = System.DateTime.Now;
                var carts = _context.Cart.Where(cart => cart.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                carts.IsActive = false;
                _context.Update(carts);
                _context.Add(order);
                _context.SaveChanges();

                return RedirectToAction("Index", "User");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
        #endregion
    }
}
