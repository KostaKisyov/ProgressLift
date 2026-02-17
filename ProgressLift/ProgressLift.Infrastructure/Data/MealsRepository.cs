using Microsoft.EntityFrameworkCore;
using ProgressLift.Domain.Exceptions;
using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using ProgressLift.Infrastructure.EntityModel;
using System.Threading.Tasks;

namespace ProgressLift.Infrastructure.Data
{
    public class MealsRepository : IMealRepository
    {
        private readonly ProgressLiftDbContext _context;

        public MealsRepository(ProgressLiftDbContext context)
        {
            _context = context;
        }

        public async Task<Meal> GetByIdAsync(int id)
        {
            var meal = await _context.Meals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (meal == null)
            {
                throw new NotFoundProgressLiftException($"Meal with ID {id} not found.");
            }

            return new Meal
            {
                Id = meal.Id,
                MealName = meal.MealName,
                Calories = meal.Calories,
                Protein = meal.Protein,
                Carbohydrates = meal.Carbohydrates,
                Fats = meal.Fats,
                UserId = meal.UserId
            };

        }

        public async Task<IEnumerable<Meal>> GetAllByUserIdAsync(int userId)
        {
            return await _context.Meals
                .AsNoTracking()
                .Where(meal => meal.UserId == userId)
                .Select(meal => new Meal
                {
                    Id = meal.Id,
                    MealName = meal.MealName,
                    Calories = meal.Calories,
                    Protein = meal.Protein,
                    Carbohydrates = meal.Carbohydrates,
                    Fats = meal.Fats,
                    UserId = meal.UserId
                })
                .ToListAsync();
        }

        public async Task AddAsync(Meal meal)
        {
            if (meal == null)
            {
                throw new NotFoundProgressLiftException("Meal cannot be null.");
            }

            var entity = new MealEntity
            {
                MealName = meal.MealName,
                Calories = meal.Calories,
                Protein = meal.Protein,
                Carbohydrates = meal.Carbohydrates,
                Fats = meal.Fats,
                UserId = meal.UserId
            };
            _context.Meals.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Meal> UpdateMealAsync(Meal meal)
        {
            var entity = await _context.Meals.FindAsync(meal.Id);
            if (entity == null)
            {
                throw new NotFoundProgressLiftException($"Meal with ID {meal.Id} not found.");
            }

            entity.MealName = meal.MealName;
            entity.Calories = meal.Calories;
            entity.Protein = meal.Protein;
            entity.Carbohydrates = meal.Carbohydrates;
            entity.Fats = meal.Fats;
            entity.UserId = meal.UserId;

            await _context.SaveChangesAsync();

            return meal;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Meals.FindAsync(id);
            if (entity == null)
            {
                throw new NotFoundProgressLiftException($"Meal with ID {id} not found.");
            }

            _context.Meals.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
