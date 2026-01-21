using CommunityToolkit.Mvvm.ComponentModel;
using EmployeeDetails.Helpers;
using EmployeeDetails.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ObservableModels.Pages
{
    public partial class OMVehicle : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _make = string.Empty;

        [ObservableProperty]
        private string _model = string.Empty;

        [ObservableProperty]
        private int _year;

        [ObservableProperty]
        private string _licensePlate = string.Empty;

        [ObservableProperty]
        private string _color = string.Empty;

        [ObservableProperty]
        private int? _assignedEmployeeId;

        [ObservableProperty]
        private Employee _assignedEmployee;

        public string VehicleInfo => $"{Year} {Make} {Model}";

        public OMVehicle()
        {
            Year = DateTime.Now.Year;
        }

        // Constructor to create ObservableModel from Model
        public OMVehicle(Vehicle vehicle)
        {
            if (vehicle != null)
            {
                ObjectMapper.MapInto(vehicle, this);
            }
        }

        // Convert ObservableModel back to Model for Service layer
        public Vehicle ToModel()
        {
            return ObjectMapper.Map<OMVehicle, Vehicle>(this);
        }

        // Update this ObservableModel from another
        public void UpdateFrom(OMVehicle source)
        {
            ObjectMapper.MapInto(source, this);
        }
    }
}
