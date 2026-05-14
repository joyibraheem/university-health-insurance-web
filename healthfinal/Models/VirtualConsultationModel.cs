using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class VirtualConsultationModel
    {
        [Key]
        public int ConsultationID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int DoctorID { get; set; }

        [Required]
        [DisplayName("Consultation Date")]
        public DateTime ConsultationDate { get; set; }
        [DisplayName("Consultation Notes")]
        public string? ConsultationNotes { get; set; }

        [DisplayName("Video Consultation Link")]
        public string? VideoLink { get; set; } // الحقل الجديد للفيديو

        [DisplayName("Chat Link")]
        public string? ChatLink { get; set; } // الحقل الجديد للدردشة

        public UserModel? User { get; set; }
    }
}


