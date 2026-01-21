using CommunityToolkit.Mvvm.ComponentModel;
using EmployeeDetails.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ObservableModels.Pages
{
    public partial class VehiclePageObservableModel : ObservableObject
    {
        [ObservableProperty]
        private bool _showLoading = false;

        [ObservableProperty]
        private ObservableCollection<Vehicle> _vehicles = new();

        [ObservableProperty]
        private ObservableCollection<Employee> _employees = new();

        [ObservableProperty]
        private Vehicle _selectedVehicle = new();

        [ObservableProperty]
        private Vehicle _editingVehicle = new();

        [ObservableProperty]
        private string _formTitle = "➕ Add New Vehicle";
    }
}
