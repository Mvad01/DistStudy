using DistStudy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DistStudy.Controllers
{
    public class LectorsController : Controller
    {
        private readonly DistContext dbContext; // контекст данных

        public LectorsController(DistContext dbContext) // конструктор 
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index(string searchString = "")
        {
            List<Discipline> disciplines;
            if (!string.IsNullOrEmpty(searchString))
            {
                disciplines = dbContext.Disciplines.Where(u => u.Title.ToLower().Contains(searchString.ToLower())).ToList();
            }
            else
            {
                disciplines = dbContext.Disciplines.ToList();
            }
            return View(disciplines);
        }

        public IActionResult ShowTests(string searchString = "")
        {
            List<TestTheme> tests;
            if (!string.IsNullOrEmpty(searchString))
            {
                tests = dbContext.TestThemes.Include("Discipline").Where(t => t.Title.ToLower().Contains(searchString.ToLower())).ToList();
            }
            else
            {
                tests = dbContext.TestThemes.Include("Discipline").ToList();
            }
            return View(tests);
        }

        [HttpGet]
        public IActionResult Add() // добавление 
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddDisViewModel addDisViewModel)
        // добавление пользователя (обработка формы)
        {
            if (string.IsNullOrEmpty(addDisViewModel.Title))
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("Add", "Lectors");
            }
            else
            {
                var dis = new Discipline
                {
                    Title = addDisViewModel.Title,                    
                };
                await dbContext.Disciplines.AddAsync(dis);
                await dbContext.SaveChangesAsync();
                HttpContext.Session.SetString("success", "Запись добавлена.");
                return RedirectToAction("Index", "Lectors");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditDis(int id) // изменение 
        {
            var dis = dbContext.Disciplines.Where(d => d.Id == id).FirstOrDefault();
            Session.SelectedUserId = id;
            return View(dis);
        }

        [HttpPost]
        public async Task<IActionResult> EditDis(Discipline dis)// изменение 
        {
            if (string.IsNullOrEmpty(dis.Title))
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("EditDis", "Lectors", new { id = Session.SelectedDisId });
            }
            else
            {
                var editing_d = await dbContext.Disciplines.FindAsync(dis.Id);
                if (editing_d is not null)
                {
                    editing_d.Title = dis.Title;                    
                    await dbContext.SaveChangesAsync();
                }
                HttpContext.Session.SetString("success", "Запись изменена.");
                return RedirectToAction("Index", "Lectors");
            }
        }

        public async Task<IActionResult> DeleteDis(int id) // удаление 
        {
            var del_d = await dbContext.Disciplines.FindAsync(id);
            if (del_d is not null)
            {
                dbContext.Disciplines.Remove(del_d);
                await dbContext.SaveChangesAsync();
            }
            HttpContext.Session.SetString("success", "Запись удалена.");
            return RedirectToAction("Index", "Lectors");
        }

        [HttpGet]
        public IActionResult AddTest() // добавление 
        {
            var disciplines = dbContext.Disciplines.ToList();
            AddTestViewModel addTestViewModel = new AddTestViewModel
            {
                Disciplines = disciplines
            };            
            return View(addTestViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddTest(AddTestViewModel addTestViewModel)
        // добавление пользователя (обработка формы)
        {
            if (string.IsNullOrEmpty(addTestViewModel.Title) || addTestViewModel.Discipline == null)
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("AddTest", "Lectors");
            }
            else
            {
                var dis = dbContext.Disciplines.Find(addTestViewModel.Discipline.Id);
                var ttest = new TestTheme
                {
                    Title = addTestViewModel.Title,
                    Discipline = dis
                };
                await dbContext.TestThemes.AddAsync(ttest);
                await dbContext.SaveChangesAsync();
                HttpContext.Session.SetString("success", "Запись добавлена.");
                return RedirectToAction("ShowTests", "Lectors");
            }
        }

        public async Task<IActionResult> DeleteTest(int id) // удаление 
        {
            var del_test = await dbContext.TestThemes.FindAsync(id);
            if (del_test is not null)
            {
                var questions = dbContext.Questions.Include("TestTheme").Where(q=>q.TestTheme.Id == id);
                if (questions.Any())
                {
                    HttpContext.Session.SetString("success", "Нельзя удалить тест с вопросами!");
                    return RedirectToAction("ShowTests", "Lectors");
                }
                else
                {
                    dbContext.TestThemes.Remove(del_test);
                    await dbContext.SaveChangesAsync();
                    HttpContext.Session.SetString("success", "Запись удалена.");
                    return RedirectToAction("ShowTests", "Lectors");
                }                
            }
            else
            {
                HttpContext.Session.SetString("success", "Ошибка. Запись не найдена!");
                return RedirectToAction("ShowTests", "Lectors");
            }
        }

        public IActionResult ShowQA(int id)
        {
            List<Question> questions = dbContext.Questions.Include("TestTheme").Where(q => q.TestTheme.Id == id).ToList();
            List<Answer> answers = dbContext.Answers.Include("Question").ToList();
            HttpContext.Session.SetString("tid", id.ToString());
            var vm = new QAViewModel
            {
                Questions = questions,
                Answers = answers,
                TestId = id
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult AddQuestion() // добавление 
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddQuestion(AddQuestionViewModel addQuestionViewModel)
        // добавление 
        {
            if (string.IsNullOrEmpty(addQuestionViewModel.QText) || string.IsNullOrEmpty(addQuestionViewModel.AnswerRight) || string.IsNullOrEmpty(addQuestionViewModel.AnswerWrong) || string.IsNullOrEmpty(addQuestionViewModel.AnswerWrong2))
            {
                HttpContext.Session.SetString("err", "Заполните все поля!");
                return RedirectToAction("AddQuestion", "Lectors");
            }
            else
            {
                int _id = int.Parse(HttpContext.Session.GetString("tid"));
                TestTheme testTheme = dbContext.TestThemes.Find(_id);
                Question question = new Question
                { 
                    QText = addQuestionViewModel.QText,
                    TestTheme = testTheme
                };
                dbContext.Questions.Add(question);
                dbContext.SaveChanges();

                Answer right = new Answer
                {
                    AText = addQuestionViewModel.AnswerRight,
                    Question = question,
                    Status = true
                };

                dbContext.Answers.Add(right);
                dbContext.SaveChanges();

                Answer wrong = new Answer
                {
                    AText = addQuestionViewModel.AnswerWrong,
                    Question = question,
                    Status = false
                };

                dbContext.Answers.Add(wrong);
                dbContext.SaveChanges();

                Answer wrong2 = new Answer
                {
                    AText = addQuestionViewModel.AnswerWrong2,
                    Question = question,
                    Status = false
                };

                dbContext.Answers.Add(wrong2);
                dbContext.SaveChanges();


                HttpContext.Session.SetString("success", "Запись добавлена.");
                return RedirectToAction("ShowTests", "Lectors");
            }
        }

        public async Task<IActionResult> DeleteQuestion(int id) // удаление 
        {
            var del_q = await dbContext.Questions.FindAsync(id);
            if (del_q is not null)
            {
                var ans = await dbContext.Answers.FindAsync(del_q.Id);
                dbContext.Answers.RemoveRange(ans);
                dbContext.SaveChanges();
                
                dbContext.Questions.Remove(del_q);
                await dbContext.SaveChangesAsync();
            }
            HttpContext.Session.SetString("success", "Запись удалена.");
            return RedirectToAction("ShowTests", "Lectors");
        }

        [HttpGet]
        public IActionResult ShowStudents(int id)
        {
            TestTheme testTheme = dbContext.TestThemes.Include("Users").Where(t=>t.Id == id).FirstOrDefault();
            HttpContext.Session.SetString("tid", id.ToString());
            var users = dbContext.Users.Where(u=>u.Role == "student").ToList();
            var vm = new AddStudentViewModel
            {
                TestTheme = testTheme,
                Students = users
            }; 
            return View(vm);
        }

        [HttpPost]
        public IActionResult ShowStudents(AddStudentViewModel addStudentViewModel)
        {
            int _id = int.Parse(HttpContext.Session.GetString("tid"));
            TestTheme testTheme = dbContext.TestThemes.Include("Users").Where(t=>t.Id == _id).FirstOrDefault();
            var user = dbContext.Users.Find(addStudentViewModel.User.Id);
            testTheme.Users.Add(user);
            dbContext.SaveChanges();
            HttpContext.Session.SetString("success", "Запись добавлена.");
            return RedirectToAction("ShowTests", "Lectors");
        }

        public async Task<IActionResult> CancelStudent(int id) // удаление 
        {
            int _id = int.Parse(HttpContext.Session.GetString("tid"));
            TestTheme testTheme = dbContext.TestThemes.Include("Users").Where(t => t.Id == _id).FirstOrDefault();
            var user = dbContext.Users.Find(id);
            testTheme.Users.Remove(user);
            dbContext.SaveChanges();
            HttpContext.Session.SetString("success", "Запись удалена");
            return RedirectToAction("ShowTests", "Lectors");            
        }

        public async Task<IActionResult> ShowAttempts(int id, int tid)
        {
            var attempts = dbContext.Attempts.Include("Student").Include("TestTheme").Where(a=>a.Student.Id == id & a.TestTheme.Id == tid).OrderByDescending(a=>a.TestDate).ToList();
            return View(attempts);
        }
    }
}