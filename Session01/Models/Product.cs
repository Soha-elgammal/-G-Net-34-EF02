using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session01.Models
{
    //Model , Entity, POCO Class, Domian Class
    internal class Product
    {
        public int Id { get; set; }//Id,ProductId =>Primary Key (Indentity)
        //Nullable ReferenceType
        //String?=>Mapped As nvarchar(Max) Allow Null
        public string? Name { get; set; }
        //Non-Nullable Value Type
        //Mapped As Decimal(18,2) Not Null
        public decimal Price { get; set; }
        // Non-Nullable Value Type
        //Mapped As Int Not Null
        public int UnitsInStock { get; set; }
    }
}
