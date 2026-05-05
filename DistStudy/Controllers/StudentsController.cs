using DistStudy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace DistStudy.Controllers
{
    public class StudentsController : Controller
    {
        private readonly DistContext dbContext; // контекст данных
        public Question CurrentQuestion { get; set; }
        public List<Answer> Answers { get; set; }
        public List<int> QIds { get; set; }

        public StudentsController(DistContext dbContext) // конструктор 
        {
            this.dbContext = dbContext;
            QIds = new List<int>();
            
        }

        public IActionResult Index()
        {
            List<TestTheme> my_tests = dbContext.TestThemes.Include("Discipline").Include("Users").Where(t=>t.Users.Any(u=>u.Id == Session.authorized.Id)).ToList();             
            return View(my_tests);
        }

        [HttpGet]
        public IActionResult StartTest(int id)
        {
            if (HttpContext.Session.GetString("started") == null | HttpContext.Session.GetString("started") == "")
            {
                QIds.Clear();
                HttpContext.Session.SetString("started", "1");
                HttpContext.Session.SetString("tid", id.ToString());
                CurrentQuestion = GetQuestionForTest(id);
                Answers = dbContext.Answers.Include("Question").Where(a=>a.Question.Id == CurrentQuestion.Id).ToList();
                QIds.Add(CurrentQuestion.Id);
                HttpContext.Session.SetString("number", "1");
            }
            else
            {
                int number = int.Parse(HttpContext.Session.GetString("number"));
                if (number >= 5)
                {
                    TestTheme testTheme = dbContext.TestThemes.Find(int.Parse(HttpContext.Session.GetString("tid")));
                    var user = dbContext.Users.Find(Session.authorized.Id);
                    Attempt attempt = new Attempt
                    { 
                        Student = user,
                        Mark = int.Parse(HttpContext.Session.GetString("points")),
                        TestDate = DateTime.Now,
                        TestTheme = testTheme
                    };

                    dbContext.Attempts.Add(attempt);
                    dbContext.SaveChanges();
                    HttpContext.Session.SetString("started", "");
                    HttpContext.Session.SetString("points", "");
                    HttpContext.Session.SetString("number", "");
                    return RedirectToAction("ShowResult", new { id = attempt.Id });   
                }
                else
                {
                    while(true)
                    {
                        CurrentQuestion = GetQuestionForTest(id);
                        if(QIds.Contains(CurrentQuestion.Id))
                        {
                            continue;
                        }
                        else
                        {
                            Answers = dbContext.Answers.Include("Question").Where(a => a.Question.Id == CurrentQuestion.Id).ToList();
                            int _number = int.Parse(HttpContext.Session.GetString("number"));
                            _number++;
                            HttpContext.Session.SetString("number", _number.ToString());
                            QIds.Add(CurrentQuestion.Id);
                            break;
                        }
                    }
                }
            }
            var vm = new TestingViewModel
            {
                Answers = Answers,
                CurrentQuestion = CurrentQuestion
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult GetAnswer()
        {
            string selectedAnswer = Request.Form["ansv"];
            var ans = dbContext.Answers.Find(int.Parse(selectedAnswer));
            int points;

            if (HttpContext.Session.GetString("points") == null)
            {
                points = 0;
            }
            else
            {
                points = int.Parse(HttpContext.Session.GetString("points"));
            }
            if (ans.Status)
            {
                points++;
            }
            HttpContext.Session.SetString("points", points.ToString());

            int tid = int.Parse(HttpContext.Session.GetString("tid"));

            return RedirectToAction("StartTest", new { id = tid });
        }

        private Question GetQuestionForTest(int tid)
        {
            var question = dbContext.Questions.FromSql($"SELECT TOP 1 * FROM Questions WHERE TestThemeId = {tid} ORDER BY NEWID()").ToList();
            return question.FirstOrDefault();
        }

        public IActionResult ShowResult(int id)
        {
            Attempt attempt = dbContext.Attempts.Include("Student").Include("TestTheme").Where(a => a.Id == id).FirstOrDefault();
            return View(attempt);
        }

        public async Task<IActionResult> ShowAttempts(int id)
        {
            int sid = 0;
            var user = dbContext.Users.Find(Session.authorized.Id);
            sid = user.Id;
            var attempts = dbContext.Attempts.Include("Student").Include("TestTheme").Where(a => a.Student.Id == sid & a.TestTheme.Id == id).OrderByDescending(a => a.TestDate).ToList();
            return View(attempts);
        }
    }
}
