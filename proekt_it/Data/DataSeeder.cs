using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using proekt_it.Models;
using System.Data.Entity.Migrations;
using System.Linq;

namespace proekt_it.Data
{
    // Od Gemini e ovaa klasa. Za da se popolni bazata pri start.
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));

            if (!roleManager.RoleExists("Admin")) { roleManager.Create(new IdentityRole("Admin")); }
            if (!roleManager.RoleExists("Instructor")) { roleManager.Create(new IdentityRole("Instructor")); }
            if (!roleManager.RoleExists("Student")) { roleManager.Create(new IdentityRole("Student")); }

            if (userManager.FindByEmail("admin@test.com") == null)
            {
                var user = new ApplicationUser { UserName = "admin@test.com", Email = "admin@test.com" };
                userManager.Create(user, "Password123!");
                userManager.AddToRole(user.Id, "Admin");
            }

            if (!context.Instructors.Any())
            {
                context.Instructors.AddOrUpdate(
                    i => i.LastName,
                    new Instructor { FirstMidName = "Ana", LastName = "Petrova", HireDate = System.DateTime.Parse("2020-03-01") },
                    new Instructor { FirstMidName = "Nikola", LastName = "Nikolov", HireDate = System.DateTime.Parse("2018-09-01") },
                    new Instructor { FirstMidName = "Maja", LastName = "Jovanova", HireDate = System.DateTime.Parse("2021-01-15") }
                );
            }

            if (!context.Students.Any())
            {
                context.Students.AddOrUpdate(
                    s => s.LastName,
                    new Student { FirstMidName = "Marko", LastName = "Angelov", EnrollmentDate = System.DateTime.Parse("2023-09-01") },
                    new Student { FirstMidName = "Elena", LastName = "Trajkova", EnrollmentDate = System.DateTime.Parse("2022-09-01") },
                    new Student { FirstMidName = "Stefan", LastName = "Popov", EnrollmentDate = System.DateTime.Parse("2023-09-01") }
                );
            }
        }
    }
}