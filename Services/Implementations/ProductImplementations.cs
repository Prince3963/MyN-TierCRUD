using MyN_TierCRUD.Models;
using MyN_TierCRUD.Repositories.Interfaces;
using MyN_TierCRUD.Services.Interfaces;

namespace MyN_TierCRUD.Services.Implementations
{
    public class ProductImplementations : IProductImplemantation
    {
        private readonly IProducts productRepo;
        public ProductImplementations(IProducts productRepo) 
        {   
            this.productRepo = productRepo;
        }
        public async Task<Products> addStudent(Products products)
        {
            var result = await productRepo.addStudent(products);
            return result;
        }

        public async Task<Products> deleteStudent(int id)
        {
            var result = await productRepo.deleteStudent(id);
            return result;
        }

        public async Task<List<Products>> getAllStudents()
        {
            var result = await productRepo.getAllStudents();
            return result;
        }

        public async Task<Products> updateStudent(int id, Products products)
        {
            var newProducts = new Products
            {
                name = products.name,
                description = products.description
            };

            var result = await productRepo.updateStudent(id, newProducts);
            if (result == null)
            {
                return null;
            }
            return result;
        }
    }
}
