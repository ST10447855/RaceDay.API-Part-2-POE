using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDay.API.Models
{
    public class Result
    {
        [Key]
        public int ResultID { get; set; }

        public int EnrolmentID { get; set; }
        [ForeignKey("EnrolmentID")]
        public Enrolment Enrolment { get; set; } = null!;

        public TimeSpan FinishTime { get; set; }

        public int FinishPosition { get; set; }

        public DateTime ResultDate { get; set; } = DateTime.Now;
    }
}