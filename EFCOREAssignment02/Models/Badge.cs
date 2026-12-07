using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCOREAssignment02.Models
{
    internal class Badge
    {
        public int BadgeId { get; set; }

        public DateTime DateOfIssued { get; set; }


        public string BadgeTier { get; set; } = null!;



        #region RelationShip Attendee Most have one Badge [1:1] [p:t]

        public Attendee AttendehaveBadge { get; set; }

        public int AttendehaveBadgeId { get; set; }


        #endregion




    }
}
