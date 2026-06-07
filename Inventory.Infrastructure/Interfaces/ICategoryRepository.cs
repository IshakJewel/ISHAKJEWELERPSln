using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.Interfaces
{
     public interface ICategoryRepository
     {
         List<Category> GetAll();
         Category GetById(int id);
         void Add(Category entity);
         void Update(Category entity);
         void Delete(int id);
        }
    
}
