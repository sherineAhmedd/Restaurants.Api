using Restaurants.Application.Dishes.Dtos;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Dtos
{
    public class RestaurantDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool HasDelivery { get; set; }


        public string? City { get; set; }
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
        public List<DishDto> Dishes { get; set; } = [];
         
        //convert entity to dto 
        public static RestaurantDto? FromEntity (Restaurant? restaurant) //factory method 
        {
            if(restaurant == null)
                return null;
            return new RestaurantDto()
            {
                Id = restaurant.Id,
                Description = restaurant.Description,
                Category = restaurant.Category,
                HasDelivery = restaurant.HasDelivery,
                Name = restaurant.Name,
                City = restaurant.Address?.City,
                Street = restaurant.Address?.Street,
                PostalCode = restaurant.Address?.PostalCode,
                Dishes = restaurant.Dishes.Select(DishDto.FromEntity).ToList()
            };
                

        }
        //from createrestaurantdto  to  restaurant entity
        public static Restaurant? FromDto(CreateRestaurantCommand dto)//factory method
        {
            if (dto == null)
                return null;
            return new Restaurant()
            {

                Description = dto.Description,
                Category = dto.Category,
                HasDelivery = dto.HasDelivery,
                Name = dto.Name,
                ContactEmail = dto.ContactEmail,
                ContactNumber = dto.ContactNumber,
                Address = new Address
                {
                    City = dto.City,
                    Street = dto.Street,
                    PostalCode = dto.PostalCode
                }

            };


        }
    }
}
