using System.Collections.Generic;
using UTB.Nemocnice.Domain.Entities;

namespace UTB.Nemocnice.Application.ViewModels
{
    public class IndexViewModel
    {
        public IList<Department>? Departments { get; set; }
        public IList<Doctor>? Doctors { get; set; }
    }
}
