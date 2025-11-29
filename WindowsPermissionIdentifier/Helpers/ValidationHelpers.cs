using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using WindowsPermissionIdentifier.Models;

namespace WindowsPermissionIdentifier.Helpers
{
    public static class ValidationHelpers
    {
        public static (bool IsValid, string Message) IsValidPermissionValidation(
            out FileSystemRights fs, 
            ComboBox cmbUsers,
            ComboBox cmbAccessControlType, 
            string filePath, 
            out UserEntity user)
        {
            fs = default;
            user = default;

            if (cmbUsers.SelectedItem is not UserEntity userEntity)
            {
                return (false, "No user selected.");
            }

            if (cmbAccessControlType.SelectedItem is not FileSystemRights selectedRights)
            {
                return (false, "FileSystemRights required.");
            }

            if (string.IsNullOrEmpty(filePath))
            {
                return (false, "File path required.");
            }

            user = userEntity;
            fs = selectedRights;

            return (true, "OK");
        }
    }
}
