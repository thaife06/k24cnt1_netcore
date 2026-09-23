using System.ComponentModel.DataAnnotations;

namespace PvtLession09Annotation.Models
{
    public class PvtMemberRegister
    {
        [Display(Name = "PvtMemberId")]
        [Required(ErrorMessage = "Vui lòng nhập mã thành viên.")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã thành viên phải lớn hơn 0.")]
        public int PvtMemberId { get; set; }

        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự.")]
        public string PvtUserName { get; set; } = string.Empty;

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu từ 6 đến 100 ký tự.")]
        public string PvtPassword { get; set; } = string.Empty;

        [Display(Name = "PvtEmail")]
        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string PvtEmail { get; set; } = string.Empty;

        [Display(Name = "PvtPhoneNumber")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không đúng định dạng.")]
        public string PvtPhoneNumber { get; set; } = string.Empty;

        [Display(Name = "PvtFullName")]
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự.")]
        public string PvtFullName { get; set; } = string.Empty;

        [Display(Name = "PvtBirthday")]
        [Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
        [DataType(DataType.DateTime)]
        public DateTime? PvtBirthday { get; set; }
    }
}
