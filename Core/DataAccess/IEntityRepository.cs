using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Core.DataAccess
{
    //generic constraint - generi yapılara verilen kısıtlar
    // class: Referans tipi ifade eder
    // IEntity:IEntity olabilir veya IEntity implemente edenlerden biri olabilir
    // new(): new edilebilen bir model olması gerekir.
    public interface IEntityRepository<T> where T:class, IEntity, new()
    {
        //List<T> GetAll();
        List<T> GetAll(Expression<Func<T, bool>> filter=null);
        T Get(Expression<Func<T,bool>> filter);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        //List<T> GetAllByCategory(int categoryId);
    }
}
