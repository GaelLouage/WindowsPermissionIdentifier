using System.IO;
using System.Security.AccessControl;
using WindowsPermissionIdentifier.Models;

namespace WindowsPermissionIdentifier.Services.Interfaces
{
    public interface IPermissionService
    {
        void ChangePermission(FileInfo fileInfo, string userName, FileSystemRights rights, AccessControlType controlType);
        List<FileSystemAccessRule> GetPermissionInfo(FileInfo fileInfo, string userName);
        List<UserEntity> GetUsers();
    }
}