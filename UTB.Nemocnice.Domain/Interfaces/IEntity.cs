using System;
using System.Collections.Generic;
using System.Text;

namespace UTB.Nemocnice.Domain.Interfaces
{
    public interface IEntity<TKey> where TKey : notnull
    {
        TKey Id { get; set; }
    }
}