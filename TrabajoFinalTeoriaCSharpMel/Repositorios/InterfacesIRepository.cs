using System.Collections.Generic;

namespace NominaConsole.Interfaces
{
    public interface IRepository<T>
    {
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
        T GetById(int id);
        IEnumerable<T> GetAll();
    }
}
