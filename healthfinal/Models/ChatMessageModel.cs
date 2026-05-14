using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityHealthInsurance.Models
{
    public class ChatMessageModel
    {
        [Key]
        public int MessageID { get; set; }

        [Required]
        public int ConsultationID { get; set; }

        [Required]
        public int SenderID { get; set; }

        [Required]
        public string MessageText { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;

        [ForeignKey("ConsultationID")]
        public VirtualConsultationModel? Consultation { get; set; }
    }
}
