using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    [ComplexType]
    internal class Address
    {
        [Column(name:"Street" , TypeName ="nvarchar(150)")]
        public string Street { get; set; } = null!;
        [Column(name: "City", TypeName = "nvarchar(100)")]
        public string City { get; set; } = null!;
        [Column(name: "Country", TypeName = "nvarchar(100)")]
        public string Country { get; set; } = null!;
        [Column(name: "ZipCode", TypeName = "nvarchar(20)")]
        public string PostalCode { get; set; } = null!;
    }
}
