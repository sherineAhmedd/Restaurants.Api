using Restaurants.Domain.Entities;
using Restaurants.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Infrastructure.Seeders
{
    internal class RestaurantSeeder(RestaurantsDbContext dbContext) : IRestaurantSeeder
    {
        public async Task Seed()
        {
            if (await dbContext.Database.CanConnectAsync())
            {
                if (!dbContext.Restaurants.Any())
                {
                    var restaurants = GetRestaurants();
                    dbContext.Restaurants.AddRange(restaurants);
                    await dbContext.SaveChangesAsync();
                }
            }

        }

        private IEnumerable<Restaurant> GetRestaurants()
        {
            List<Restaurant> restaurants = [
                new ()
                {
                    Name = "Pizza Palace",
                    Description = "Best Italian Pizza in town",
                    Category = "Italian",
                    HasDelivery = true,
                    ContactEmail = "contact@pizzapalace.com",
                    ContactNumber = "0123456789",
                    Address = new Address
                    {
                        City = "Alexandria",
                        Street = "Corniche Road 15",
                        PostalCode = "21500"
                    },
                    Dishes = new List<Dish>
                    {
                        new Dish { Name = "Margherita Pizza", Description = "Classic with mozzarella & basil", Price = 120 },
                        new Dish { Name = "Pepperoni Pizza", Description = "Mozzarella, tomato & spicy pepperoni", Price = 150 }
                    }
                },

                new ()
                {
                    Name = "Sushi World",
                    Description = "Fresh Japanese Sushi & Rolls",
                    Category = "Japanese",
                    HasDelivery = false,
                    ContactEmail = "info@sushiworld.com",
                    ContactNumber = "01122334455",
                    Address = new Address
                    {
                        City = "Cairo",
                        Street = "Zamalek St. 22",
                        PostalCode = "11211"
                    },
                    Dishes = new List<Dish>
                    {
                        new Dish { Name = "Salmon Nigiri", Description = "Fresh salmon over rice", Price = 90 },
                        new Dish { Name = "California Roll", Description = "Crab, avocado, cucumber", Price = 110 }
                    }
                },

                //new Restaurant
                //{
                //    Name = "BBQ Nation",
                //    Description = "American style BBQ and Grills",
                //    Category = "American",
                //    HasDelivery = true,
                //    ContactEmail = "bbq@nation.com",
                //    ContactNumber = "0109876543",
                //    Address = new Address
                //    {
                //        City = "Giza",
                //        Street = "Pyramids Rd 50",
                //        PostalCode = "12556"
                //    },
                //    Dishes = new List<Dish>
                //    {
                //        new Dish { Name = "Beef Burger", Description = "Juicy grilled beef patty with cheese", Price = 130 },
                //        new Dish { Name = "BBQ Ribs", Description = "Slow cooked ribs with BBQ sauce", Price = 200 }
                //    }
                //}
            ];
            return restaurants;

        }
    }
}
