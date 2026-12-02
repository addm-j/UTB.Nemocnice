using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using UTB.Nemocnice.Domain.Interfaces;

namespace UTB.Nemocnice.Domain.Entities
{
    public abstract class Entity<TKey> : IEntity<TKey> where TKey : notnull
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public TKey Id { get; set; } = default!;
    }
}