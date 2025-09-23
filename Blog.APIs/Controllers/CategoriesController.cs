using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")] // http://localhost:5160/api/Categories
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        // Categories Services
        // DI
        //private readonly ICategoryService _categoryService;
        //public CategoriesController(ICategoryService categoryService)
        //{
        //    _categoryService = categoryService;
        //}
        private readonly IUnitOfWork _unitOfWork;
        public CategoriesController(IUnitOfWork unitOfWork)
        { _unitOfWork = unitOfWork; }
        [HttpGet] // api/categories
        public async Task<IActionResult> GetAll()
        {

            try
            {
                var Categories = await _unitOfWork.CategoryService.GetAllAsync();
                if (Categories is null || !Categories.Any())
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "no Categories Found!",
                        Data = new List<Category>()
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Categoriries retrived successfully",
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
            } catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while retriving data.",
                    Error = ex.Message
                });
            }

            //BadRequest();
            //NotFound();  
            //Ok();  // 200  request done  OK
        }

        [HttpGet("{id}")]  // api/categories/3
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Category = await _unitOfWork.CategoryService.GetByIdAsync(id);
                if (Category is null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"Category With ID {id} Not Found",
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Category Retrived Successfully",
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

            } catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while retriving data.",
                    Error = ex.Message
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(CategoryDTo categoryDTo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        Message = "Invalid Category Data!",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage),
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                var Category = await _unitOfWork.CategoryService.CreateAsync(categoryDTo);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    Message = "Category Created Successfully",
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
                    },
                    StatusCode = StatusCodes.Status201Created
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while Creating data.",
                    Error = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id ,CategoryDTo categoryDTo)
        {
            try
            {
                var OldCategory = await _unitOfWork.CategoryService.GetByIdAsync(id);
                if (OldCategory is null)
                    return BadRequest(new
                    {
                        Message = $"Category With ID {id} Not Found",
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                if (await _unitOfWork.CategoryService.UpdateAsync(id,categoryDTo))
                    return Ok(new
                    {
                        Message = "Category Updated Successfully",
                        Data = await _unitOfWork.CategoryService.GetByIdAsync(id),
                        StatusCode = StatusCodes.Status200OK
                    });
                else
                    return NotFound(new
                    {
                        Message = "Category Npt Updated",
                        StatusCode = StatusCodes.Status404NotFound
                    });

            }catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while Updating data.",
                    Error = ex.Message
                });
            }
        }
        [HttpPut]
        public async Task<IActionResult> Edit(CategoryDTo categoryDTo)
        {
            try
            {
                var OldCategory = await _unitOfWork.CategoryService.GetByIdAsync(categoryDTo.Id);
                if (OldCategory is null)
                    return BadRequest(new
                    {
                        Message = $"Category With ID {categoryDTo.Id} Not Found",
                        StatusCode = StatusCodes.Status400BadRequest
                    });
                if (await _unitOfWork.CategoryService.UpdateAsync(categoryDTo))
                    return Ok(new
                    {
                        Message = "Category Updated Successfully",
                        Data = await _unitOfWork.CategoryService.GetByIdAsync(categoryDTo.Id),
                        StatusCode = StatusCodes.Status200OK
                    });
                else
                    return NotFound(new
                    {
                        Message = "Category Npt Updated",
                        StatusCode = StatusCodes.Status404NotFound
                    });

            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while Updating data.",
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var Category = await _unitOfWork.CategoryService.GetByIdAsync(id);
                if (Category is null)
                    return NotFound(new
                    {
                        Message = "Category Not Found",
                        StatusCode = StatusCodes.Status404NotFound
                    });
                if (await _unitOfWork.CategoryService.DeleteAsync(id))
                    return Ok(new
                    {
                        Message = "Category Deleted Successfully",
                        OldData = new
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
                        } ,
                        StatusCode = StatusCodes.Status200OK
                    });
                else
                    return BadRequest(new
                    {
                        Message = "Category Not Deleted ",
                        Data = await _unitOfWork.CategoryService.GetByIdAsync(id),
                        StatusCode = StatusCodes.Status400BadRequest
                    });
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occured while Deleting data.",
                    Error = ex.Message
                });
            }
        }
    }
}
