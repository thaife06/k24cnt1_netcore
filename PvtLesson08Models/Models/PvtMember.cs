using System.ComponentModel;

namespace PvtLesson08Models.Models
{
    public class PvtMember
    {
        public string PvtMemberId { get; set; }
        public string PvtUserName { get;set; }
        public string PvtPassword { get; set; }

        [DisplayName("Họ và tên")]
        public string PvtFullName { get; set; }
        public string PvtEmail { get; set; }
    }

}
