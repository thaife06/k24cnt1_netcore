namespace PvtLession08Models.Models.DataModels
{
    public class PvtMember
    {
        public string PvtMemberId { get; set; } = Guid.NewGuid().ToString();

        public string PvtUserName { get; set; } = "";

        public string PvtPassword { get; set; } = "";

        public string PvtFullName { get; set; } = "";

        public string PvtEmail { get; set; } = "";
    }
}