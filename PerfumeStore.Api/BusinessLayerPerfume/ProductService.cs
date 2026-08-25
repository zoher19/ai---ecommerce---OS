using DataLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayerPerfume
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public CategoryDTO Category { get; set; }
        public bool IsActive { get; set; }


        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductVariantDto> Variants { get; set; } = new();

        public ProductDto(int productId, string name, string description, CategoryDTO category,
                           List<ProductImageDto> images, List<ProductVariantDto> variants, bool isActive)
        {
            ProductId = productId;
            Name = name;
            Description = description;
            Category = category;
            Images = images;
            Variants = variants;
            IsActive = isActive;
        }
    }

    public class ProductImageDto
    {
        public int ProductImageId { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsMain { get; set; }

        public ProductImageDto(int productImageId, string url, bool isMain)
        {
            ProductImageId = productImageId;
            Url = url;
            IsMain = isMain;
        }
    }

    public class ProductVariantDto
    {
        public int ProductVariantId { get; set; }
        public string AttributesJson { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }

        public ProductVariantDto(int productVariantId, string attributesJson, decimal price, int stockQuantity, bool isActive)
        {
            ProductVariantId = productVariantId;
            AttributesJson = attributesJson;
            Price = price;
            StockQuantity = stockQuantity;
            IsActive = isActive;
        }
    }
   
        public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context =context;
        }


        public async Task<List<ProductDto>> GetAll()
        {
            var products = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Variants)
                    .OrderBy(p => p.ProductId)
                    .ToListAsync();

            var productsDto = products.Select(p => new ProductDto(
        p.ProductId,
        p.Name,
        p.Description,

        new CategoryDTO(p.Category.CategoryId, p.Category.Name),

        p.Images.Select(img => new ProductImageDto(
            img.ProductImageId, img.Url, img.IsMain
        )).ToList(),

        p.Variants.Select(v => new ProductVariantDto(
            v.ProductVariantId, v.AttributesJson, v.Price, v.StockQuantity, v.IsActive
        )).ToList(),
        p.IsActive
        )).ToList();

            return productsDto;
        }


        public async Task<ProductDto?> GetByID(int id)
        {
            var product = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Variants)
                    .FirstOrDefaultAsync(p => p.ProductId == id);


            if (product == null)
                return null;

            return GetProductDto(product);
        }
    
        public async Task<ProductDto?> Add(string name , string description, int categoryId)
        {
            if (string.IsNullOrEmpty(name) || categoryId < 1 || string.IsNullOrEmpty(description))
                return null;

            var product = new Product()
            {
                Name = name,
                Description = description,
                CategoryId = categoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return await GetByID(product.ProductId);

        }

        public async Task<ProductDto?>Find(string name)
        {
            var product = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Images)
                    .Include(p => p.Variants)
                    .Where (p => p.IsActive)
                    .FirstOrDefaultAsync(p => p.Name == name);

            if (product == null)
                return null;

            return GetProductDto(product);
        }
       
        public async Task<ProductDto?>Update(int id,string newName,string newDescription,int newCategoryId)
        {
            if (id<1 ||string.IsNullOrEmpty(newName) || newCategoryId < 1 || string.IsNullOrEmpty(newDescription))
                return null;

            var product =await _context.Products.FindAsync(id);
            if (product == null)
                return null;

            product.Name=newName;
            product.Description=newDescription;
            product.CategoryId=newCategoryId;

            await _context.SaveChangesAsync();

            return await GetByID(id);

        }

        public async Task<bool> Deactivate(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            product.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> Activate(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateVariant(int variantId)
        {
            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null) return false;

            variant.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }



        private ProductDto GetProductDto(Product product)
         {

           return new ProductDto(product.ProductId, product.Name, product.Description,
                new CategoryDTO(product.Category.CategoryId, product.Category.Name),
                 product.Images.Select(img => new ProductImageDto(
                 img.ProductImageId, img.Url, img.IsMain
                 )).ToList(),
                 product.Variants.Select(v => new ProductVariantDto(
                 v.ProductVariantId, v.AttributesJson, v.Price, v.StockQuantity, v.IsActive
                   )).ToList(),
                 product.IsActive);
        }



        // Images & Variants Service
        //Images
        public async Task<ProductImageDto?> AddImage(int productId, string url, bool isMain)
        {
            if (productId < 1 || string.IsNullOrWhiteSpace(url))
                return null;

            var productExists = await _context.Products.AnyAsync(p => p.ProductId == productId);
            if (!productExists)
                return null;

            if (isMain)
            {
                var existingImages = await _context.ProductImages
                    .Where(img => img.ProductId == productId && img.IsMain)
                    .ToListAsync();

                foreach (var img in existingImages)
                {
                    img.IsMain = false;
                }
            }

            var newImage = new ProductImage
            {
                ProductId = productId,
                Url = url,
                IsMain = isMain
            };

            _context.ProductImages.Add(newImage);
            await _context.SaveChangesAsync();

            return new ProductImageDto(newImage.ProductImageId, newImage.Url, newImage.IsMain);
        }

        public async Task<bool> DeleteImage(int imageId)
        {
            var image = await _context.ProductImages.FindAsync(imageId);
            if (image == null)
                return false;

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();

            return true;
        }

        //Variants
        public async Task<ProductVariantDto?> AddVariant(int productId, string attributesJson, decimal price, int stockQuantity)
        {
            if (productId < 1 || string.IsNullOrWhiteSpace(attributesJson) || price <= 0)
                return null;

            var productExists = await _context.Products.AnyAsync(p => p.ProductId == productId);
            if (!productExists)
                return null;

            var newVariant = new ProductVariant
            {
                ProductId = productId,
                AttributesJson = attributesJson,
                Price = price,
                StockQuantity = stockQuantity,
                IsActive = true
            };

            _context.ProductVariants.Add(newVariant);
            await _context.SaveChangesAsync();

            return new ProductVariantDto(newVariant.ProductVariantId, newVariant.AttributesJson, newVariant.Price, newVariant.StockQuantity, newVariant.IsActive);
        }

        public async Task<ProductVariantDto?> UpdateVariant(int variantId, decimal price, int stockQuantity)
        {
            if (variantId < 1 || price <= 0)
                return null;

            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null)
                return null;

            variant.Price = price;
            variant.StockQuantity = stockQuantity;
            await _context.SaveChangesAsync();

            return new ProductVariantDto(variant.ProductVariantId, variant.AttributesJson, variant.Price, variant.StockQuantity, variant.IsActive);
        }

        public async Task<bool> DeactivateVariant(int variantId)
        {
            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null)
                return false;

            variant.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReactivateVariant(int variantId)
        {
            var variant = await _context.ProductVariants.FindAsync(variantId);
            if (variant == null)
                return false;

            variant.IsActive = true;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
