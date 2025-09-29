using Microsoft.AspNetCore.Mvc;
using System.Net;
using VuePorjectApi.Data;
using VuePorjectApi.Models;
using VuePorjectApi.Models.DTO;
using VuePorjectApi.Utility;

namespace VuePorjectApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderDetailsController(ApplicationDbContext db)
        {
            _db = db;
            _response = new ApiResponse();
        }

        [HttpPut("{orderDeatilsId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderDeatilsId, [FromBody] OrderDetailsUpdateDTO orderDetailsDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (orderDeatilsId != orderDetailsDTO.OrderDetailsId)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages.Add("Invalid ID");
                        return BadRequest(_response);
                    }
                    OrderDetails? orderDeatilsFromDB = _db.OrderDetails.FirstOrDefault(u => u.OrderDetailsId == orderDeatilsId);

                    if (orderDeatilsFromDB == null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.ErrorMessages.Add("Order Not Found");
                        return NotFound(_response);
                    }
                    orderDeatilsFromDB.Rating = orderDetailsDTO.Rating;



                    _db.SaveChanges();
                    _response.StatusCode = HttpStatusCode.NoContent;
                    return Ok(_response);



                }
                else
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages = ModelState.Values.SelectMany(u => u.Errors).Select(u => u.ErrorMessage).ToList();
                    return BadRequest(_response);
                }


            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages.Add(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);

            }

        }
    }
}
