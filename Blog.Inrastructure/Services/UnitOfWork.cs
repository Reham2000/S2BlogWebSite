using Blog.Core.Interfaces;
using Blog.Core.Models;
using Blog.Inrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Inrastructure.Services
{
    public class UnitOfWork :  IUnitOfWork
    {
        // DI For DB
        private readonly BlogDbContext _context;
        public UnitOfWork(BlogDbContext context)
        {
            _context = context;
            Posts = new  GinaricRepository<Post>(context);
            Comments = new GinaricRepository<Comment>(context);
            Categories = new GinaricRepository<Category>(context);
            CategoryService = new CategoryService(context);
        }

        // Keys
        public IGinaricRepository<Post> Posts { get;private set; }
        public IGinaricRepository<Comment> Comments { get;private set; }
        public IGinaricRepository<Category> Categories { get;private set; }
        public ICategoryService CategoryService { get; private set; }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
