using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        // DI
        private readonly IGinaricRepository<Post> _post;
        public PostsController (IGinaricRepository<Post> post) 
        { _post = post; }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Data = await _post.GetAllAsync();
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
                    Data = Data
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
                var Data = await _post.GetByIdAsync(id);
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
                    Data = Data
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
                await _post.CreateAsync(Item);
                // save
                await _post.SaveAsync();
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
                var OldItem = await _post.GetByIdAsync(postDTo.PostId);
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
                _post.Update(OldItem);
                await _post.SaveAsync();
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
                var Item = await _post.GetByIdAsync(id);
                if (Item is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",

                    });
                _post.Delete(Item);
                await _post.SaveAsync();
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
