using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ShiftAPI.Data;
using ShiftAPI.Models;

namespace ShiftAPI.Services
{
    public interface IShiftService
    {
        public Task<List<Shift>> GetAllShifts();
        public Task<Shift?> GetShiftById(int id);
        public Task<Shift> CreateShift(Shift shift);
    }

    public class ShiftServices : IShiftService
    {
        private readonly ShiftsDBContext _shiftsDBContext;
        public ShiftServices(ShiftsDBContext shiftsDBContext)
        {
            _shiftsDBContext = shiftsDBContext;
        }

        public async Task<Shift> CreateShift(Shift shift)
        {
            var shiftToCreate = _shiftsDBContext.Add(shift);
            await _shiftsDBContext.SaveChangesAsync();
            return shiftToCreate.Entity;
        }

        public async Task<Shift?> GetShiftById(int id)
        {
            var shiftToFind = await _shiftsDBContext.Shifts.FindAsync(id);
            return shiftToFind;
        }

        public async Task<List<Shift>> GetAllShifts()
        {
            try
            {
                var a = await _shiftsDBContext.Shifts.ToListAsync();
                return a;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error : {ex}");
                throw;
            }
            
        }
    }
}
