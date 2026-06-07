using Inventory.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAll();
        CategoryDto GetById(int id);
        void Create(CategoryDto dto);
        void Update(CategoryDto dto);
        void Delete(int id);
    }
}
