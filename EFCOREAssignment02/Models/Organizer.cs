using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    [Table("EventOrganizers")]
    internal class Organizer
    {
        [Key]
        public int OrgId { get; set; }

        [Column(TypeName="nvarchar(100)")]
        public string OrganizerName { get; set; } = null!;
        [MaxLength(150)]
        public string? CompanyName { get; set; }


        #region RelationShip Organizer Hav Profile [1:1] [T:T]

        public OrganizerProfile OrganizerProfile { get; set; }


        #endregion


        #region RelationShap Organizer and Event [1:M] M IS Manditory 
        public ICollection<Event> Events { get; set; } = new HashSet<Event>();


        #endregion
    }

}
