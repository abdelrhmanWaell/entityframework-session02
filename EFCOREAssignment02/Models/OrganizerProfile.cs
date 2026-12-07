using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    internal class OrganizerProfile
    {
        public int OrganizerProfileId { get; set; }

        public string Bio { get; set; } = null!;
        public string WebSite { get; set; } = null!;
        public string Logo { get; set; } = null!;

        #region RelationShip Organizer have profile [1:1][T:T] 

        public int OrganizerId { get; set; } //FK

        public Organizer Organizer { get; set; } 






        #endregion




    }
}
