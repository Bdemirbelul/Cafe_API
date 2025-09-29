using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using VuePorjectApi.Data;
using VuePorjectApi.Models;
using VuePorjectApi.Models.DTO;
using VuePorjectApi.Utility;
namespace VuePorjectApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OrderHeaderController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderHeaderController(ApplicationDbContext db)
        {
            _db = db;
            _response = new ApiResponse();
        }
        [HttpGet]
        public ActionResult<ApiResponse> GetOrders(string userid="")
        {
            IEnumerable<OrderHeader> orderHeaderList = _db.OrderHeaders.Include(u=>u.OrderDetails)
                .ThenInclude(u=>u.MenuItem).OrderByDescending(u=>u.OrderHeaderId);

            if (!string.IsNullOrEmpty(userid))
            {
                orderHeaderList = orderHeaderList.Where(u => u.ApplicationUsersId == userid);


            }
            _response.Result = orderHeaderList;
            _response.StatusCode= HttpStatusCode.OK;
            return Ok(_response);
        }
        [HttpGet("{orderId:int}")]
        public ActionResult<ApiResponse> GetOrder(int orderId)
        {
            if(orderId==0)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages.Add("Invalid Order Id");
                return BadRequest(_response);
            }
            OrderHeader? orderHeader= _db.OrderHeaders.Include(u => u.OrderDetails)
                .ThenInclude(u => u.MenuItem).FirstOrDefault(u => u.OrderHeaderId==orderId);
            if(orderHeader==null)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.NotFound;
                _response.ErrorMessages.Add("Order Not Found");
                return NotFound(_response);
            }
           
            _response.Result = orderHeader;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }
        [HttpPost]
        public ActionResult<ApiResponse> CreateOrder([FromBody] OrderHeaderCreateDTO orderHeaderDTO)
        {
            try
            {
              if (ModelState.IsValid)
                {
                    OrderHeader orderHeader = new()
                    {
                        pickUpNane = orderHeaderDTO.pickUpNane,
                        PickUpPhoneNumber = orderHeaderDTO.PickUpPhoneNumber,
                        PickUpEmail = orderHeaderDTO.PickUpEmail,
                        OrderDate = DateTime.Now,
                        OrderTotal = orderHeaderDTO.OrderTotal,
                        Status = SD.status_confirmed,
                        TotalItem = orderHeaderDTO.TotalItem,
                        ApplicationUsersId = orderHeaderDTO.ApplicationUsersId
                    };
                    _db.OrderHeaders.Add(orderHeader);
                    _db.SaveChanges();

                    foreach (var OrderDetails in orderHeaderDTO.OrderDetails)
                    {
                        OrderDetails orderDetails = new()
                        {
                        
                            OrderHeaderId = orderHeader.OrderHeaderId,
                            MenuItemId= OrderDetails.MenuItemId,
                            Quantitiy= OrderDetails.Quantitiy,
                            ItemName= OrderDetails.ItemName,
                            Price= OrderDetails.Price
                        };
                        _db.OrderDetails.Add(orderDetails);
                    }
                    _db.SaveChanges();
                    _response.Result = orderHeader;
                    orderHeader.OrderDetails = [];
                    _response.StatusCode = HttpStatusCode.Created;
                    return CreatedAtAction(nameof(GetOrder), new { orderId = orderHeader.OrderHeaderId }, _response);



                }
                else
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages=ModelState.Values.SelectMany(u=>u.Errors).Select(u=>u.ErrorMessage).ToList();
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


        [HttpPut("{orderId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderId,[FromBody] OrderHeaderUpdateDTO orderHeaderDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    if (orderId != orderHeaderDTO.OrderHeaderId)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages.Add("Invalid ID");
                        return BadRequest(_response);
                    }
                    OrderHeader? orderHeaderFromDB = _db.OrderHeaders.FirstOrDefault(u=>u.OrderHeaderId==orderId);

                    if (orderHeaderFromDB == null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.ErrorMessages.Add("Order Not Found");
                        return NotFound(_response);
                    }
                    if(!string.IsNullOrEmpty(orderHeaderDTO.pickUpNane))
                    {
                        orderHeaderFromDB.pickUpNane = orderHeaderDTO.pickUpNane;
                    }
                    if (!string.IsNullOrEmpty(orderHeaderDTO.PickUpPhoneNumber))
                    {
                        orderHeaderFromDB.PickUpPhoneNumber = orderHeaderDTO.PickUpPhoneNumber;
                    }
                    if (!string.IsNullOrEmpty(orderHeaderDTO.PickUpEmail))
                    {
                        orderHeaderFromDB.PickUpEmail = orderHeaderDTO.PickUpEmail;
                    }
                    if (!string.IsNullOrEmpty(orderHeaderDTO.Status))
                    {
                        if(orderHeaderFromDB.Status.Equals(SD.status_confirmed,StringComparison.InvariantCultureIgnoreCase)
                            && orderHeaderDTO.Status.Equals(SD.status_readyForPickUp,StringComparison.InvariantCultureIgnoreCase))

                        {
                            orderHeaderFromDB.Status = SD.status_readyForPickUp;
                        }
                        if (orderHeaderFromDB.Status.Equals(SD.status_readyForPickUp, StringComparison.InvariantCultureIgnoreCase)
                           && orderHeaderDTO.Status.Equals(SD.status_completed, StringComparison.InvariantCultureIgnoreCase))

                        {
                            orderHeaderFromDB.Status = SD.status_completed;
                        }
                        if (orderHeaderDTO.Status.Equals(SD.status_cancelled, StringComparison.InvariantCultureIgnoreCase))

                        {
                            orderHeaderFromDB.Status = SD.status_cancelled;
                        }

                       

                    }
                    _db.SaveChanges();

                   
                    _db.SaveChanges();
                    _response.StatusCode= HttpStatusCode.NoContent;
                    return Ok( _response);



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
