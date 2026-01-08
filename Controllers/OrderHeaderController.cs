using System.Net;
using Fusion_API.Data;
using Fusion_API.Dtos;
using Fusion_API.Models;
using Fusion_API.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fusion_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderHeaderController : ControllerBase
    {
        private ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderHeaderController(ApplicationDbContext db)
        {
            _db = db;
            _response = new ApiResponse();
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetOrders(string? userId)
        {
            // if (string.IsNullOrEmpty(userId))
            // {
            //     _response.IsSuccess = false;
            //     return BadRequest(_response);
            // }

            // ToListAsync()
            // Executes the SQL query
            // Only matching rows are returned

            // var orders = await _db.OrderHeaders
            //                 .Include(u => u.OrderDetails)
            //                 .ThenInclude(od => od.MenuItems)
            //                 .Where(u => u.ApplicationUserId == userId)
            //                 .OrderByDescending(o => o.OrderHeaderId)
            //                 .ToListAsync();

            // _response.Result = orders;
            // _response.StatusCode = HttpStatusCode.OK;
            // return _response;

            // The short answer is: changing IQueryable to IEnumerable changes where the query runs (database vs memory), even if the code looks the same.
            IQueryable<OrderHeader> query = _db.OrderHeaders
                                    .Include(o => o.OrderDetails)
                                    .ThenInclude(od => od.MenuItems)
                                    .OrderByDescending(o => o.OrderHeaderId);

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(u => u.ApplicationUserId == userId);
            }

            var orders = await query.ToListAsync();

            _response.Result = orders;
            _response.IsSuccess = true;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpGet("{orderId:int}")]
        public async Task<ActionResult<ApiResponse>> GetOrder(int orderId)
        {
            if (orderId == 0)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages.Add("Invalid Order Id");
                return BadRequest(_response);
            }

            OrderHeader? orderHeader = await _db.OrderHeaders
                                        .Include(u => u.ApplicationUser)
                                        .Include(u => u.OrderDetails)
                                            .ThenInclude(od => od.MenuItems)
                                        .FirstOrDefaultAsync(u => u.OrderHeaderId == orderId);

            if (orderHeader is null)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.NotFound;
                _response.ErrorMessages.Add("Order Not Found");
                return NotFound(_response);
            }

            _response.Result = orderHeader;
            _response.IsSuccess = true;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpPost]
        public ActionResult<ApiResponse> CreateOrder([FromBody] OrderHeaderCreateDTO orderHeaderCreateDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    OrderHeader orderHeader = new()
                    {
                        PickUpName = orderHeaderCreateDTO.PickUpName,
                        PickUpPhoneNumber = orderHeaderCreateDTO.PickUpPhoneNumber,
                        PickUpEmail = orderHeaderCreateDTO.PickUpEmail,
                        OrderDate = DateTime.Now,
                        OrderTotal = orderHeaderCreateDTO.OrderTotal,
                        Status = SD.status_confirmed,
                        TotalItem = orderHeaderCreateDTO.TotalItem,
                        ApplicationUserId = orderHeaderCreateDTO.ApplicationUserId
                    };
                    _db.OrderHeaders.Add(orderHeader);
                    _db.SaveChanges();

                    foreach (var orderDetailDto in orderHeaderCreateDTO.OrderDetailCreateDTOs)
                    {
                        OrderDetail orderDetail = new()
                        {
                            OrderHeaderId = orderHeader.OrderHeaderId,
                            MenuItemId = orderDetailDto.MenuItemId,
                            Quantity = orderDetailDto.Quantity,
                            ItemName = orderDetailDto.ItemName,
                            Price = orderDetailDto.Price
                        };

                        _db.OrderDetails.Add(orderDetail);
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



        [HttpPut("{orderId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderId, [FromBody] OrderHeaderUpdateDTO orderHeaderUpdateDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (orderHeaderUpdateDTO.OrderHeaderId != orderId)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages.Add("Invalid Id");
                        return BadRequest(_response);
                    }

                    OrderHeader? orderHeaderFromDd = _db.OrderHeaders.FirstOrDefault(u => u.OrderHeaderId == orderId);
                    if (orderHeaderFromDd is null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.ErrorMessages.Add("Order not found");
                        return NotFound(_response);
                    }
                    if (!string.IsNullOrEmpty(orderHeaderUpdateDTO.PickUpName))
                    {
                        orderHeaderFromDd.PickUpName = orderHeaderUpdateDTO.PickUpName;
                    }

                    if (!string.IsNullOrEmpty(orderHeaderUpdateDTO.PickUpEmail))
                    {
                        orderHeaderFromDd.PickUpName = orderHeaderUpdateDTO.PickUpEmail;
                    }

                    if (!string.IsNullOrEmpty(orderHeaderUpdateDTO.PickUpPhoneNumber))
                    {
                        orderHeaderFromDd.PickUpName = orderHeaderUpdateDTO.PickUpPhoneNumber;
                    }

                    if (!string.IsNullOrEmpty(orderHeaderUpdateDTO.Status))
                    {
                        if (orderHeaderFromDd.Status.Equals(SD.status_confirmed, StringComparison.InvariantCultureIgnoreCase)
                                && orderHeaderUpdateDTO.Status.Equals(SD.status_readyForPickUp, StringComparison.InvariantCultureIgnoreCase))
                        {
                            orderHeaderFromDd.Status = SD.status_readyForPickUp;
                        }

                        if (orderHeaderFromDd.Status.Equals(SD.status_readyForPickUp, StringComparison.InvariantCultureIgnoreCase)
                                && orderHeaderUpdateDTO.Status.Equals(SD.status_completed, StringComparison.InvariantCultureIgnoreCase))
                        {
                            orderHeaderFromDd.Status = SD.status_completed;
                        }

                        if (orderHeaderFromDd.Status.Equals(SD.status_cancelled, StringComparison.InvariantCultureIgnoreCase))
                        {
                            orderHeaderFromDd.Status = SD.status_cancelled;
                        }
                    }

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
