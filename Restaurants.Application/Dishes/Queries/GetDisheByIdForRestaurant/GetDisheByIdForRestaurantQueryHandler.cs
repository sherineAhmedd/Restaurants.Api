using MediatR;
using Restaurants.Application.Dishes.Dtos;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Dishes.Queries.GetDisheByIdForRestaurant
{
    public class GetDisheByIdForRestaurantQueryHandler(IRestaurantsRepository restaurantsRepository) : IRequestHandler<GetDisheByIdForRestaurantQuery, DishDto>
    {
        public async Task<DishDto> Handle(GetDisheByIdForRestaurantQuery request, CancellationToken cancellationToken)
        {
            var restaurant = await restaurantsRepository.GetByIdAsync(request.RestaurantId);

            if (restaurant == null)
            {
                throw new NotFoundException($"Restaurant with id {request.RestaurantId} not found");
            }

            var dish = restaurant.Dishes.FirstOrDefault(d => d.Id == request.DishId);
            if(dish == null)
            {
                throw new NotFoundException($"Dish with id {request.DishId} not found");

            }
            var result = DishDto.FromEntity(dish);
            return result;

        }
    }
}
