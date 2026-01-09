using Microsoft.AspNetCore.Mvc;
using StudentMVCApp.Models;

namespace StudentMVCApp.Controllers
{
    public class StudentController : Controller
    {

        private readonly StudentDbContext db;

        public StudentController(StudentDbContext context)
        {
            db = context;
        }


        public IActionResult Index()
        {
            var studlist = db.Students.ToList(); 
            return View(studlist);
        }
       
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentValidate st)
        {
            var check = db.Students.Any(c => c.Email.ToLower() == st.Email.Trim().ToLower());
            if(check)
            {
                ModelState.AddModelError("Email", "Email already exists");
            }
            if (!ModelState.IsValid)
            {
                return View(st);
            }

            var student = new Student
            {
                Name = st.Name,
                Email = st.Email,
                Age = st.Age
            };
            db.Students.Add(student);
            db.SaveChanges();
            TempData["msg"] = "Student Created Successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var st = db.Students.FirstOrDefault(x => x.Id == id);

            var model = new StudentValidate
            {
                Id = st.Id,
                Name = st.Name,
                Email = st.Email,
                Age = st.Age
            };

            return View(model);
       
        }

        [HttpPost]

        public IActionResult Edit(StudentValidate stud)
        {

            var student = db.Students.FirstOrDefault(x => x.Id == stud.Id);


            if (student == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(stud);
            }

            student.Name = stud.Name;
            student.Email = stud.Email;
            student.Age = stud.Age;
            db.Students.Update(student);
            db.SaveChanges();
            TempData["msg"] = "Student Updated Successfully";
            return RedirectToAction("Index");

        }

        public IActionResult Delete(int id)
        {
            var st = db.Students.Find(id);
            if (st != null) {
                db.Students.Remove(st);
                db.SaveChanges();
               TempData["msg"] = "Student Deleted Successfully";
            }
            return RedirectToAction("Index");
        }

    }
}
