using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Blog.Inrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Inrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly BlogDbContext _context;
        public CategoryService(BlogDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var Categories = await _context.Categories.ToListAsync();
            //var Categories =  _context.Categories.Select(c => new Category
            //{
            //    Name = c.Name,
            //    Id = c.Id,
            //    //Posts = c.Posts
            //});
            return Categories;
        }

        public Task<Category> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<Category> CreateAsync(CategoryDTo category)
        {
            throw new NotImplementedException();
        }



        public Task<bool> UpdateAsync(int id, CategoryDTo category)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(CategoryDTo category)
        {
            throw new NotImplementedException();
        }
        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
