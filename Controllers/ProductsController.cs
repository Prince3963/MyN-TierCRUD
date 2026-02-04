using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyN_TierCRUD.Models;
using MyN_TierCRUD.Services.Interfaces;

namespace MyN_TierCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductImplemantation services;

        public ProductsController(IProductImplemantation services)
        {
            this.services = services;
        }

        [HttpGet]
        public async Task<IActionResult> getAllProducts()
        {
            var result = await services.getAllStudents();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> addProduct(Products products)
        {
            var result = await services.addStudent(products);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateProduct(int id, Products products)
        {
            var result = await services.updateStudent(id, products);
            if (result == null)
            {
                return null;
            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteProduct(int id)
        {
            var result = await services.deleteStudent(id);
            return Ok(result);
        }

    }
}
