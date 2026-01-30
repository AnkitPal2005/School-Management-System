using Dapper;
using SchoolManagementSystem.Models;
using System.Data;
namespace SchoolManagementSystem.Repositories
{
    
    public class TeacherRepository:ITeacherRepository
    {
        private readonly IDbConnection _db;
        public TeacherRepository(IDbConnection db)
        {
            _db = db;
        }
        public void AddTeacher(Teacher teacher)
        {
            string sql = @"INSERT INTO Teacher (UserId, FullName, Phone)
                       VALUES (@UserId, @FullName, @Phone)";

            _db.Execute(sql, teacher);
        }
        public int GetTeacherCount()
        {
            string sql = "Select COUNT(*) From Teacher";
            return _db.ExecuteScalar<int>(sql);
        }
        public List<Teacher> GetAllTeachers()
        {
            string sql = "SELECT * FROM Teacher";
            return _db.Query<Teacher>(sql).ToList();
        }
        public void DeleteTeacher(int id)
        {
            string sql = "Delete From Teacher Where Id=@Id";
             _db.Execute(sql, new { Id = id });
        }
        public Teacher GetTeacherById(int id)
        {
            string sql = "Select * From Teacher Where Id=@Id";
            return _db.QueryFirstOrDefault<Teacher>(sql, new { Id = id });
        }
        public void UpdateTeacher(Teacher teacher)
        {
            string sql = "Update Teacher Set FullName=@FullName,Phone=@Phone Where Id=@Id";
            _db.Execute(sql, teacher);
        }
    }
}
