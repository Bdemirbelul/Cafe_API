using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VuePorjectApi.Models.DTO
{
    public class OrderHeaderCreateDTO
    {
       
        [Required]
        public string pickUpNane { get; set; } = string.Empty;
        [Required]
        public string PickUpPhoneNumber { get; set; } = string.Empty;
        [Required]
        public string PickUpEmail { get; set; } = string.Empty;

        public string ApplicationUsersId { get; set; } = string.Empty;
     

        public double OrderTotal { get; set; }
        public string TotalItem { get; set; } = string.Empty;
        public List<OrderDetailsCreateDTO> OrderDetails { get; set; } = new();
    }
}
