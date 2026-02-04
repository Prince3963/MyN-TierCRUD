using Microsoft.EntityFrameworkCore;
using MyN_TierCRUD.Data;
using MyN_TierCRUD.Models;
using MyN_TierCRUD.Repositories.Interfaces;

namespace MyN_TierCRUD.Repositories.Implementations
{
    public class ProductRepo : IProducts
    {
        private readonly AppDbContext dbContext;

        public ProductRepo(AppDbContext dbContext) 
        {
            this.dbContext = dbContext;
        }
        public async Task<Products> addStudent(Products products)
        {
            await dbContext.products.AddAsync(products);
            await dbContext.SaveChangesAsync();
            return products;
        }

        public async Task<Products> deleteStudent(int id)
        {
            var existingProduct = await dbContext.products.FindAsync(id);
            if (existingProduct == null)
            {
                return null;
            }

            dbContext.Remove(existingProduct);
            await dbContext.SaveChangesAsync();

            return existingProduct;
        }

        public async Task<List<Products>> getAllStudents()
        {
            return await dbContext.products.ToListAsync();
        }

        public async Task<Products> updateStudent(int id, Products products)
        {
            var existingProduct = await dbContext.products.FindAsync(id);
            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.name = products.name;
            existingProduct.description = products.description;

            dbContext.products.Update(existingProduct);
            await dbContext.SaveChangesAsync();

            return existingProduct;
        }
    }
}
