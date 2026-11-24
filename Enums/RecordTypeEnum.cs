using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Enums
{
    public enum RecordTypeEnum
    {
        [Display(Name = "Kayıt Oluşturuldu")]
        Created = 1,

        [Display(Name = "Kayıt Güncellendi")]
            Updated,

        [Display(Name = "Kayıt Silindi")]
            Deleted,

        [Display(Name = "Kayıt Aktif Edildi")]
            Activated,

        [Display(Name = "Kayıt Pasif Edildi")]
            Deactivated,

        [Display(Name = "İşlem Onaylandı")]
            Approved,

        [Display(Name = "İşlem Reddedildi")]
            Rejected,

        [Display(Name = "İşlem İptal Edildi")]
            Cancelled,

        [Display(Name = "İşlem Tamamlandı")]
            Completed,

        [Display(Name = "Kullanıcı Giriş Yaptı")]
            Login,

        [Display(Name = "Kullanıcı Çıkış Yaptı")]
            Logout,

        [Display(Name = "Şifre Değiştirildi")]
            PasswordChanged,

        [Display(Name = "Kullanıcı Rolü Değiştirildi")]
            RoleChanged,

        [Display(Name = "Ödeme Alındı")]
            PaymentReceived,

        [Display(Name = "Ödeme İade Edildi")]
            PaymentRefunded
        }
}
