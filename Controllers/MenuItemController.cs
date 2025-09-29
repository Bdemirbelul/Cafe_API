using Microsoft.AspNetCore.Mvc;
using VuePorjectApi.Models;
using VuePorjectApi.Data;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using VuePorjectApi.Models.DTO;
using Microsoft.EntityFrameworkCore;
namespace VuePorjectApi.Controllers
{
    [Route("api/MenuItem")]
    [ApiController]
    public class MenuItemController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        private readonly IWebHostEnvironment _env;
        public MenuItemController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _response = new ApiResponse();
            _env = env;
        }
        [HttpGet]
        public IActionResult GetMenuItems()
        {


            List<MenuItem>MenuItems = _db.MenuItems.ToList();
            List<OrderDetails> orderDetailsWithRating = _db.OrderDetails.Where(u=>u.Rating!=null).ToList();

            foreach (var menuItem in MenuItems)
            {
                var rating = orderDetailsWithRating.Where(u => u.MenuItemId == menuItem.Id).Select(u => u.Rating.Value);
                double avrRating = rating.Any()? rating.Average() : 0;
               menuItem.Rating = avrRating;
            }
            _response.Result = MenuItems;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }
        [HttpGet("{id:int}", Name = "GetMenuItem")]
        public IActionResult GetMenuItem(int id)
        {
            if (id == 0)
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.IsSuccess = false;
                return BadRequest(_response);
            }
            MenuItem? menuItem = _db.MenuItems.FirstOrDefault(u => u.Id == id);
            List<OrderDetails> orderDetailsWithRating = _db.OrderDetails.Where(u => u.Rating != null && u.MenuItemId == menuItem.Id).ToList();

            
               var rating = orderDetailsWithRating.Select(u => u.Rating.Value);
               double avrRating = rating.Any() ? rating.Average() : 0;
               menuItem.Rating = avrRating;
            
            _response.Result = menuItem;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }
        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateMenuItem([FromForm] MenuıtemCreateDTO menuItemCreateDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (menuItemCreateDTO.File == null || menuItemCreateDTO.File.Length == 0)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages = ["File is required."];
                        return BadRequest(_response);
                    }
                    var imagesPath = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(imagesPath))
                    {
                        Directory.CreateDirectory(imagesPath);
                    }
                    var filePath = Path.Combine(imagesPath, menuItemCreateDTO.File.FileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Exists(filePath);
                    }
                    //uploading image
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await menuItemCreateDTO.File.CopyToAsync(stream);
                    }
                    MenuItem menuItem = new()
                    {
                        Name = menuItemCreateDTO.Name,
                        Description = menuItemCreateDTO.Description,
                        Category = menuItemCreateDTO.Category,
                        SpecialTag = menuItemCreateDTO.SpecialTag,
                        Price = menuItemCreateDTO.Price,
                        Image = "images/" + menuItemCreateDTO.File.FileName
                    };
                    _db.MenuItems.Add(menuItem);
                    await _db.SaveChangesAsync();
                    _response.Result = menuItemCreateDTO;
                    _response.StatusCode = HttpStatusCode.Created;
                    return CreatedAtRoute("GetMenuItem", new { id = menuItem.Id }, _response);

                }
                else
                {
                    _response.IsSuccess = false;

                }

            }
            catch (Exception ez)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                    = [ez.ToString()];
            }
            return BadRequest(_response);
        }
        [HttpPut]
        public async Task<ActionResult<ApiResponse>> UpdateMenuItem(int id, [FromForm] MenuItemUpdateDTO menuItemUpdateDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (menuItemUpdateDTO.File == null || menuItemUpdateDTO.Id != id)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        return BadRequest(_response);
                    }
                    MenuItem? menuItemFromdb = await _db.MenuItems.FirstOrDefaultAsync(u => u.Id == id);
                    if (menuItemFromdb == null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        return NotFound(_response);
                    }
                    menuItemFromdb.Name = menuItemUpdateDTO.Name;
                    menuItemFromdb.Description = menuItemUpdateDTO.Description;
                    menuItemFromdb.Category = menuItemUpdateDTO.Category;
                    menuItemFromdb.SpecialTag = menuItemUpdateDTO.SpecialTag;
                    menuItemFromdb.Price = menuItemUpdateDTO.Price;

                    if (menuItemUpdateDTO.File != null && menuItemUpdateDTO.File.Length > 0)
                    {
                        var imagesPath = Path.Combine(_env.WebRootPath, "images");
                        if (!Directory.Exists(imagesPath))
                        {
                            Directory.CreateDirectory(imagesPath);
                        }
                        var filePath = Path.Combine(imagesPath, menuItemUpdateDTO.File.FileName);

                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Exists(filePath);
                        }
                        var filePath_OldFile = Path.Combine(_env.WebRootPath, menuItemFromdb.Image);

                        if (System.IO.File.Exists(filePath_OldFile))
                        {
                            System.IO.File.Exists(filePath_OldFile);
                        }
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await menuItemUpdateDTO.File.CopyToAsync(stream);
                        }
                        menuItemFromdb.Image = "images/" + menuItemUpdateDTO.File.FileName;
                    }


                    _db.MenuItems.Update(menuItemFromdb);
                    await _db.SaveChangesAsync();
                    _response.StatusCode = HttpStatusCode.NoContent;
                    return Ok(_response);

                }
                else
                {
                    _response.IsSuccess = false;

                }

            }
            catch (Exception ez)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                    = [ez.ToString()];
            }
            return BadRequest(_response);
        }
        [HttpDelete]
        public async Task<ActionResult<ApiResponse>> DeleteMemuItem(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (id == 0)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        return BadRequest(_response);
                    }
                    MenuItem? menuItemFromdb = await _db.MenuItems.FirstOrDefaultAsync(u => u.Id == id);
                    if (menuItemFromdb == null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        return NotFound(_response);
                    }

                    var filePath_OldFile = Path.Combine(_env.WebRootPath, menuItemFromdb.Image);

                    if (System.IO.File.Exists(filePath_OldFile))
                    {
                        System.IO.File.Exists(filePath_OldFile);
                    }
                    _db.MenuItems.Remove(menuItemFromdb);
                    await _db.SaveChangesAsync();
                    _response.StatusCode = HttpStatusCode.NoContent;
                    return Ok(_response);
                }
                else
                {
                    _response.IsSuccess = false;

                }

            }
            catch (Exception ez)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages
                    = [ez.ToString()];
            }
            return BadRequest(_response);
        }
    }
}
