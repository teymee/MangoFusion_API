using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MangoFusion_API.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderHeaderId { get; set; }
        [Required]

        public string PickupName { get; set; } = string.Empty;
        [Required]

        public string PickupPhoneNumber { get; set; } = string.Empty;

        [Required]

        public string PickupEmail { get; set; } = string.Empty;

        [Required]

        public DateTime OrderDate { get; set; }
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }

        public double OrderTotal { get; set; }

        public string Status { get; set; } = string.Empty;

        public int TotalItem { get; set; }


        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
