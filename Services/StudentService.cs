using StudentApi.DTOs;
using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Student> AddAsync(StudentDto studentDto)
        {
            Student student = new Student
            {
                Name = studentDto.Name,
                Age = studentDto.Age,
                Department = studentDto.Department
            };

            return await _repository.AddAsync(student);
        }
    }
}