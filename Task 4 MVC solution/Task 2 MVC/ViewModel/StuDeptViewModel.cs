using Task_2_MVC.Models;

namespace Task_2_MVC.ViewModel
{
    public class StuDeptViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public int DepartmentId { get; set; }

        public List<Departments> DeptList { get; set; }
    }
}
