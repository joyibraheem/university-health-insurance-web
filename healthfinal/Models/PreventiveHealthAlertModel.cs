using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class PreventiveHealthAlertModel
    {
        [Key]
        public int AlertID { get; set; }

        [Required]
        public int UserID { get; set; }
        [Required]
        [StringLength(50)]
        [DisplayName("Alert Name")]
        public string AlertName { get; set; }
        [Required]
        [StringLength(50)]
        [DisplayName("Alert Type")]
        public string AlertType { get; set; }

        [Required]
        [DisplayName("Alert Date")]
        public DateTime AlertDate { get; set; }

        public bool? Status { get; set; } 

        public UserModel? User { get; set; }
    }
}

