using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Infrastructure.Repositories
{
    public class RestaurantsRepository : IRestaurantsRepository
    {
        private readonly RestaurantsDbContext dbContext;
        public RestaurantsRepository(RestaurantsDbContext _dbContext)
        {
            dbContext = _dbContext;

        }

        public async Task<int> Add(Restaurant restaurant)
        {
            dbContext.Restaurants.AddAsync(restaurant);
            await dbContext.SaveChangesAsync();
            return restaurant.Id;

        }

        public async Task Delete(Restaurant entity)
        {
            dbContext.Remove(entity);
            await dbContext.SaveChangesAsync();
           
        }

        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            var restaurants = await dbContext.Restaurants.ToListAsync();
            return restaurants;
            
        }
       // If no restaurant exists with the given id, EF Core will return null.
       //That’s why the return type must allow nullability.
        public async Task<Restaurant?> GetByIdAsync(int id)
        {
            var restaurants = await dbContext.Restaurants
                .Include(r => r.Dishes)
                .FirstOrDefaultAsync(r => r.Id == id);
            return restaurants;

        }

        public async Task SaveChanges()
        {
            await dbContext.SaveChangesAsync();
           
        }

        public Task Update(Restaurant entity)
        {
            throw new NotImplementedException();
        }
    }
}
