using System.ComponentModel.DataAnnotations;

namespace PvtLesson09Annotation.Models
{
    public class PvtMemberRegister
    {
        public int PvtMemberId { get; set; }

        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        public string PvtUserName { get; set; }

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string PvtPassword { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string PvtEmail { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PvtPhoneNumber { get; set; }

        public string PvtFullName { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime PvtBirthday { get; set; }
    }
}