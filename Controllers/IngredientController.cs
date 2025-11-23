using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TequilasRestaurant.Data;
using TequilasRestaurant.Models;

namespace TequilasRestaurant.Controllers
{
    [Authorize(Roles = "Admin")]
    public class IngredientController : Controller
    {
        private Repository<Ingredient> ingridient { get; set; }
        public IngredientController(ApplicationDbContext context)
        {
            ingridient = new Repository<Ingredient>(context);
        }
        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await ingridient.GetAllAsync());
        }
        [Authorize]
        public async  Task<IActionResult> Details(int id)
        {
            return View(await ingridient.GetByIdAsync(id, new QueryOptions<Ingredient>() { Includes = "ProductIngredients.Product" }));
        }
        //Ingredient/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,IngredientId")]  Ingredient ingrid)
        {
            if(ingrid == null)
            {
                return View();
            }
            if(ModelState.IsValid)
            {
                 await ingridient.AddAsync(ingrid);
                return RedirectToAction("Index");
            }
            return View(ingrid);
        }
        //Ingredient/Delete
        [Authorize]
        public  async Task<IActionResult>Delete(int id)
        {
            var ingrid = await ingridient.GetByIdAsync(id, new QueryOptions<Ingredient>() { Includes = "ProductIngredients.Product" });
            if (ingrid == null)
            {
                return NotFound();
            }
            return View(ingrid);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Ingredient ingrid)
        { 
            await ingridient.DeleteAsync(ingrid.IngredientId);
            return RedirectToAction("Index");
        }
        //Ingredient/Edit
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await ingridient.GetByIdAsync(id, new QueryOptions<Ingredient>() { Includes = "ProductIngredients.Product" }));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( Ingredient ingrid)
        {
            if (ingrid == null)
            {
                return View();
            }
            if (ModelState.IsValid)
            {
                await ingridient.UpdateAsync(ingrid);
                return RedirectToAction("Index");
            }
            return View(ingrid);
        }
    }
}
