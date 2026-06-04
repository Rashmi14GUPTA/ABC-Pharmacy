using ABCPharmacy.API.DTOs;
using ABCPharmacy.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _service;

        public MedicinesController(IMedicineService service)
        {
            _service = service;
        }

        // GET: api/medicines
        [HttpGet]
        public async Task<IActionResult> GetMedicines([FromQuery] string? search)
        {
            var medicines = await _service.GetMedicinesAsync(search);
            return Ok(medicines);
        }

        // POST: api/medicines
        [HttpPost]
        public async Task<IActionResult> AddMedicine([FromBody] AddMedicineRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var medicine = await _service.AddMedicineAsync(request);
            return Ok(medicine);
        }
    }
}