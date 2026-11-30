using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MangoFusion_API.Models.DTO
{
    public class OrderHeaderCreateDTO
    {
       
        [Required]

        public string PickupName { get; set; } = string.Empty;
        [Required]

        public string PickupPhoneNumber { get; set; } = string.Empty;

        [Required]

        public string PickupEmail { get; set; } = string.Empty;

      
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

  
        public double OrderTotal { get; set; }

        public string Status { get; set; } = string.Empty;

        public int TotalItem { get; set; }


        public List<OrderDetailsCreateDTO> OrderDetailsDTO { get; set; } = new();
    }
}
