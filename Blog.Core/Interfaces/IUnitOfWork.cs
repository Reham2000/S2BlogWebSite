using Blog.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Posts , Comments , Category , CategoryService

        IGinaricRepository<Post> Posts { get; }
        IGinaricRepository<Comment> Comments { get; }
        IGinaricRepository<Category> Categories { get; }
        ICategoryService CategoryService { get; }

        Task<int> SaveAsync();
    }
}
