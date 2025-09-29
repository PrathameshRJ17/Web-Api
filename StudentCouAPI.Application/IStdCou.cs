using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentCouAPI.Application
{
    public interface IStdCou<TEntity,TKey> where TEntity : class
                                      where TKey : notnull, IEquatable<TKey>
    {
        Task<IEnumerable<TEntity>> gettAll();
        Task<TEntity> Add(TEntity entity);
    }
}
