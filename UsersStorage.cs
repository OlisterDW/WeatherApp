using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WeatherApp
{
    internal class UsersStorage
    {
        private const string path = "Users.json";

        public User GetSignInUser()
        {
            var users = GetAllUsers();
            return users.FirstOrDefault(x => x.IsSignIn);
        }

        public void Add(User user)
        {
            var users = GetAllUsers();
            var existingUser = users.FirstOrDefault(x => x.Login == user.Login);
            if (existingUser == null)
            {
                users.Add(user);
            }
            else
            {
                int index = users.FindIndex(x=> x.Login == existingUser.Login);
                users[index] = user;
            }

            FileProvider.Save(users, path);
        }

        public List<User> GetAllUsers()
        {
            return FileProvider.Load<List<User>>(path) ?? new List<User>();
        }

        public void SignOut()
        {
            var signInUser = GetSignInUser();
            if (signInUser != null)
            {
                var users = GetAllUsers();
                var existingUser = users.FirstOrDefault(x => x.Login == signInUser.Login && x.Password == signInUser.Password);
                existingUser.IsSignIn = false;
                FileProvider.Save(users, path);
            }
        }

        public bool SignIn(User user)
        {
            var existingUser = GetAllUsers().FirstOrDefault(x => x.Login == user.Login);
            if (existingUser == null)
            {
                MessageBox.Show("Такого пользователя не существует");
                return false;
            }
            else if (existingUser != null && existingUser.Password != user.Password)
            {
                MessageBox.Show("Неверный пароль!");
                return false;
            }
            Add(user);
            return true;
        }
    }
}
