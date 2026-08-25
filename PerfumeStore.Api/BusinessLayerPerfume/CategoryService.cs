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
    public class CategoryDTO
    {
        public int CategoryId {  get; set; }
        public string Name { get; set; } = string.Empty;

        public CategoryDTO(int CategoryId,string Name)
        {
            this.CategoryId = CategoryId;
            this.Name = Name;   
        }
    }
    public class CategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDTO>> GetAll()
        {
            var query = _context.Categories.OrderBy(c => c.CategoryId);
            var Categories=await query.ToListAsync();

            var categoryDtos = Categories.Select(c => new CategoryDTO(
                c.CategoryId,
                c.Name
            )).ToList();

            return categoryDtos;
        }
         
        public async Task<CategoryDTO?> GetById(int Id)
        {
            var category = await _context.Categories.FindAsync(Id);
            return category == null? null :new CategoryDTO(category.CategoryId, category.Name);
        }
        public async Task<CategoryDTO?> Add(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            var category = new Category()
            {
                Name= name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDTO(category.CategoryId, category.Name);

        }

        public async Task<CategoryDTO?> Update(int Id , string newName)
        {
            var category = _context.Categories.Find(Id);

            if (category == null)
                return null;

            category.Name=newName;
            await _context.SaveChangesAsync();

            return new CategoryDTO(category.CategoryId,category.Name);

        }

        public async Task<bool> Delete(int Id)
        {
            var category=_context.Categories.Find(Id);
            if (category == null)
                return false ;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;

        }
        public async Task<CategoryDTO?> Find(string Name)
        {
            var category= await _context.Categories.FirstOrDefaultAsync(x => x.Name==Name);
            if (category==null)
                return null;

            return new CategoryDTO(category.CategoryId, category.Name);
        }

    }
}
