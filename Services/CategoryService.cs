using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.ViewModels;

namespace Ecommerce.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;
        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        // Add a new category
        public bool Add(CategoryViewModel model)
        {
            try
            {
                Category category = new Category()
                {
                   CategoryName = model.CategoryName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    CreatedAt = model.CreatedAt
                };
                _context.Categories.Add(category);
                _context.SaveChanges();
                return true;
            }

            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return false;
            }
        }

        // Get a category by ID
        public CategoryViewModel GetCategory(int CategoryId)
        {
            try
            {
                Category category = _context.Categories.Where(c => c.CategoryId == CategoryId).FirstOrDefault();
                CategoryViewModel model = new()
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Description = category.Description,
                    IsActive = category.IsActive,
                    CreatedAt = category.CreatedAt
                };
                return model;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return null!;
            }
        }

        //Get all categories

        public List<CategoryViewModel> GetCategories()
        {
            try
            {
                List<Category> categories = _context.Categories.ToList();
                List<CategoryViewModel> models = categories.Select(c => new CategoryViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                }).ToList();
                return models;
            }
            catch (Exception ex)
            {
                List<CategoryViewModel> emptyModel = new List<CategoryViewModel>();
                return emptyModel;

            }
        }

        public bool Edit (CategoryViewModel model, int CategoryId)
        {
            try
            {
                Category category = _context.Categories.Where(c => c.CategoryId == CategoryId).FirstOrDefault();
                CategoryViewModel model2 = new()
                {
                    CategoryId = model.CategoryId,
                    CategoryName = model.CategoryName,
                    Description = model.Description,
                    IsActive = model.IsActive,
                    CreatedAt = model.CreatedAt
                };
                _context.Update(category);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return false;
            }
        }
 

    }
}
