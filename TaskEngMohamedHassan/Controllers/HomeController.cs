using Microsoft.AspNetCore.Mvc;
using TaskEngMohamedHassan.Data;
using TaskEngMohamedHassan.Models;

namespace TaskEngMohamedHassan.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbcontext _myDbcontext;
        public HomeController( MyDbcontext myDbcontext)
        {
            _myDbcontext=myDbcontext;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(User user)
        {
            var check = _myDbcontext.users.FirstOrDefault(u => u.Password==user.Password);
            if(check!=null)
            {
                return RedirectToAction("Details");
            }
            return View(user);
        }
        public IActionResult Details()
        {
            List<Product> products = _myDbcontext.products.ToList();
            return View(products);
        }
        public IActionResult Detail( int Id)
        {
            var producty = _myDbcontext.products.FirstOrDefault(p => p.Id==Id);
            return View(producty);
        }
        [HttpGet]
        public IActionResult Edit( int Id)
        {
            var producty = _myDbcontext.products.FirstOrDefault(p => p.Id==Id);
            return View(producty);  
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {

            if(!ModelState.IsValid)
            {
                return View (product);  
            }
            _myDbcontext.products.Update(product);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Details");
        }
        [HttpGet]
        public IActionResult Delete(int Id)
        {
            var check = _myDbcontext.products.FirstOrDefault(u => u.Id==Id);
            
            return View (check);    
        }
        [HttpPost]  
        public IActionResult Delete(Product product)
        {
            var check = _myDbcontext.products.FirstOrDefault(u => u.Id==product.Id);
             _myDbcontext.Remove(check);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Details");
        }
        [HttpGet]  
        public IActionResult Create()
        {
           return View();
        }
        [HttpPost]  
        public IActionResult Create(Product product)
        {
            _myDbcontext.Add(product);
            _myDbcontext.SaveChanges();
           return RedirectToAction("Details");
        }
       

    }
}
