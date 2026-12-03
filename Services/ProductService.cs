using Ecommerce.Data;
using Ecommerce.Models;
using Ecommerce.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Client;

namespace Ecommerce.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add a new product


        public bool Add(ProductViewModel model, string userId)
        {
            // Check that the selected category exists
            bool categoryExists = _context.Categories
                .Any(c => c.CategoryId == model.CategoryId);

            if (!categoryExists)
            {
                throw new Exception(
                    $"Category ID {model.CategoryId} does not exist in the database."
                );
            }

            byte[] imageByte = [];

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                using (var stream = new MemoryStream())
                {
                    model.ImageFile.CopyTo(stream);
                    imageByte = stream.ToArray();
                }
            }

            Product product = new Product
            {
                CategoryId = model.CategoryId,
                ProductName = model.ProductName,
                Description = model.Description,
                Price = model.Price,
                QuantityInStock = model.QuantityInStock,
                ProductImage = imageByte,
                IsAvailable = model.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);

            int result = _context.SaveChanges();

            return result > 0;
        }



        // Get a product by ID
        public ProductViewModel GetProduct(int ProductId)
        {
            try
            {
                Product product = _context.Products.Where(p => p.ProductId == ProductId).FirstOrDefault();
                ProductViewModel model = new()
                {
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category.CategoryName,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    Price = product.Price,
                    QuantityInStock = product.QuantityInStock,
                    ProductImage = product.ProductImage,
                    IsAvailable = product.IsAvailable,
                    CreatedAt = product.CreatedAt
                };
 
                return model;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return null;
            }



        }

        // Get all products

        public List<ProductViewModel> GetProducts()
        {
            try
            {
                List<Product> products = _context.Products.Include(p => p.Category).ToList();
                List<ProductViewModel> Models = products.Select(p => new ProductViewModel
                {
                    ProductId = p.ProductId,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.CategoryName,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    ProductImage = p.ProductImage,
                    IsAvailable = p.IsAvailable,
                    CreatedAt = p.CreatedAt
                }).ToList();

                return Models;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return new List<ProductViewModel>();
            }
        }

        // Update a product
        public bool Edit(ProductViewModel model, int ProductId)
        {
            try
            {
                Product product = _context.Products.Where(p => p.ProductId == ProductId).FirstOrDefault();

                byte[] imageByte = [];

                if (model.ImageFile != null)
                {
                    using (var stream = new MemoryStream())
                    {
                        model.ImageFile.CopyTo(stream);
                        imageByte = stream.ToArray();
                    }

                    product.ProductImage = imageByte;

                }
                ProductViewModel model2 = new()
                {
                    CategoryId = model.CategoryId,
                    ProductName = model.ProductName,
                    Description = model.Description,
                    Price = model.Price,
                    QuantityInStock = model.QuantityInStock,
 
                    IsAvailable = model.IsAvailable,
                    CreatedAt = model.CreatedAt
                };
                _context.Update(product);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (ex) if needed
                return false;
            }
        }

        public List<ProductViewModel> GetAvailableProducts()
        {
            return _context.Products
                .Where(p => p.IsAvailable && p.QuantityInStock > 0)
                .Select(p => new ProductViewModel
                {
                    ProductId = p.ProductId,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null
                        ? p.Category.CategoryName
                        : "Uncategorized",
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price,
                    QuantityInStock = p.QuantityInStock,
                    ProductImage = p.ProductImage,
                    IsAvailable = p.IsAvailable,
                    CreatedAt = p.CreatedAt
                })
                .ToList();
        }
    }
}
