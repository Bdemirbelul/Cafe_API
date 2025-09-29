using System.ComponentModel.DataAnnotations;

namespace VuePorjectApi.Models.DTO
{
    public class OrderDetailsUpdateDTO
    {
        [Required]
        public int OrderDetailsId { get; set; }
       
        [Required]
        [Range(1,5)]
        public int Rating { get; set; }
    }
}
