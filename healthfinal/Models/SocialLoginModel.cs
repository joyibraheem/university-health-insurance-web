using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversityHealthInsurance.Models;

public class SocialLogin
{
    [Key]
    public int SocialLoginID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [StringLength(50)]
    [DisplayName("Provider Name")]
    public string ProviderName { get; set; }

    [Required]
    [StringLength(255)]
    [DisplayName("Provider ID")]
    public string ProviderID { get; set; }
    [ForeignKey("UserID")]
    public UserModel? User { get; set; }
}

