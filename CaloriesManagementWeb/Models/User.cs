using Microsoft.AspNetCore.Identity;

namespace CaloriesManagementWeb.Models
{
    public class User : IdentityUser
    {
        public int? DailyCalories { get; set; } = 0;
    }
}
