using System.Net;
using Fusion_API.Data;
using Fusion_API.Dtos;
using Fusion_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fusion_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderDetailController(ApplicationDbContext db)
        {
            _db = db;
            _response = new ApiResponse();
        }


        [HttpPut("{orderDetailId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderDetailId, [FromBody] OrderDetailsUpdateDTO orderDetailsUpdateDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (orderDetailsUpdateDTO.OrderDetailId != orderDetailId)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.BadRequest;
                        _response.ErrorMessages.Add("Invalid Id");
                        return BadRequest(_response);
                    }

                    OrderDetail? orderDetailFromDB = _db.OrderDetails.FirstOrDefault(u => u.OrderDetailId == orderDetailId);
                    if (orderDetailFromDB is null)
                    {
                        _response.IsSuccess = false;
                        _response.StatusCode = HttpStatusCode.NotFound;
                        _response.ErrorMessages.Add("Order not found");
                        return NotFound(_response);
                    }
                    orderDetailFromDB.Rating = orderDetailsUpdateDTO.Rating;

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
