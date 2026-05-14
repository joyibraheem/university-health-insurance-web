using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class NotificationModel
    {
        [Key]
        public int NotificationID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        [DisplayName("Notification Message")]
        public string NotificationMessage { get; set; }

        [Required]
        [DisplayName("Notification Date")]
        public DateTime NotificationDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // 'Read' or 'Unread'

        // Navigation property
        public UserModel? User { get; set; }
    }
}

