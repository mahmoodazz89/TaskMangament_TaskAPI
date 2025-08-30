using System.ComponentModel.DataAnnotations;

namespace TaskMangament_TaskAPI.Models.DTO
{
    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "الرجاء كتابة رقم التعريفي للمستخدم")]
        public int UserId { get; set; }
        [Required(ErrorMessage = "الرجاء كتابة الكود المكون من 6 ارقام")]
        public string Code { get; set; }
        [Required(ErrorMessage = "الرجاء ادخال كلمة المرور الجديدة")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "الرجاء أعد ادخال كلمة المرور الجديدة")]
        [Compare("NewPassword", ErrorMessage = "كلمات المرور غير متطابقة")]
        public string NewPasswordConfirm { get; set; }
    }
}
