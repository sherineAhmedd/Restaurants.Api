using MediatR;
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
        public  CreateRestaurantCommandHandler(IRestaurantsRepository _restaurantsRepository)
        {
            restaurantsRepository = _restaurantsRepository;
        }
        public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            var newRestaurant = RestaurantDto.FromDto(request);
            await restaurantsRepository.Add(newRestaurant!);
            return newRestaurant!.Id;

        }
    }
}
