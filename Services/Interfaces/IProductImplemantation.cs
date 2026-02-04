using MyN_TierCRUD.Models;

namespace MyN_TierCRUD.Services.Interfaces
{
    public interface IProductImplemantation
    {
        Task<List<Products>> getAllStudents();
        Task<Products> addStudent(Products products);
        Task<Products> updateStudent(int id, Products products);
        Task<Products> deleteStudent(int id);
    }
}
