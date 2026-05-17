using Microsoft.AspNetCore.Mvc;
using PowerFitness.Models;

namespace PowerFitness.Controllers
{
    public class PlansController : Controller
    {

        private List<Plan> plans;
        public PlansController()
        {
            plans = new List<Plan>()
            {
                new Plan
                {
                     Id = 1,
                    Name = "Basic Plan",
                    Price = 50,
                    DurationInDays = 30,
                    Description = "Gym access",
                    isActive = true
                },
                 new Plan
                {
                     Id = 2,
                    Name = "Premium Plan",
                    Price = 150,
                    DurationInDays = 90,
                    Description = "Gym access",
                    isActive = true
                }
            };

        }

        public IActionResult Index()
        {
            return View(plans);
        }
        public IActionResult Details(int id)
        {
            var plan = plans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
            {
                return NotFound();
            }
            return View(plan);
        }
    }
}
