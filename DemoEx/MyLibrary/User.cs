using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class User
    {
        public int Id { get; set; }
        public string Role { get; set; }      // "Администратор", "Менеджер", "Авторизированный клиент", "Гость"
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public bool IsAdmin => Role == "Администратор";
        public bool IsManager => Role == "Менеджер";
        public bool IsAuthorizedCustomer => Role == "Авторизированный клиент";
        public bool IsGuest => Role == "Гость";
    }
}
