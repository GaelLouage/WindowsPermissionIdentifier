using Microsoft.Win32;
using System.IO;
using System.Security.AccessControl;
using System.Windows;
using WindowsPermissionIdentifier.Helpers;
using WindowsPermissionIdentifier.Models;
using WindowsPermissionIdentifier.Services.Classes;
using WindowsPermissionIdentifier.Services.Interfaces;


namespace WindowsPermissionIdentifier
{
    public partial class MainWindow : Window
    {
        private string _filePath;
        private FileInfo _fileInfo;
        private UserEntity _user;
        private readonly IPermissionService _permissionService;

        public MainWindow(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        public MainWindow() : this(new PermissionService())
        {
            InitializeComponent();
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            var permissions = Enum
                .GetValues(typeof(FileSystemRights))
                .Cast<FileSystemRights>()
                .ToList();
            cmbAccessControlType.ItemsSource = permissions;

            var users = _permissionService.GetUsers();
            if (users is null)
            {
                MessageBox.Show("No users found on this system.");
                return;
            }
            if (users is not null && users.Count > 0)
            {
                cmbUsers.ItemsSource = _permissionService.GetUsers();
            }
        }
        private void SelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a file",
                Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt",
                InitialDirectory = @"C:\"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                SelectedFileTextBox.Text = openFileDialog.FileName;
                _filePath = openFileDialog.FileName;
                SelectedFileTextBox.Text = _filePath;
                _fileInfo = new FileInfo(_filePath);
            }
        }

        private void PermissionCheck_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_filePath))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }

            if (cmbUsers.SelectedItem is UserEntity user)
            {
                UpdatePermission(user);
            }
        }

        private void btnSetPermission_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FileSystemRights fs;
                UserEntity user;
                (bool IsValid, string Message) = ValidationHelpers.IsValidPermissionValidation(out fs, cmbUsers, cmbAccessControlType, _filePath, out user);

                if (!IsValid)
                {
                    MessageBox.Show(Message);
                    return;
                }

                _permissionService.ChangePermission(_fileInfo, user.UserName, fs, AccessControlType.Allow);
                UpdatePermission(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
        private void UpdatePermission(UserEntity user)
        {
            try
            {
                _fileInfo = new FileInfo(_filePath);
                var permissions = _permissionService.GetPermissionInfo(_fileInfo, user.UserName);
                if (permissions is null || permissions.Count == 0)
                {
                    MessageBox.Show($"{user.UserName} has no permissions on this file.");
                    return;
                }
                lbUserPermissionIdentifier.ItemsSource = permissions;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
