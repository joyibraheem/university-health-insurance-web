using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class UserModel
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        public ICollection<SocialLogin>? SocialLogins { get; set; }
        public ICollection<HealthInsuranceModel>? HealthInsurances { get; set; }
        public ICollection<VirtualConsultationModel>? VirtualConsultations { get; set; }
        public ICollection<PreventiveHealthAlertModel>? PreventiveHealthAlerts { get; set; }
        public ICollection<NotificationModel>? Notifications { get; set; }
        public virtual ICollection<Certificate>? Certificates { get; set; }
        public bool? IsDoctor { get; set; }
    }
}

