using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant
{
    public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, int>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
        private readonly ILogger<CreateRestaurantCommand> logger;
        public  CreateRestaurantCommandHandler(IRestaurantsRepository _restaurantsRepository, ILogger<CreateRestaurantCommand> _logger)
        {
            restaurantsRepository = _restaurantsRepository;
            logger = _logger;

        }
        public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Create a new Restaurant {Restaurant}" , request);
            var newRestaurant = RestaurantDto.FromDto(request);
            await restaurantsRepository.Add(newRestaurant!);
            return newRestaurant!.Id;

        }
    }
}
