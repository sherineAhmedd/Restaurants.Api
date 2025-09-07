using MediatR;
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

        public DeleteRestaurantCommandHandler(IRestaurantsRepository _restaurantsRepository)
        {
            restaurantsRepository = _restaurantsRepository;
        }

        public async Task<bool> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
            if(restaurant == null)
            {
                return false;
            }
            await restaurantsRepository.Delete(restaurant);
            return true;
        }
    }
}
