using CommunityToolkit.Mvvm.Input;
using EmployeeDetails.Helpers;
using EmployeeDetails.ObservableModels;
using EmployeeDetails.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDetails.ViewModels.Pages
{
    public partial  class EmployeeViewModel : EmployeePageObservableModel
    {
        private readonly EmployeeServices _employeeService;
        private readonly DialogService _dialogService;

        public EmployeeViewModel(EmployeeServices employeeService, DialogService dialogService)
        {
            _employeeService = employeeService;
            _dialogService = dialogService;

            RelayCommandObserver.Observe(this).Property(x => FormTitle).Commands(EditCommand);
            RelayCommandObserver.Observe(this).Property(x => SelectedEmployee).Commands(EditCommand);
            RelayCommandObserver.Observe(this).Property(x => SelectedEmployee).Commands(DeleteCommand);
            RelayCommandObserver.Observe(this).Object(x => x.EditingEmployee).ObserveAllProperties(SaveCommand);
        }
        [RelayCommand]
        private void Loaded()
        {
            LoadEmployees();
            InitializeNewEmployee();
        }
        [RelayCommand]
        private void Add()
        {
            InitializeNewEmployee();
        }
        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void Edit()
        {
            if (SelectedEmployee != null)
            {
                // Create a copy for editing (don't modify original)
                EditingEmployee = new OMEmployee(SelectedEmployee.ToModel());
                IsEditMode = true;
            }
        }
        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Delete()
        {
            if (SelectedEmployee != null)
            {
                var result = _dialogService.ShowConfirmation(
                    $"Are you sure you want to delete {SelectedEmployee.FullName}?",
                    "Confirm Delete"
                  );

                if (!result) return;

                ShowLoading = true;

                // Delete from service
                await _employeeService.DeleteEmployeeAsync(SelectedEmployee.Id);

                // Remove from UI collection
                Employees.Remove(SelectedEmployee);
                SelectedEmployee = null;

                ShowLoading = false;

                _dialogService.ShowMessage("Employee deleted successfully!", "Success");

            }
        }
        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task Save()
        {
            ShowLoading = true;
            // Convert to Model for service layer
            var employeeModel = EditingEmployee.ToModel();

            if (IsEditMode)
            {
                // Update existing employee
                await _employeeService.UpdateEmployeeAsync(employeeModel);

                // Update in UI collection
                var existing = Employees.FirstOrDefault(e => e.Id == EditingEmployee.Id);
                if (existing != null)
                {
                    existing.UpdateFrom(EditingEmployee);
                }

                _dialogService.ShowMessage("Employee updated successfully!", "Success");

            }
            else
            {
                // Add new employee
                await _employeeService.AddEmployeeAsync(employeeModel);

                // Add to UI collection
                var newObservable = new OMEmployee(employeeModel);
                Employees.Add(newObservable);

                _dialogService.ShowMessage("Employee added successfully!", "Success");
            }

            ShowLoading = false;
            InitializeNewEmployee();
        }
        [RelayCommand]
        private void Cancel()
        {
            InitializeNewEmployee();
        }
        [RelayCommand]
        private void Refresh()
        {
            LoadEmployees();
            _dialogService.ShowMessage("Employee list refreshed!", "Info");
        }
        private bool CanEditOrDelete()
        {
            return SelectedEmployee != null;
        }
        private bool CanSave()
        {

            return EditingEmployee != null &&
                   !string.IsNullOrWhiteSpace(EditingEmployee.FirstName) &&
                   !string.IsNullOrWhiteSpace(EditingEmployee.LastName) &&
                   !string.IsNullOrWhiteSpace(EditingEmployee.Email) &&
                   !string.IsNullOrWhiteSpace(EditingEmployee.Department);
        }
        private async void LoadEmployees()
        {
            ShowLoading = true;

            // Get data from service
            var employeeModels = await _employeeService.GetAllEmployeesAsync();

            // Convert to ObservableModels for UI
            var observableEmployees = employeeModels
                .Select(e => new OMEmployee(e))
                .ToList();

            // Update UI collection
            Employees = new ObservableCollection<OMEmployee>(observableEmployees);

            ShowLoading = false;
        }
        private void InitializeNewEmployee()
        {
            EditingEmployee = new OMEmployee();
            IsEditMode = false;
            SelectedEmployee = null;
        }
    }
}
