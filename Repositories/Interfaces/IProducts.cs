using MyN_TierCRUD.Models;

namespace MyN_TierCRUD.Repositories.Interfaces
{
    public interface IProducts
    {
        Task<List<Products>> getAllStudents();
        Task<Products> addStudent(Products products);
        Task<Products> updateStudent(int id, Products products);
        Task<Products> deleteStudent(int id);
    }
}
