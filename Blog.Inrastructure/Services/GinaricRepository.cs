using Blog.Core.Interfaces;
using Blog.Inrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Inrastructure.Services
{
    public class GinaricRepository<TableModel> : IGinaricRepository<TableModel>
        where TableModel : class

    {
        // DI
        private readonly BlogDbContext _context;   // Db Tool
        private readonly DbSet<TableModel> _myTable; // Table
        public GinaricRepository(BlogDbContext context)
        {
            _context = context;
            _myTable = context.Set<TableModel>();    // Posts
        }

        

        //public async Task<IEnumerable<TableModel>> GetAllAsync()
        //{
        //    return await _myTable.ToListAsync();
        //}

        public async Task<TableModel> GetByIdAsync(int id)
        {
            return await _myTable.FindAsync(id);
        }
        public async Task CreateAsync(TableModel model)
        {
            await _myTable.AddAsync(model);
        }

        //public async Task SaveAsync()
        //{
        //    await _context.SaveChangesAsync();
        //}

        public void Update(TableModel model)
        {
            _myTable.Update(model);
        }

        public void Delete(TableModel model)
        {
            _myTable.Remove(model);
        }

        public async Task<IEnumerable<TableModel>> GetAllAsync(
            Expression<Func<TableModel, bool>> predicate = null,
            IEnumerable<Expression<Func<TableModel, object>>> includes = null)
        {
            IQueryable<TableModel> query = _myTable;
            // Select * From myTable 
            if(predicate is not null)
                query = query.Where(predicate);
            // Select * From myTable where (condation)
            if(includes is not null)
                foreach(var include in includes)
                    query.Include(include);
            return await query.ToListAsync();
        }
    }
}
