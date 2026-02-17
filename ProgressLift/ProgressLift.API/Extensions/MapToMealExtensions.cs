using ProgressLift.API.Contracts;
using ProgressLift.Domain.Models;

namespace ProgressLift.API.Extensions
{
    public static class MapToMealExtensions
    {
        public static Meal MapToMeal(MealModel meal, int userId)
        {
            return new Meal
            {
                MealName = meal.MealName,
                Calories = meal.Calories,
                Protein = meal.Protein,
                Carbohydrates = meal.Carbohydrates,
                Fats = meal.Fats,
                UserId = userId
            };
        }
    }
}