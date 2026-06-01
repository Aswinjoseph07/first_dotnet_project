using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int id);

        Task<Student> AddAsync(StudentDto studentDto);
    }
}