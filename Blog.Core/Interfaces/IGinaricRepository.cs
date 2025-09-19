using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Interfaces
{
    public interface IGinaricRepository<TableModel> where TableModel : class
    {
        // Get All
        Task<IEnumerable<TableModel>> GetAllAsync();
        // Get By Id
        Task<TableModel> GetByIdAsync(int id);
        Task CreateAsync(TableModel model);
        void Update(TableModel model);
        void Delete(TableModel model);
        Task SaveAsync();
    }
}
