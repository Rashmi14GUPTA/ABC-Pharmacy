using ABCPharmacy.API.DTOs;
using ABCPharmacy.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController
        : ControllerBase
    {
        private readonly ISalesService _service;

        public SalesController(ISalesService service)
        {
            _service = service;
        }

        // GET api/Sales
        [HttpGet]
        public async Task<IActionResult> GetSales()
        {
            var sales = await _service.GetSalesAsync();

            return Ok(sales);
        }

        // POST api/Sales
        [HttpPost]
        public async Task<IActionResult> SellMedicine([FromBody] SellMedicineRequestDto request)
        {
            var result = await _service.SellMedicineAsync(request);

            return Ok(result);
        }
    }
}