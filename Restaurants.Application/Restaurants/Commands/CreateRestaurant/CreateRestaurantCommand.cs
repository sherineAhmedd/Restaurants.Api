using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant
{
    public class CreateRestaurantCommand : IRequest<int>
    {
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Insert Valid Category")]
        public string Category { get; set; } = string.Empty;
        public bool HasDelivery { get; set; }
        [EmailAddress(ErrorMessage = "please provide a valid email")]
        public string? ContactEmail { get; set; }

        [Phone(ErrorMessage = "please provide a valid phone number")]
        public string? ContactNumber { get; set; }

        public string? City { get; set; }
        public string? Street { get; set; }

        [RegularExpression(@"/d{2}-/d{3}$", ErrorMessage = "please provide a valid postal code(XX-XXX)")]
        public string? PostalCode { get; set; }
    }
}
