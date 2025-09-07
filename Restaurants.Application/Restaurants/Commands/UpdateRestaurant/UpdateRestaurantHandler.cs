using MediatR;
using Restaurants.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant
{
    public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand, bool>
    {
        private readonly IRestaurantsRepository restaurantsRepository;
        public UpdateRestaurantHandler(IRestaurantsRepository _restaurantsRepository)
        {
            restaurantsRepository = _restaurantsRepository;
        }
        public async Task<bool> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
        {
            var restaurant = await restaurantsRepository.GetByIdAsync(request.Id);
            if(restaurant is null)
            {
                return false;
            }

            restaurant.Name = request.Name;
            restaurant.Description = request.Description;
            restaurant.HasDelivery = request.HasDelivery;

            await restaurantsRepository.SaveChanges();
                
            return true;
            
        }
    }
}
