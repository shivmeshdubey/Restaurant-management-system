using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TequilasRestaurant.Data;
using TequilasRestaurant.Models;

namespace TequilasRestaurant.Controllers
{
    
    public class ProductController : Controller
    {
        private readonly Repository<Product> _productRepository;
        private readonly Repository<Category> _categoryRepository;
        private readonly Repository<Ingredient> _ingredientRepository;
        public ProductController(ApplicationDbContext context)
        {
            _productRepository = new Repository<Product>(context);
            _categoryRepository = new Repository<Category>(context);
            _ingredientRepository = new Repository<Ingredient>(context);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _productRepository.GetAllAsync());
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AddEdit(int id)
        {
            ViewBag.Ingredients = await _ingredientRepository.GetAllAsync();
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            if (id == 0)
            {
                ViewBag.Operation = "Add";
                return View(new Product());
            }
            else
            {
                // Fetch the product by id and include related entities
                var product = await _productRepository.GetByIdAsync(id,new QueryOptions<Product> {
                    Includes = "Category,ProductIngredients.Ingredient"
                });
                ViewBag.Operation = "Edit";
                return View(product);

            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddEdit(Product product, int[] ingredientIds, int catId)
        {
            if (ModelState.IsValid)
            {
                if(product.ImageFile != null)
                {
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + product.ImageFile.FileName;
                    string filePath = Path.Combine(uploadFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(fileStream);
                    }
                    product.ImageUrl = uniqueFileName;

                }
                if (product.productId == 0)
                {
                    var categories = await _categoryRepository.GetAllAsync();
                    var ingredients = await _ingredientRepository.GetAllAsync();
                    ViewBag.Categories = categories;
                    ViewBag.Ingredients = ingredients;
                    product.CategoryId = catId;
                    foreach(int id in ingredientIds)
                    {
                        product.ProductIngredients?.Add(new ProductIngredient
                        {
                            IngredientId = id,
                            ProductId = product.productId
                        });
                    }
                    await _productRepository.AddAsync(product);
                    return RedirectToAction("Index","Product");
                }
                else
                {
                    var existingProduct = await _productRepository.GetByIdAsync(product.productId, new QueryOptions<Product>
                    {
                        Includes = "ProductIngredients.Ingredient"
                    });
                    if (existingProduct == null)
                    {
                        ModelState.AddModelError("", "Product not found.");
                        var categories = await _categoryRepository.GetAllAsync();
                        var ingredients = await _ingredientRepository.GetAllAsync();
                        ViewBag.Categories = categories;
                        ViewBag.Ingredients = ingredients;
                        return View(product);
                    }
                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;
                    existingProduct.CategoryId = catId;
                    existingProduct.Stock = product.Stock;

                    product.ProductIngredients.Clear(); ;
                    foreach (int id in ingredientIds)
                    {
                        existingProduct.ProductIngredients.Add(new ProductIngredient
                        {
                            IngredientId = id,
                            ProductId = existingProduct.productId
                        });
                    }
                    try
                    {
                        await _productRepository.UpdateAsync(existingProduct);
                    }
                    catch(Exception ex)
                    {
                        ModelState.AddModelError("", "An error occurred while updating the product: " + ex.Message);
                        var categories = await _categoryRepository.GetAllAsync();
                        var ingredients = await _ingredientRepository.GetAllAsync();
                        ViewBag.Categories = categories;
                        ViewBag.Ingredients = ingredients;
                        return View(product);
                    }
                    
                    return RedirectToAction("Index", "Product");
                }
        }
            return View(product);
        }

        //Delete action
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            try
            {
                await _productRepository.DeleteAsync(id);
                return RedirectToAction("Index", "Product");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the product: " + ex.Message);
                return RedirectToAction("Index", "Product");
            }
        }
    }
}
