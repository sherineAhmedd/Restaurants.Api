using MediatR;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Dishes.Commands.CreateDish
{
    public class CreateDishCommand : IRequest
    {
        public int restaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? KiloCalories { get; set; }

        public Dish ToEntity()
        {
            return new Dish
            {
                Name = this.Name,
                Description = this.Description,
                Price = this.Price,
                KiloCalories = this.KiloCalories,
                RestaurantId = this.restaurantId
            };
        }
    }
}
