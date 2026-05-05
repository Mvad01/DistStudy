using DistStudy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DistStudy.Controllers
{
    public class UsersController : Controller
    {
        private readonly DistContext dbContext; // контекст данных

        public UsersController(DistContext dbContext) // конструктор 
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Login() // авторизация (открытие формы)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user) // авторизация (обработка формы)
        {
            var usr = await dbContext.Users.Where(u => u.Login.Equals(user.Login) & u.Pass.Equals(user.Pass)).FirstOrDefaultAsync();
            if (usr != null)
            {
                HttpContext.Session.SetString("user_id", usr.Id.ToString());
                Session.authorized = usr;
                if (usr.Role == "lector")
                {
                    return RedirectToAction("Index", "Lectors");
                }
                else if (usr.Role == "admin")
                {
                    return RedirectToAction("Dashboard", "Users");
                }
                else
                {
                    return RedirectToAction("Index", "Students");
                }
            }
            else
            {
                if (string.IsNullOrEmpty(user.Login) & string.IsNullOrEmpty(user.Pass))
                {
                    HttpContext.Session.SetString("err", "Укажите логин и пароль!");
                }
                else
                {
                    HttpContext.Session.SetString("err", "Неверный логин или пароль!");
                }
                return RedirectToAction("Login", "Users");
            }
        }

        public IActionResult Dashboard(string searchString = "")
        {
            List<User> users;
            if (!string.IsNullOrEmpty(searchString))
            {
                users = dbContext.Users.Where(u => u.Login.ToLower().Contains(searchString.ToLower())
                || u.Role.ToLower().Contains(searchString.ToLower())).ToList();
            }
            else
            {
                users = dbContext.Users.ToList();
            }
            return View(users);
        }

        [HttpGet]
        public IActionResult Add() // добавление пользователя (открытие формы)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddUserViewModel addUserViewModel)
        // добавление пользователя (обработка формы)
        {
            if (string.IsNullOrEmpty(addUserViewModel.Login) || string.IsNullOrEmpty(addUserViewModel.Pass)
                || string.IsNullOrEmpty(addUserViewModel.Role))
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("Add", "Users");
            }
            else
            {
                var u = new User
                {
                    Role = addUserViewModel.Role,
                    Login = addUserViewModel.Login,
                    Pass = addUserViewModel.Pass
                };
                await dbContext.Users.AddAsync(u);
                await dbContext.SaveChangesAsync();
                HttpContext.Session.SetString("success", "Запись добавлена.");
                return RedirectToAction("Dashboard", "Users");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id) // изменение пользователя (открытие формы)
        {
            var user = await dbContext.Users.Where(u => u.Id == id).FirstOrDefaultAsync();
            Session.SelectedUserId = id;
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(User usr)// изменение пользователя  (обработка формы)
        {
            if (string.IsNullOrEmpty(usr.Login) || string.IsNullOrEmpty(usr.Pass) || string.IsNullOrEmpty(usr.Role))
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("EditUser", "Users", new { id = Session.SelectedUserId });
            }
            else
            {
                var editing_u = await dbContext.Users.FindAsync(usr.Id);
                if (editing_u is not null)
                {
                    editing_u.Login = usr.Login;
                    editing_u.Pass = usr.Pass;
                    editing_u.Role = usr.Role;
                    await dbContext.SaveChangesAsync();
                }
                HttpContext.Session.SetString("success", "Запись изменена.");
                return RedirectToAction("Dashboard", "Users");
            }
        }

        public async Task<IActionResult> DeleteUser(int id) // удаление пользователя
        {
            var del_u = await dbContext.Users.FindAsync(id);
            if (del_u is not null)
            {
                dbContext.Users.Remove(del_u);
                await dbContext.SaveChangesAsync();
            }
            HttpContext.Session.SetString("success", "Запись удалена.");
            return RedirectToAction("Dashboard", "Users");
        }

        public IActionResult Logout() // выход из учетной записи
        {
            HttpContext.Session.Remove("user_id");
            Session.authorized = null;
            return RedirectToAction("Login", "Users");
        }
    }
}