using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById
{
    public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
       
        public GetRestaurantByIdQueryHandler(IRestaurantsRepository _restaurantsRepository)
        {
            restaurantsRepository = _restaurantsRepository;
           
        }
        public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
        {
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
            var restaurantDto = RestaurantDto.FromEntity(restaurant);
            return restaurantDto;
            //var restaurant =  await restaurantsRepository.GetByIdAsync(id);
            //var restaurantDto = mapper.Map<RestaurantDto?>(restaurant);

            //return restaurantDto;
        }
    }
}
