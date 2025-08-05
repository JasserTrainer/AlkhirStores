using AlkhirStores.DTO;
using AlkhirStores.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace AlkhirStores.Controllers
{
    public class GiverController : Controller
    {
        private readonly AlkhairStoresContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public GiverController(AlkhairStoresContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }


        #region Pages
        public IActionResult Index()
        {
            //int userId = (int)HttpContext.Session.GetInt32("UserId");
            //int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            //if (userId != 0 && userTypeId == 3)
            //{
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
                var sailing = _context.Order.Where(x=>x.IsCompleted==false).ToList();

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
            //}
            //else
            //{
            //    return RedirectToAction("Login", "Home");
            //}
        }
        public IActionResult AboutMe()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 3)
            {
                var user = _context.User.SingleOrDefault(x => x.UserId == userId);
                return View(user);
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult MyHistory()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 3)
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false ).ToList();
                var sailing = _context.Order.Where(order => order.ProviderUserId == userId).ToList();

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
        public IActionResult OrderDetails(int orderId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 3)
            {
                
                var sailing = _context.Order.FirstOrDefault(o=>o.OrderId== orderId);
                if(sailing != null)
                {
                    var customer = _context.User.ToList();
                    var ProCus = _context.Cart.Where(cart => cart.CartId == sailing.CartId && cart.IsActive == false).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == sailing.CartId).ToList();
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
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public IActionResult OrderDetailsView(int orderId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 3)
            {

                var sailing = _context.Order.FirstOrDefault(o => o.OrderId == orderId);
                if (sailing != null)
                {
                    var customer = _context.User.ToList();
                    var ProCus = _context.Cart.Where(cart => cart.CartId == sailing.CartId && cart.IsActive == false).ToList();
                    var product = _context.CartItem.Where(item => item.CartId == sailing.CartId).ToList();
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
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        #endregion

        #region Actions 
        [HttpPost]
        public IActionResult UpdateInfo(int id, string firstname, string lastname, string Phone)
        {
            var user = _context.User.Where(x => x.UserId == id).First();
            if (user != null)
            {
                user.FirstName = firstname;
                user.LastName = lastname;
                user.PhoneNumber = Phone;
                _context.Update(user);
                _context.SaveChanges();
            }
            return RedirectToAction("AboutMe");
        }
        
        [HttpPost]
        public IActionResult OrderGiving(int orderId, float amount, string visa, string cvv, DateTime date, int flag = 1)
        {
            var order = _context.Order.FirstOrDefault(x => x.OrderId == orderId);
            if(order != null)
            {
                if (flag == 1)
                {
                    var payment = _context.Payment.Where(x => x.Visa == visa && x.Cvv == cvv 
                    && x.Expire == date && x.Balance>=amount)
                .SingleOrDefault();
                    if (payment != null)
                    {
                        payment.Balance -= amount;
                        _context.Update(amount);
                        _context.SaveChanges();
                        order.PymentMethod = "VISA";
                        order.PaymentDate = DateTime.Now;
                        order.IsCompleted = true;
                        _context.Update(order);
                        _context.SaveChanges();
                    }
                }
                else
                {
                    order.IsCompleted = false;
                    _context.Update(order);
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("MyHistory");
        }
       
        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
        #endregion

        //[HttpPost]
        //public IActionResult Donate(float amount, string visa, string cvv, DateTime date)
        //{
        //    var payment = _context.Payment.Where(x => x.Visa == visa && x.Cvv == cvv && x.Expire == date)
        //        .SingleOrDefault();
        //    if (payment != null)
        //    {

        //        Donations donations = new Donations();
        //        donations.Amount = amount;
        //        _context.Add(donations);
        //    }
        //    return RedirectToAction("Index");
        //}

    }
}
