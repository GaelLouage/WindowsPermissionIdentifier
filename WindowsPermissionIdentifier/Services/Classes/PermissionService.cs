using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using WindowsPermissionIdentifier.Models;
using WindowsPermissionIdentifier.Services.Interfaces;

namespace WindowsPermissionIdentifier.Services.Classes
{
    public class PermissionService : IPermissionService
    {


        public List<UserEntity> GetUsers()
        {
            var users = new List<UserEntity>();
            string query = "SELECT * FROM Win32_UserAccount WHERE LocalAccount=True";
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);

            foreach (var user in searcher.Get())
            {
                users.Add(new UserEntity($"{user["Name"]}"));
            }
            return users;
        }
        public List<FileSystemAccessRule> GetPermissionInfo(FileInfo fileInfo, string userName)
        {
            return fileInfo.GetAccessControl(AccessControlSections.Access)
                .GetAccessRules(includeExplicit: true,
                                includeInherited: true,
                                targetType: typeof(NTAccount))
                .OfType<FileSystemAccessRule>()
                .Where(r =>
                    r.IdentityReference.Value.Equals(userName, StringComparison.OrdinalIgnoreCase) ||
                    r.IdentityReference.Value.EndsWith("\\" + userName, StringComparison.OrdinalIgnoreCase)
                )
                .ToList() ?? new List<FileSystemAccessRule>();
        }

        public void ChangePermission(FileInfo fileInfo, string userName, FileSystemRights rights, AccessControlType controlType)
        {
            FileSecurity fileSecurity = fileInfo.GetAccessControl(AccessControlSections.Access);
            fileSecurity.SetAccessRule(new FileSystemAccessRule(userName,
                                                                rights,
                                                                controlType));
            fileInfo.SetAccessControl(fileSecurity);
        }
    }
}
