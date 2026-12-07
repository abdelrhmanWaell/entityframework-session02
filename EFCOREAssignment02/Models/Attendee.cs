using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    internal class Attendee
    {
        [Key]
        public int AttendeeCode { get; set; }
        [MaxLength(150)]
        public string FullName { get; set; } = null!;
        [MaxLength(200)]
        public string Email { get; set; } = null!;

        public Address HomeAddress { get; set; } = null!;

        [NotMapped]
        public string FullAddress => 
            $"{HomeAddress.Street} {HomeAddress.City} {HomeAddress.Country}{HomeAddress.PostalCode} ";


        #region RelationShip Attendee Most have one Badge [1:1] [p:t]

        public Badge AttendeBadge { get; set; }


        #endregion
    }
}
