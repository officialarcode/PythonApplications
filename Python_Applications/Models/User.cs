using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Python_Applications.Models
{
    public class User
    {
        public int ID {  get; set; } // Идентификатор
        public string Firstmame { get; set; } // Имя 
        public string Lastname { get; set; } // Фамилия
        public int Age { get; set; } // Возраст
        public int Number_Class { get; set; } // Номер класса ученика
        public string Email { get; set; } // Электронная почта
        public string Username { get; set; } // Имя пользователя 
        public string Password { get; set; } // Пароль
        public DateTime Created_At { get; set; } // Дата и время регистрации аккаунта
        public DateTime? LastLogin {  get; set; }


        public User() { }

        public User(string firstname, string lastname, int age, int number_Class, string email, string username, string password, DateTime created_at)
        {
            Firstmame = firstname;
            Lastname = lastname;
            Age = age;
            Number_Class = number_Class;
            Email = email;
            Username = username;
            Password = password;
            Created_At = created_at;
        }

    }
}
