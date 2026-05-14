using pract15.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace pract15.Services
{
    public class DatabaseService
    {
        private ElectronicsStoreContext CreateContext()
        {
            return new ElectronicsStoreContext();
        }

       
        public List<Product> GetAllProducts()
        {
            using var context = CreateContext();
            return context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Tags)
                .ToList();
        }

        public List<Product> GetFilteredProducts(
            string searchText = "",
            int? categoryId = null,
            int? brandId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string sortBy = "Name",
            bool ascending = true)
        {
            using var context = CreateContext();
            var query = context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Tags)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(p => p.Name.Contains(searchText));

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (brandId.HasValue && brandId.Value > 0)
                query = query.Where(p => p.BrandId == brandId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            query = sortBy switch
            {
                "Name" => ascending ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                "Price" => ascending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                "Quantity" => ascending ? query.OrderBy(p => p.Quantity) : query.OrderByDescending(p => p.Quantity),
                _ => query.OrderBy(p => p.Name)
            };

            return query.ToList();
        }

        public void AddProduct(Product product)
        {
            using var context = CreateContext();
            var newProduct = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId
            };

            if (product.Tags != null && product.Tags.Any())
            {
                newProduct.Tags = new List<Tag>();
                foreach (var tag in product.Tags)
                {
                    var existingTag = context.Tags.Find(tag.TagId);
                    if (existingTag != null)
                        newProduct.Tags.Add(existingTag);
                }
            }

            context.Products.Add(newProduct);
            context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            using var context = CreateContext();
            var existing = context.Products
                .Include(p => p.Tags)
                .FirstOrDefault(p => p.ProductId == product.ProductId);

            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Quantity = product.Quantity;
                existing.CategoryId = product.CategoryId;
                existing.BrandId = product.BrandId;

                existing.Tags.Clear();
                if (product.Tags != null)
                {
                    foreach (var tag in product.Tags)
                    {
                        var existingTag = context.Tags.Find(tag.TagId);
                        if (existingTag != null)
                            existing.Tags.Add(existingTag);
                    }
                }

                context.SaveChanges();
            }
        }

        public void DeleteProduct(int productId)
        {
            using var context = CreateContext();
            var product = context.Products.Find(productId);
            if (product != null)
            {
                context.Products.Remove(product);
                context.SaveChanges();
            }
        }

        
        public List<Category> GetAllCategories()
        {
            using var context = CreateContext();
            return context.Categories.ToList();
        }

        public void AddCategory(string name)
        {
            using var context = CreateContext();
            context.Categories.Add(new Category { Name = name });
            context.SaveChanges();
        }

        public void UpdateCategory(int id, string name)
        {
            using var context = CreateContext();
            var existing = context.Categories.Find(id);
            if (existing != null)
            {
                existing.Name = name;
                context.SaveChanges();
            }
        }

        public void DeleteCategory(int id)
        {
            using var context = CreateContext();
            var category = context.Categories.Find(id);
            if (category != null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
            }
        }

        
        public List<Brand> GetAllBrands()
        {
            using var context = CreateContext();
            return context.Brands.ToList();
        }

        public void AddBrand(string name)
        {
            using var context = CreateContext();
            context.Brands.Add(new Brand { Name = name });
            context.SaveChanges();
        }

        public void UpdateBrand(int id, string name)
        {
            using var context = CreateContext();
            var existing = context.Brands.Find(id);
            if (existing != null)
            {
                existing.Name = name;
                context.SaveChanges();
            }
        }

        public void DeleteBrand(int id)
        {
            using var context = CreateContext();
            var brand = context.Brands.Find(id);
            if (brand != null)
            {
                context.Brands.Remove(brand);
                context.SaveChanges();
            }
        }

        
        public List<Tag> GetAllTags()
        {
            using var context = CreateContext();
            return context.Tags.ToList();
        }

        public void AddTag(string name)
        {
            using var context = CreateContext();
            context.Tags.Add(new Tag { Name = name });
            context.SaveChanges();
        }

        public void UpdateTag(int id, string name)
        {
            using var context = CreateContext();
            var existing = context.Tags.Find(id);
            if (existing != null)
            {
                existing.Name = name;
                context.SaveChanges();
            }
        }

        public void DeleteTag(int id)
        {
            using var context = CreateContext();
            var tag = context.Tags.Find(id);
            if (tag != null)
            {
                context.Tags.Remove(tag);
                context.SaveChanges();
            }
        }
    }
}