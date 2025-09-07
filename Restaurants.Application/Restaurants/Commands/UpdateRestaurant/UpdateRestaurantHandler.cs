using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant
{
    public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
        private readonly ILogger<UpdateRestaurantCommand> logger;

        public UpdateRestaurantHandler(IRestaurantsRepository _restaurantsRepository ,ILogger<UpdateRestaurantCommand> _logger)
        {
            restaurantsRepository = _restaurantsRepository;
            logger = _logger;
        }
        public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("update Restaurant with id: {RestaurantId} with {@updateRestaurant}", request.Id , request);
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
            if(restaurant is null)
            {
                throw new NotFoundException($"Restaurant with id {request.Id} not found");

            }

            restaurant.Name = request.Name;
            restaurant.Description = request.Description;
            restaurant.HasDelivery = request.HasDelivery;

            await restaurantsRepository.SaveChanges();
                
            
            
        }
    }
}
