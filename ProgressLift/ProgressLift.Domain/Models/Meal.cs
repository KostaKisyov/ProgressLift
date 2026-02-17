namespace ProgressLift.Domain.Models
{
    public class Meal
    {
        public int Id { get; set; }

        public string MealName { get; set; }

        public int Calories { get; set; }

        public int Protein { get; set; }

        public int Carbohydrates { get; set; }

        public int Fats { get; set; }

        public int UserId { get; set; }
    }
}
