using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.Repositorio
{
    public class Repositorio<E> : IRepositorio<E> where E : class, IEntityBase
    {
        private readonly AppDbContext context; // Ajustá al nombre real de tu DbContext

        public Repositorio(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<bool> Existe(E entity)
        {
            try
            {
                return await context.Set<E>().AnyAsync(e => e == entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<E>> Select()
        {
            return await context.Set<E>().ToListAsync();
        }

        public async Task<E?> SelectById(int id)
        {
            return await context.Set<E>().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<E> Insert(E entity)
        {
            try
            {
                await context.Set<E>().AddAsync(entity);
                await context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> Update(E entity)
        {
            try
            {
                bool existe = await context.Set<E>().AnyAsync(e => e == entity);
                if (!existe)
                {
                    return false;
                }
                else
                {
                    context.Set<E>().Update(entity);
                    await context.SaveChangesAsync();
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> Delete(int id)
        {
            var entidad = await context.Set<E>().FirstOrDefaultAsync(x => x.Id == id);
            if (entidad == null)
            {
                return false;
            }
            context.Set<E>().Remove(entidad);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
