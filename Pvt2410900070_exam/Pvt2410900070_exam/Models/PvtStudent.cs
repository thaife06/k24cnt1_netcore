using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pvt2410900070_exam.Models;

[Table("PvtStudent")]
public class PvtStudent
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string PvtName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn giới tính.")]
    [StringLength(10)]
    [Display(Name = "Giới tính")]
    public string PvtGender { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime? PvtBirthDay { get; set; }

    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string? PvtEmail { get; set; }

    [Phone(ErrorMessage = "Số điện thoại không đúng định dạng.")]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string? PvtPhone { get; set; }

    [Display(Name = "Trạng thái")]
    public bool PvtActive { get; set; } = true;
}
