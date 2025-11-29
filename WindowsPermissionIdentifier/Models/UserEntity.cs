using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsPermissionIdentifier.Models
{
    public class UserEntity
    {
        private string _userName;
        
        public UserEntity(string userName)
        {
            UserName = userName;
        }
        public string UserName { get => _userName; set => _userName = value; }
    }
}