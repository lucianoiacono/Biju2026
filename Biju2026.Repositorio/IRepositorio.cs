using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Biju2026.BD.Datos;

namespace Biju2026.Repositorio
{
    public interface IRepositorio<E> where E : class, IEntityBase
    {
        Task<bool> Existe(E entity);
        Task<List<E>> Select();
        Task<E?> SelectById(int id);
        Task<E> Insert(E entity);
        Task<bool> Update(int id, E entity);
        Task<bool> Delete(int id);
    }
}
