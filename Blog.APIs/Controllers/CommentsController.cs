using Blog.Core.DTos;
using Blog.Core.Interfaces;
using Blog.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        // DI
        //private readonly IGinaricRepository<Comment> _comment;
        //public CommentsController(IGinaricRepository<Comment> comment)
        //{ _comment = comment; }
        private readonly IUnitOfWork _unitOfWork;
        public CommentsController(IUnitOfWork unitOfWork)
        { _unitOfWork = unitOfWork; }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Data = await _unitOfWork.Comments.GetAllAsync();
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
                    Data = Data.Select(c => new 
                    {
                        Id = c.Id,
                        Content = c.Content,
                        CreatedAt = c.CreatedAt,
                        PostId = c.PostId,  
                        PostTitle = c.Post,
                        UserId = c.UserId,
                        UserName = c.User.UserName,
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
                var Data = await _unitOfWork.Comments.GetByIdAsync(id);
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
                        Id = Data.Id,
                        Content = Data.Content,
                        CreatedAt = Data.CreatedAt,
                        PostId = Data.PostId,
                        PostTitle = Data.Post,
                        UserId = Data.UserId,
                        UserName = Data.User.UserName,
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
        public async Task<IActionResult> Add(CommentDTo CommentDTo)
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
                var Item = new Comment
                {
                    Content = CommentDTo.Content,
                    CreatedAt = DateTime.Now,
                    UserId = CommentDTo.UserId,
                    PostId = CommentDTo.PostId
                };
                // add data
                await _unitOfWork.Comments.CreateAsync(Item);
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
        public async Task<IActionResult> Update(CommentDTo CommentDTo)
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
                var OldItem = await _unitOfWork.Comments.GetByIdAsync(CommentDTo.PostId);
                if (OldItem == null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",

                    });
                // Set New values
                OldItem.Content = CommentDTo.Content;
                // update
                _unitOfWork.Comments.Update(OldItem);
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
                var Item = await _unitOfWork.Comments.GetByIdAsync(id);
                if (Item is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "No Data Found",

                    });
                _unitOfWork.Comments.Delete(Item);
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
