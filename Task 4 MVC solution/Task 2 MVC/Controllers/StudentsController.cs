using Microsoft.AspNetCore.Mvc;
using Task_2_MVC.Models;
using Task_2_MVC.ViewModel;

namespace Task_2_MVC.Controllers
{
    public class StudentsController : Controller
    {
        StudentsBL studentsBL = new StudentsBL();
        DepartmentsBL departmentsBL = new DepartmentsBL();
        public IActionResult ShowAll()
        {
            List<Students> StudentsList = studentsBL.ShowAll();
            return View("ShowAll", StudentsList);
        }

        public IActionResult ShowDetails(int id)
        {
            Students Student = studentsBL.ShowDetails(id);
            return View("ShowDetails", Student);
        }


        public IActionResult Add()
        {
            var StudentDepartmentVM = new StuDeptViewModel()
            {
                DeptList = departmentsBL.ShowAll()
            };
            return View("Add", StudentDepartmentVM);
        }
        [HttpPost]
        public IActionResult SaveAdd(Students student)
        {
            if (student is not null)
            {
                studentsBL.StuAdd(student);
                return RedirectToAction("ShowAll");
            }
            else
            {
                return View("Add", student);
            }
        }

        public IActionResult Edit(int id)
        {
            Students Student = studentsBL.ShowDetails(id);
            List<Departments> DepList = departmentsBL.ShowAll().ToList();

            StuDeptViewModel ESVM = new StuDeptViewModel()
            {
                DeptList = DepList,
                Id = Student.Id,
                Name = Student.Name,
                Age = Student.Age
            };
            return View("Edit", ESVM);
        }

        public IActionResult SaveEdit(Students student,int id)
        {
            if(student.Name is not null) { 
            Students OldStudent = studentsBL.ShowDetails(id);
            OldStudent.Name = student.Name;
            OldStudent.Age = student.Age;
            OldStudent.DepartmentId = student.DepartmentId;
                studentsBL.SaveInDB();
                return RedirectToAction("ShowAll");
            }
            return View("Edit",student);
        }


        public IActionResult Delete(int id)
        {
            Students DeleteStudent = studentsBL.ShowDetails(id);
            return View("Delete",DeleteStudent);
        }

        public IActionResult ConfirmDelete(int id)
        {
            Students Dstudent = studentsBL.ShowDetails(id);
            if (Dstudent != null)
            {
                studentsBL.DeleteInDB(Dstudent);
                return RedirectToAction("ShowAll");
            }
            return NotFound();
        }
    }
}
