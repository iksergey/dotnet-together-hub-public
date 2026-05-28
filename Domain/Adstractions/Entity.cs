using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Adstractions
{
    public abstract class Entity<T> : IEntity<T>
    {
        public required T Id { get; set; }
    }
}
