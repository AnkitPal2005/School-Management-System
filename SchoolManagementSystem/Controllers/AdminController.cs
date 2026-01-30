using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Repositories;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ITeacherRepository _teacherRepo;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(UserManager<IdentityUser> userManager, ITeacherRepository teacherRepo)
        {
            _userManager = userManager;
            _teacherRepo = teacherRepo;

        }

        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddTeacher()
        {
            return PartialView("AddTeacher");
        }

        [HttpPost]
        public async Task<IActionResult> AddTeacher(string email, string password, string fullname, string phone)
        {
            var user = new IdentityUser
            {
                UserName = email,
                Email = email
            };
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                string errors = "";

                foreach (var error in result.Errors)
                {
                    errors += error.Description + " | ";
                }

                return Content(errors);
            }
            await _userManager.AddToRoleAsync(user, "Teacher");
            Teacher teacher = new Teacher
            {
                UserId = user.Id,
                FullName = fullname,
                Phone = phone
            };
            _teacherRepo.AddTeacher(teacher);
            return Content("Teacher Identity + Role + Profile Created Successfully");

        }
        [HttpGet]
        public IActionResult GetTeacherCount()
        {
            int count = _teacherRepo.GetTeacherCount();
            return Json(count);

        }
        [HttpGet]
        public IActionResult LoadTeachers()
        {
            var teachers = _teacherRepo.GetAllTeachers();
            return View("LoadTeachers",teachers);
        }
        [HttpGet]
        public IActionResult DeleteTeacher(int id)
        {
            _teacherRepo.DeleteTeacher(id);
            return RedirectToAction("LoadTeachers");
        }
        [HttpGet]
        public IActionResult EditTeacher(int id)
        {
            var teacher = _teacherRepo.GetTeacherById(id);
            return PartialView("EditTeacher", teacher);
        }
        [HttpPost]
        public IActionResult EditTeacher(Teacher teacher)
        {
            _teacherRepo.UpdateTeacher(teacher);
            return RedirectToAction("LoadTeachers");
        }
        public IActionResult Students()
        {
            return View("StudentList");
        }
    }
}

