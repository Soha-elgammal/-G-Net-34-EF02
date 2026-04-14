using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Models
{
    internal class Car
    {
        public int CarId { get; set; }
        public string Model { get; set; }
        #region Navigation Property
        //Navigation Property To Employee
        //Each Car Is Owned By One Employee[Mandatory]
        [InverseProperty(nameof(Employee.EmployeeCar))]
        public Employee CarOwner { get; set; } = default!;
        //Foreign Key
        //EmployeeId,CarOwnerId,EmployeeEmpId,CanOwnerEmpId
       // [ForeignKey(nameof(CarOwner))]
        public int EmployeeId { get; set; }
        #endregion
    }
}
