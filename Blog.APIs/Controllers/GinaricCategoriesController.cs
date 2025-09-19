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
        private readonly IGinaricRepository<Category> _category;
        public GinaricCategoriesController(IGinaricRepository<Category> category)
        {
            _category = category;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var Categories = await _category.GetAllAsync();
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
                    Data = Categories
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
                var Category = await _category.GetByIdAsync(id);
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
                    Data = Category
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
                await _category.CreateAsync(Category);
                // Save
                await _category.SaveAsync();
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
