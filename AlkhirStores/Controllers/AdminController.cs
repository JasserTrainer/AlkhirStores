using AlkhirStores.DTO;
using AlkhirStores.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AlkhirStores.Controllers
{
    public class AdminController : Controller
    {
        private readonly AlkhairStoresContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AdminController(AlkhairStoresContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        #region Pages
        public IActionResult Users()
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                return View(_context.User.Where(x => x.UserTypeId != 2).ToList());
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
        public IActionResult Logout()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                HttpContext.Session.Remove("UserId");
                HttpContext.Session.Remove("UserTypeId");
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return RedirectToAction("Login", "Home");
            };

        }
        public IActionResult Orders()
        {
            //return View();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
            {
                var customer = _context.User.ToList();
                var carts = _context.Cart.Where(cart => cart.IsActive == false).ToList();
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

        public IActionResult OrderDetails(int orderId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            int userTypeId = (int)HttpContext.Session.GetInt32("UserTypeId");
            if (userId != 0 && userTypeId == 2)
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

        #region Category
        public async Task<IActionResult> ManageCategory()
        {
            await _context.SaveChangesAsync();
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index","Home");
            }
            return View(_context.ItemCategory.ToList());

        }
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, IFormFile image)
        {
            if (image == null)
            {
                return RedirectToAction("ManageCategory");
            }
            else
            {
                string? urname = HttpContext.Session.GetString("UserId");
                if (urname == null)
                {
                    return RedirectToAction("Index");
                }
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    ItemCategory category = new ItemCategory();
                    category.Name = name;
                    category.ImagePath = "data:image / png; base64," + s;
                    await _context.AddAsync(category);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("ManageCategory");
                }
            }

        }
        public async Task<IActionResult> UpdateCategory(int Id)
        {
            await _context.SaveChangesAsync();
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var category = _context.ItemCategory.FirstOrDefault(x => x.ItemCategoryId == Id);
            if (category == null)
            {
                return RedirectToAction("ManageCategory");
            }
            else
            {
                return View(category);
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(int Id, string name , IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                var category = _context.ItemCategory.FirstOrDefault(x => x.ItemCategoryId == Id);
                if (category != null)
                {
                    if (image == null)
                    {
                        category.Name = name;
                        _context.Update(category);
                        await _context.SaveChangesAsync();
                        return RedirectToAction("ManageCategory");
                    }
                    else
                    {
                        string s = "";
                        using (var ms = new MemoryStream())
                        {
                            await image.CopyToAsync(ms);
                            var fileBytes = ms.ToArray();
                            s = Convert.ToBase64String(fileBytes);
                            category.Name = name;
                            category.ImagePath = "data:image / png; base64," + s;
                            _context.Update(category);
                            await _context.SaveChangesAsync();
                            return RedirectToAction("ManageCategory");
                        }

                    }
                }
            }
            return RedirectToAction("ManageCategory");
        }
        
        #endregion


        #region Items
        public async Task<IActionResult> Index()
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            return View(_context.Items.ToList());

        }
        public IActionResult CreateProduct()
        {
            return View(_context.ItemCategory.ToList());  
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(string name, string desc, int categortyId, double temp, IFormFile image)
        {
            if (image == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                string? urname = HttpContext.Session.GetString("UserId");
                if (urname == null)
                {
                    return RedirectToAction("Index");
                }
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    Items product = new Items();
                    product.Name = name;
                    product.Description = desc;
                    product.ImagePath = "data:image / png; base64," + s;
                    product.ItemCategoryId = categortyId;
                    product.Price = temp;
                    await _context.AddAsync(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
            }

        }
        public async Task<IActionResult> UpdateProduct(int Id)
        {
            await _context.SaveChangesAsync();
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var product = _context.Items.FirstOrDefault(x => x.ItemId == Id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View(product);
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(int Id, string name, string desc, double price, IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                var product = _context.Items.FirstOrDefault(x => x.ItemId == Id);
                if (product != null)
                {
                    if (image == null)
                    {
                        product.Name = name;
                        product.Description = desc;
                        product.Price = price;
                        _context.Update(product);
                        await _context.SaveChangesAsync();
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        string s = "";
                        using (var ms = new MemoryStream())
                        {
                            await image.CopyToAsync(ms);
                            var fileBytes = ms.ToArray();
                            s = Convert.ToBase64String(fileBytes);
                            product.Name = name;
                            product.Description = desc;
                            product.Price = price;
                            product.ImagePath = "data:image / png; base64," + s;
                            _context.Update(product);
                            await _context.SaveChangesAsync();
                            return RedirectToAction("Index");
                        }

                    }
                }
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var product = _context.Items.FirstOrDefault(x => x.ItemId == Id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                _context.Items.Remove(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

        }
        #endregion

    }
}
