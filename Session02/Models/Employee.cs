using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Models
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Address { get; set; }
        public decimal Salary { get; set; }
        #region Navigation Property
        //Navigation Property To Car
        //Each Employee Can Have Zero Or One Car [Optional]
        [InverseProperty(nameof(Car.CarOwner))]
        public Car?EmployeeCar { get; set; }
        #endregion

    }
}
