using System.Collections.Generic;
using System.Linq;

namespace ReformerDataToEmployees.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public List<Payment> Payments { get; set; } = new List<Payment>();

        public decimal Total => Payments.Sum(p => p.Amount);
        public string FullName => $"{Name} {Surname}";
    }
}
