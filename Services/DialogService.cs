using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace EmployeeDetails.Services
{
    public class DialogService 
    {
        public void ShowMessage(string message, string title)
        {
           MessageBox.Show(message, title);

        }
        public bool ShowConfirmation(string message, string title)
        {
            var result = MessageBox.Show(message, title,
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}
