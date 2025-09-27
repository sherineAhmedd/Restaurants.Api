using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Exceptions;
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
        private readonly ILogger<GetRestaurantByIdQuery> logger;
       
        public GetRestaurantByIdQueryHandler(IRestaurantsRepository _restaurantsRepository , ILogger<GetRestaurantByIdQuery> _logger)
        {
            restaurantsRepository = _restaurantsRepository;
            logger = _logger;
           
        }
        public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting Restaurant {RestaurantId}", request.Id);
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id)
                ?? throw new NotFoundException($"Restaurant with id {request.Id} not found");
            
            var restaurantDto = RestaurantDto.FromEntity(restaurant);
            return restaurantDto;
            //var restaurant =  await restaurantsRepository.GetByIdAsync(id);
            //var restaurantDto = mapper.Map<RestaurantDto?>(restaurant);

            //return restaurantDto;
        }
    }
}
