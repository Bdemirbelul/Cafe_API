using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace VuePorjectApi.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderHeaderId { get; set; }
        [Required]
        public string pickUpNane { get; set; } = string.Empty;
        [Required]
        public string PickUpPhoneNumber { get; set; } = string.Empty;
        [Required]
        public string PickUpEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }

        public string ApplicationUsersId { get; set; } = string.Empty;
        [ForeignKey("ApplicationUsersId")]
        public ApplicationUsers? ApplicationUser { get; set; } 

        public double OrderTotal { get; set; }
        public string TotalItem { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<OrderDetails> OrderDetails { get; set; } = new();
    }
}
