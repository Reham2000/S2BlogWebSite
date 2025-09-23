using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GinaricCategoriesController : ControllerBase
    {
        // DI
        //private readonly IGinaricRepository<Category> _category;
        //public GinaricCategoriesController(IGinaricRepository<Category> category)
        //{
        //    _category = category;
        //}
        private readonly IUnitOfWork _unitOfWork;
        public GinaricCategoriesController(IUnitOfWork unitOfWork)
        { _unitOfWork = unitOfWork; }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Categories = await _unitOfWork.Categories.GetAllAsync();
                if(Categories == null || !Categories.Any())
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",
                        Data = new List<Category>()
                    });
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Data Retrived Successfully",
                    Data = Categories.Select(category => new 
                    {
                        Id = category.Id,
                        Name = category.Name,
                        Posts = category.Posts.Select(post => new
                        {
                            PostId = post.PostId,
                            Title = post.Title,
                            Content = post.Content,
                            CreatedAt = post.CreatedAt,
                            UserId = post.UserId,
                            UserName = post.User.UserName


                        })
                    })
                });

            }catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Ouccered While Aplaing API",
                    Error = ex.Message
                });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Category = await _unitOfWork.Categories.GetByIdAsync(id);
                if (Category is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found"
                    });
                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Data Retrived Successfully",
                    Data = new
                    {
                        Id = Category.Id,
                        Name = Category.Name,
                        Posts = Category.Posts.Select(post => new
                        {
                            PostId = post.PostId,
                            Title = post.Title,
                            Content = post.Content,
                            CreatedAt = post.CreatedAt,
                            UserId = post.UserId,
                            UserName = post.User.UserName


                        })
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Ouccered While Aplaing API",
                    Error = ex.Message
                });
            }
        }

        [HttpPost]
        public async  Task<IActionResult> Add(CategoryDTo categoryDTo)
        {
            try
            {
                // Convert to Db model
                var Category = new Category
                {
                    Name = categoryDTo.Name,
                };
                // Add
                await _unitOfWork.Categories.CreateAsync(Category);
                // Save
                await _unitOfWork.SaveAsync();
                return StatusCode(201, new
                {
                    StatusCode = 201,
                    Message = "Data Added Successfully",

                });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Ouccered While Aplaing API",
                    Error = ex.Message
                });
            }
        }
    }
}
