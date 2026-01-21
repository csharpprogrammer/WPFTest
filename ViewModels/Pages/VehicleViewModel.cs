using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeeDetails.Models;
using EmployeeDetails.ObservableModels;
using EmployeeDetails.ObservableModels.Pages;
using EmployeeDetails.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDetails.ViewModels.Pages
{
    public partial class VehicleViewModel : VehiclePageObservableModel
    {
        private readonly VehicleService _vehicleService;
        private readonly EmployeeServices _employeeService;
        private readonly DialogService _dialogService;
        public VehicleViewModel(VehicleService vehicleService, EmployeeServices employeeService, DialogService dialogService)
        {
            _vehicleService = vehicleService;
            _employeeService = employeeService;
            _dialogService = dialogService;
        }

        [RelayCommand]
        private async Task Loaded()
        {
            await LoadVehicles();
            await LoadEmployees();
        }

        [RelayCommand]
        private async Task Refresh()
        {
            await LoadVehicles();
            await LoadEmployees();
        }

        private async Task LoadVehicles()
        {
            try
            {
                ShowLoading = true;
                var vehicles = await _vehicleService.GetAllVehiclesAsync();
                Vehicles = new ObservableCollection<Vehicle>(vehicles);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Error loading vehicles: {ex.Message}","Error");
            }
            finally
            {
                ShowLoading = false;
            }
        }

        private async Task LoadEmployees()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                Employees = new ObservableCollection<Employee>(employees);
            }
            catch (Exception ex)
            { 
                _dialogService.ShowMessage($"Error loading employees: {ex.Message}", "Error");
            }
        }

        [RelayCommand]
        private void Add()
        {
            EditingVehicle = new Vehicle();
            FormTitle = "➕ Add New Vehicle";
        }

        [RelayCommand]
        private void Edit()
        {
            if (SelectedVehicle == null)
            {
                _dialogService.ShowMessage("Please select a vehicle to edit.", "Warning");
                return;
            }

            EditingVehicle = new Vehicle
            {
                Id = SelectedVehicle.Id,
                Make = SelectedVehicle.Make,
                Model = SelectedVehicle.Model,
                Year = SelectedVehicle.Year,
                LicensePlate = SelectedVehicle.LicensePlate,
                Color = SelectedVehicle.Color,
                AssignedEmployeeId = SelectedVehicle.AssignedEmployeeId
            };

            FormTitle = "Edit Vehicle";
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedVehicle == null)
            {
                _dialogService.ShowMessage("Please select a vehicle to delete.", "Warning");

                return;
            }

            var result = _dialogService.ShowConfirmation(
                $"Are you sure you want to delete vehicle: {SelectedVehicle.Make} {SelectedVehicle.Model} ({SelectedVehicle.LicensePlate})?",
                "Delete Confirmation");

            if (result)
            {
                try
                {
                    ShowLoading = true;
                    await _vehicleService.DeleteVehicleAsync(SelectedVehicle.Id);
                    _dialogService.ShowMessage("Vehicle deleted successfully!","Success");
                    await LoadVehicles();
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Error deleting vehicle: {ex.Message}", "Error");
                }
                finally
                {
                    ShowLoading = false;
                }
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            try
            {
                ShowLoading = true;

                if (EditingVehicle.Id == 0)
                {
                    await _vehicleService.AddVehicleAsync(EditingVehicle);
                    _dialogService.ShowMessage("Vehicle added successfully!", "Success");
                }
                else
                {
                    await _vehicleService.UpdateVehicleAsync(EditingVehicle);
                    _dialogService.ShowMessage("Vehicle updated successfully!", "Success");
                }

                await LoadVehicles();
                Cancel();
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Error saving vehicle: {ex.Message}", "Error");
            }
            finally
            {
                ShowLoading = false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            EditingVehicle = new Vehicle();
            FormTitle = "➕ Add New Vehicle";
            SelectedVehicle = null;
        }
    }
}