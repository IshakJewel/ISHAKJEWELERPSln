using Inventory.Application.DTOs;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Services
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public List<CategoryDto> GetAll()
        {
            return _repo.GetAll()
                .Select(x => new CategoryDto
                {
                    CategoryID = x.CategoryID,
                    CategoryName = x.CategoryName,
                    Description = x.Description,
                    IsActive = x.IsActive
                }).ToList();
        }

        public CategoryDto GetById(int id)
        {
            var x = _repo.GetById(id);

            return new CategoryDto
            {
                CategoryID = x.CategoryID,
                CategoryName = x.CategoryName,
                Description = x.Description,
                IsActive = x.IsActive
            };
        }

        public void Create(CategoryDto dto)
        {
            var entity = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            _repo.Add(entity);
        }

        public void Update(CategoryDto dto)
        {
            var entity = _repo.GetById(dto.CategoryID);

            entity.CategoryName = dto.CategoryName;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.ModifiedDate = DateTime.Now;

            _repo.Update(entity);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }
    }
}
