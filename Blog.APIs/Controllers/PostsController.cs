using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Linq.Expressions;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        // DI
        //private readonly IGinaricRepository<Post> _post;
        //public PostsController (IGinaricRepository<Post> post) 
        //{ _post = post; }
        private readonly IUnitOfWork _unitOfWork;
        public PostsController(IUnitOfWork unitOfWork)
        { _unitOfWork = unitOfWork; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Data = await _unitOfWork.Posts.GetAllAsync();
                if (Data == null || !Data.Any())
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
                    Data = Data.Select(post => new 
                    {
                        PostId = post.PostId,
                        Title = post.Title,
                        Content = post.Content,
                        CreatedAt = post.CreatedAt,
                        CategoryId = post.CategoryId,
                        CategoryName = post.Category.Name,
                        UserId = post.UserId,
                        UserName = post.User.UserName,
                        Comments = post.Comments.Select(c => new 
                        {
                            Id = c.Id,
                            Content = c.Content,
                            CreatedAt = c.CreatedAt,
                            UserId = c.UserId,
                            UserName = c.User.UserName,
                        })

                    })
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

        [HttpGet("NewAll")]
        public async Task<IActionResult> GetAll2()
        {
            try
            {
                var Data = await _unitOfWork.Posts.GetAllAsync(
                    //predicate: p => p.CategoryId == 2,
                    includes: new Expression<Func<Post, object>>[]
                    {
                        p => p.Comments,
                        p => p.User,
                        p => p.Category
                    }
                    );
                if (Data == null || !Data.Any())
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
                    Data = Data.Select(post => new
                    {
                        PostId = post.PostId,
                        Title = post.Title,
                        Content = post.Content,
                        CreatedAt = post.CreatedAt,
                        CategoryId = post.CategoryId,
                        CategoryName = post.Category.Name,
                        UserId = post.UserId,
                        UserName = post.User.UserName,
                        Comments = post.Comments.Select(c => new
                        {
                            Id = c.Id,
                            Content = c.Content,
                            CreatedAt = c.CreatedAt,
                            UserId = c.UserId,
                            //UserName = c.User.UserName,
                        })

                    })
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Data = await _unitOfWork.Posts.GetByIdAsync(id);
                if (Data is null)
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
                        PostId = Data.PostId,
                        Title = Data.Title,
                        Content = Data.Content,
                        CreatedAt = Data.CreatedAt,
                        CategoryId = Data.CategoryId,
                        CategoryName = Data.Category.Name,
                        UserId = Data.UserId,
                        UserName = Data.User.UserName,
                        Comments = Data.Comments.Select(c => new
                        {
                            Id = c.Id,
                            Content = c.Content,
                            CreatedAt = c.CreatedAt,
                            UserId = c.UserId,
                            UserName = c.User.UserName,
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
        public async Task<IActionResult> Add(PostDTo postDTo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Message = "Invalid Data!",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                // Convert to DB Model
                var Item = new Post
                {
                    Title = postDTo.Title,
                    Content = postDTo.Content,
                    CreatedAt = DateTime.Now,
                    UserId = postDTo.UserId,
                    CategoryId = postDTo.CategoryId
                };
                // add data
                await _unitOfWork.Posts.CreateAsync(Item);
                // save
                await _unitOfWork.SaveAsync();
                // return Response
                return StatusCode(201, new
                {
                    StatusCode = 201,
                    Message = "Data Added Successfully"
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

        [HttpPut]
        public async Task<IActionResult> Update(PostDTo postDTo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Message = "Invalid Data!",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                // Convert to Db Model
                var OldItem = await _unitOfWork.Posts.GetByIdAsync(postDTo.PostId);
                if (OldItem == null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",

                    });
                // Set New values
                OldItem.Title = postDTo.Title;
                OldItem.Content = postDTo.Content;
                OldItem.CategoryId = postDTo.CategoryId;
                // update
                _unitOfWork.Posts.Update(OldItem);
                await _unitOfWork.SaveAsync();
                return NoContent();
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
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var Item = await _unitOfWork.Posts.GetByIdAsync(id);
                if (Item is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",

                    });
                _unitOfWork.Posts.Delete(Item);
                await _unitOfWork.SaveAsync();
                return NoContent();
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
