using System.Collections.Generic;
using System.Linq;

namespace ReformerDataToEmployees
{
    /// <summary>
    /// Сотрудник с историей выплат.
    /// </summary>
    internal class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public List<Payment> Payments { get; set; } = new List<Payment>();

        /// <summary>Сумма всех выплат сотрудника.</summary>
        public decimal Total => Payments.Sum(p => p.Amount);
    }
}
