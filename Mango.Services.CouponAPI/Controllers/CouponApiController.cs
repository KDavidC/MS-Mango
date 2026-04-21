using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mango.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    public class CouponApiController : Controller
    {
        // Instancia inyectada
        private readonly AppDbContext _db;

        // Instancia Inyectada
        private readonly IMapper _mapper;

        //Instancia reutilizable dentro del controller
        private ResponseDto _response;

        
        public CouponApiController(AppDbContext db, IMapper mapper)
        {
            // DI
            _db = db;

            // DI
            _mapper = mapper;

            //Instancia manual
            _response = new ResponseDto();
        }

        [HttpGet]
        public ResponseDto Get()
        {
            try
            {
                // Recuperar información convirtiendo el objeto a list
                List<Coupon> listCoupons = new List<Coupon>();
                listCoupons = _db.coupons.ToList();

                // Recuperar data con IEnumerable
                IEnumerable<Coupon> objList = _db.coupons.ToList();

                // Realizar el mapeo con AutoMapper
                _response.Result = _mapper.Map<IEnumerable<CouponDto>>(objList);
            }
            catch (Exception ex)
            {
                _response.Result = false;
                _response.Message = ex.Message;
            }

            return _response;
        }


        //[HttpGet ("{id:int}")]
        // [Route("{id:int}")]
        [HttpGet ("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                Coupon coupon = _db.coupons.FirstOrDefault(x => x.CouponId == id);

                // Aquí obtenemos la data con IEnumerable
                /*
                IEnumerable<Coupon> objList = _db.coupons
                    .Where(x => x.CouponId == id)
                    .ToList();
                */

                return Ok(coupon);
            }
            catch (Exception ex)
            {

            }

            return null;
        }
    }
}







