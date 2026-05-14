using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace UniversityHealthInsurance.Models
{
    public class HealthInsuranceModel
    {

        [Key]
        public int InsuranceID { get; set; }

        
        public int UserID { get; set; }
        [Required]
        [DisplayName("Policy Details")]
        public string? PolicyDetails { get; set; }

        [Required]
        [DisplayName("Expiry Date")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status can't be more than 50 characters")]
        public string Status { get; set; }


        public UserModel? User { get; set; }
    }
}

