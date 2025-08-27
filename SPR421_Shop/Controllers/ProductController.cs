using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;

namespace SPR421_Shop.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            IEnumerable<Product> products = _context.Products
               .Include(e => e.Category);
            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product model)
        {
            var res = _context.Products
                .Any(c => c.Name.ToLower() == model.Name.ToLower());
            if (res)
            {
                return RedirectToAction("Index");
            }
            var res2 = _context.Products
                .Any(c => c.Category.Name.ToLower() == model.Category.Name.ToLower());

            if (res2)
            {
                var categotia = _context.Categories.FirstOrDefault(e => e.Name.ToLower() == model.Category.Name.ToLower());
                model.Category = categotia;
                model.CategoryId = categotia.Id;
                _context.Products.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                _context.Categories.Add(model.Category);
                _context.SaveChanges();
                var categotia = _context.Categories.FirstOrDefault(e => e.Name.ToLower() == model.Category.Name.ToLower());
                model.Category = categotia;
                model.CategoryId = categotia.Id;
                _context.Products.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }

        }

        public IActionResult Update(int id)
        {
            var model = _context.Products.Find(id);
            var model2 = _context.Products.Include(e => e.Category);
            var model3 = model2.OrderBy(w => w.Id).LastOrDefault(e => e.Id == model.Id);

            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model3);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Update(Product model)
        {

            var items = _context.Products.Include(e => e.Category).OrderBy(w => w.Id).FirstOrDefault(e => e.Id == model.Id);

            if (items.Category.Name.ToLower() == model.Category.Name.ToLower())
            {

            }
            else
            {
                if (_context.Categories.Any(e => e.Name.ToLower() == model.Category.Name.ToLower()))
                {
                    var itrue = (_context.Categories.FirstOrDefault(e => e.Name.ToLower() == model.Category.Name.ToLower()));
                    model.CategoryId = itrue.Id;
                    model.Category.Id = itrue.Id;
                    _context.Entry(items).State = EntityState.Detached;
                    _context.Entry(model).State = EntityState.Modified;

                    _context.Products.Update(model);

                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }

                else
                {
                    _context.Categories.Add(model.Category);
                    _context.SaveChanges();
                }
            }


            var categoriess = _context.Categories.FirstOrDefault(e => e.Id == model.Category.Id);
            model.CategoryId = categoriess.Id;
            model.Category.Id = categoriess.Id;
            _context.Entry(items).State = EntityState.Detached;
            _context.Entry(model).State = EntityState.Modified;
            _context.Products.Update(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var itemsproduct = _context.Products.Include(e => e.Category).FirstOrDefault(e => e.Id == id);

            _context.Products.Remove(itemsproduct);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // POST
        //[HttpPost]
        //[ValidateAntiForgeryToken] // Захист від CSRF атак
        //public IActionResult Delete(Product model)
        //{
        //}
    }
}