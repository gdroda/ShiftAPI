using Microsoft.AspNetCore.Mvc;
using ShiftAPI.Models;
using ShiftAPI.Services;

namespace ShiftAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftsController: ControllerBase
    {
        private readonly IShiftService _shiftService;

        public ShiftsController(IShiftService shiftService)
        {
            _shiftService = shiftService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Shift>>> GetAllShifts()
        {
            return Ok(await _shiftService.GetAllShifts());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Shift>> GetShiftById(int id)
        {
            var result = await _shiftService.GetShiftById(id);
            if (result == null) return NotFound();
            else return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Shift>> CreateShift(Shift shift)
        {
            return Ok(await _shiftService.CreateShift(shift));
        }
    }
}
