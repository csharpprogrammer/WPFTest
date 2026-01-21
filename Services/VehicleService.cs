using EmployeeDetails.Data;
using EmployeeDetails.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace EmployeeDetails.Services
{
    public class VehicleService
    {
        private readonly ApplicationDbContext _context;

        public VehicleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            return await _context.Vehicles
                .Include(v => v.AssignedEmployee)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Vehicle?> GetVehicleByIdAsync(int id)
        {
            return await _context.Vehicles
                .Include(v => v.AssignedEmployee)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<int> AddVehicleAsync(Vehicle vehicle)
        {
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return vehicle.Id;
        }

        public async Task<bool> UpdateVehicleAsync(Vehicle vehicle)
        {
            Vehicle? vehicleToUpdate = await _context.Vehicles.FirstOrDefaultAsync(x => x.Id == vehicle.Id);
            if (vehicleToUpdate != null)
            {
                vehicleToUpdate.Make = vehicle.Make;
                vehicleToUpdate.Model = vehicle.Model;
                vehicleToUpdate.Year = vehicle.Year;
                vehicleToUpdate.LicensePlate = vehicle.LicensePlate;
                vehicleToUpdate.Color = vehicle.Color;
                vehicleToUpdate.AssignedEmployeeId = vehicle.AssignedEmployeeId;

                _context.Vehicles.Update(vehicleToUpdate);
                await _context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<bool> DeleteVehicleAsync(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
