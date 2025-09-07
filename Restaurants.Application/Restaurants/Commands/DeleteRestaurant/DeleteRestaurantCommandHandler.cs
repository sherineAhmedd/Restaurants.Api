using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant
{
    internal class DeleteRestaurantCommandHandler : IRequestHandler<DeleteRestaurantCommand, bool>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
        private readonly ILogger<DeleteRestaurantCommand> logger;

        public DeleteRestaurantCommandHandler(IRestaurantsRepository _restaurantsRepository , ILogger<DeleteRestaurantCommand> _logger)
        {
            restaurantsRepository = _restaurantsRepository;
            logger = _logger;
        }

        public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Delete Restaurant with id: {RestaurantId}", request.Id);
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
            if(restaurant == null)
            {
                throw new NotFoundException($"Restaurant with id {request.Id} not found");
            }
            await restaurantsRepository.Delete(restaurant);
            return true;
        }
    }
}
