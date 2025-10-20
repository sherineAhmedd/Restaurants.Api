using FluentValidation;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Dishes.Commands.CreateDish
{
    public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
    {
        public CreateDishCommandValidator()
        {
            RuleFor(Dish => Dish.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Price must be a non-negative value");

            RuleFor(Dish => Dish.KiloCalories)
                .GreaterThanOrEqualTo(0)
                .WithMessage("KiloCalories must be a non-negative value");


        }

    }
}
