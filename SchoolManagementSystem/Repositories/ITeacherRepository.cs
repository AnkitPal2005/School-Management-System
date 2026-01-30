using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Repositories
{
    public interface ITeacherRepository
    {
        void AddTeacher(Teacher teacher);
        int GetTeacherCount();
        List<Teacher> GetAllTeachers();
        void DeleteTeacher(int id);
        Teacher GetTeacherById(int id);
        void UpdateTeacher(Teacher teacher);
    }
}
