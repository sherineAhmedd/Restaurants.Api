using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantsQueryHandler : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
        private readonly ILogger<GetAllRestaurantsQueryHandler> logger;
        public GetAllRestaurantsQueryHandler(IRestaurantsRepository _restaurantsRepository, ILogger<GetAllRestaurantsQueryHandler> _logger)
        {
            restaurantsRepository = _restaurantsRepository;
            logger = _logger;
        }
        public async Task<IEnumerable<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Geting All Restaurants");
            var restaurants = await restaurantsRepository.GetAllAsync();
            var restaurantsDto = restaurants.Select(RestaurantDto.FromEntity).ToList();
            return restaurantsDto!;

        }
    }
}
