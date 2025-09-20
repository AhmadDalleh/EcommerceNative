using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceNative.Core.Entities
{
    public class BaseEntity<T>
    {
        protected BaseEntity()
        {
        }

        public BaseEntity(T id)
        {
            Id = id;
        }

        public T Id { get; set; }


    }
}
