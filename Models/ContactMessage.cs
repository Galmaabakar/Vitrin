using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ContactMessage
    {
        [Required(ErrorMessage = "Lütfen adınızı girin.")]
        [StringLength(80, ErrorMessage = "Ad en fazla 80 karakter olabilir.")]
        [Display(Name = "Ad Soyad")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen e-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Bu e-posta adresi geçerli değil.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen bir konu seçin.")]
        [Display(Name = "Konu")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen bir mesaj yazın.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj 10 ile 2000 karakter arasında olmalıdır.")]
        [Display(Name = "Mesaj")]
        public string Message { get; set; } = string.Empty;
    }
}
