using Catalog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Domain.Repositories
{
    public interface ITypesRepository
    {
        Task<IEnumerable<Category>> GetAllCategories();
    }
}
