using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    internal class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int MaxNumberOfAttendence { get; set; }

        #region RelationShap Organizer and Event [1:M] M IS Manditory 

        public int OrganizerId { get; set; }

        public Organizer Organizer{ get; set; }

        #endregion

    }
}
