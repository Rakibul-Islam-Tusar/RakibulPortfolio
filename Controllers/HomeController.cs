using System.Collections.Generic;
using System.Web.Mvc;
using RakibulPortfolio.Models;

namespace RakibulPortfolio.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var model = new PortfolioViewModel
            {
                Personal = new PersonalInfo
                {
                    Name = "Rakibul Islam Tusar",
                    Title = "Jr. Software Developer",
                    Tagline = "Building scalable .NET systems & real-world business solutions",
                    Location = "Dhaka, Bangladesh",
                    Email = "rakibulislamtusar7@gmail.com",
                    Phone = "01612264439",
                    GitHub = "https://github.com/Rakibul-Islam-Tusar",        
                    LinkedIn = "https://www.linkedin.com/in/rakibul-islam-tusar-68472b342/", 
                    Bio = "Passionate .NET developer with 2+ years of experience building enterprise management systems. I specialize in C#, ASP.NET, and MS SQL Server — turning complex business requirements into clean, efficient software."
                },

                Experiences = new List<Experience>
                {
                    new Experience
                    {
                        Company = "Symphony Softtech Ltd",
                        Role = "Jr. Software Developer",
                        Period = "Jan 2025 — Present",
                        IsCurrent = true,
                        Highlights = new List<string>
                        {
                            "Developed Distribution Management System (DMS) for Osaka — handling module development, business logic, and complex database operations",
                            "Built Tailoring Management System for FitElegance — managing customer orders, measurements, and full delivery lifecycle",
                            "Developed Exam Management, Task Management, and Hospital Management Systems",
                            "Designed and implemented MS SQL databases for multiple enterprise projects",
                            "Built real-time chat systems for user-to-user and group communication"
                        },
                        Tech = new List<string> { "C#", ".NET", "MS SQL", "Kendo UI", "JavaScript", "Bootstrap" }
                    },
                    new Experience
                    {
                        Company = "US Software Limited",
                        Role = "Software Engineer Intern",
                        Period = "Apr 2024 — Dec 2024",
                        IsCurrent = false,
                        Highlights = new List<string>
                        {
                            "Developed and maintained multiple web-based applications",
                            "Designed databases for School Management and TSP (Training Service Provider) systems",
                            "Built a real-time Chat System supporting one-to-one and group communication",
                            "Developed Task Management System for team collaboration and tracking"
                        },
                        Tech = new List<string> { "C#", "ASP.NET", "Angular", "MS SQL", "MongoDB", "Bootstrap" }
                    },
                    new Experience
                    {
                        Company = "Tactsoft Limited",
                        Role = "Software Engineer Intern",
                        Period = "Sep 2023 — Jan 2024",
                        IsCurrent = false,
                        Highlights = new List<string>
                        {
                            "Developed web features using ASP.NET MVC",
                            "Implemented frontend functionality using JavaScript",
                            "Assisted in debugging and fixing application issues",
                            "Gained full software development lifecycle experience"
                        },
                        Tech = new List<string> { "ASP.NET MVC", "JavaScript", "HTML", "CSS", "MS SQL" }
                    }
                },

                Projects = new List<Project>
                {
                    new Project
                    {
                        Title = "Distribution Management System",
                        Client = "Osaka",
                        ClientTag = "Enterprise Client",
                        Icon = "📦",
                        Color = "#6c63ff",
                        IsFeatured = true,
                        Description = "A comprehensive module-based distribution system handling the full business operations flow — from procurement to delivery.",
                        LongDescription = "Built for Osaka, this enterprise-grade DMS handles sales orders, delivery tracking, inventory management, and reporting. The system integrates multiple business modules with a centralized MS SQL database.",
                        Features = new List<string>
                        {
                            "Sales & Order Management module",
                            "Inventory tracking & stock control",
                            "Delivery management workflow",
                            "Business logic & reporting (Crystal Reports)",
                            "Role-based access control",
                            "Real-time database operations"
                        },
                        Tech = new List<string> { "C#", ".NET Framework", "MS SQL Server", "Kendo UI", "JavaScript", "Bootstrap" }
                    },
                    new Project
                    {
                        Title = "Tailoring Management System",
                        Client = "FitElegance",
                        ClientTag = "Business Client",
                        Icon = "✂️",
                        Color = "#ff6b6b",
                        IsFeatured = true,
                        Description = "End-to-end tailoring operations — from customer measurements and order booking to production tracking and delivery.",
                        LongDescription = "Developed for FitElegance, this system digitizes the entire tailoring workflow. Shop owners can manage customer profiles, record measurements, track order stages, schedule deliveries, and maintain payment records.",
                        Features = new List<string>
                        {
                            "Customer profile & measurement records",
                            "Order lifecycle: Booking → Production → Delivery",
                            "Measurement history & reorder system",
                            "Payment tracking & billing",
                            "Delivery scheduling & status updates",
                            "User-friendly interface for shop staff"
                        },
                        Tech = new List<string> { "C#", ".NET Framework", "MS SQL Server", "JavaScript", "Bootstrap", "HTML/CSS" }
                    },
                    new Project
                    {
                        Title = "Real-time Chat System",
                        Client = "Internal",
                        ClientTag = "Core Feature",
                        Icon = "💬",
                        Color = "#43e97b",
                        IsFeatured = false,
                        Description = "Full-featured real-time messaging supporting one-to-one and group communication with persistent message history.",
                        LongDescription = "A real-time chat application built with SignalR supporting private and group messaging with persistent storage.",
                        Features = new List<string>
                        {
                            "One-to-one private messaging",
                            "Group chat rooms",
                            "Persistent message storage (MS SQL / MongoDB)",
                            "Real-time updates via SignalR"
                        },
                        Tech = new List<string> { "C#", ".NET", "SignalR", "MS SQL", "MongoDB", "JavaScript" }
                    },
                    new Project
                    {
                        Title = "Hospital Management System",
                        Client = "Symphony Softtech",
                        ClientTag = "Module",
                        Icon = "🏥",
                        Color = "#ffa94d",
                        IsFeatured = false,
                        Description = "Modules for patient records, appointments, and treatment tracking with efficient hospital workflow management.",
                        LongDescription = "Comprehensive hospital management covering patient lifecycle from registration to discharge.",
                        Features = new List<string>
                        {
                            "Patient records & medical history",
                            "Appointment scheduling",
                            "Treatment & prescription tracking",
                            "Department & doctor management"
                        },
                        Tech = new List<string> { "C#", ".NET", "MS SQL", "Bootstrap", "JavaScript" }
                    },
                    new Project
                    {
                        Title = "School / TSP Management System",
                        Client = "US Software",
                        ClientTag = "Client Project",
                        Icon = "🏫",
                        Color = "#74c0fc",
                        IsFeatured = false,
                        Description = "Student and trainee data management for educational institutions with complete CRUD operations.",
                        LongDescription = "Full student lifecycle management from enrollment to result processing for schools and training providers.",
                        Features = new List<string>
                        {
                            "Student & trainee enrollment",
                            "Attendance tracking",
                            "Course & batch management",
                            "Result & performance records"
                        },
                        Tech = new List<string> { "C#", "ASP.NET", "Angular", "MS SQL", "Bootstrap" }
                    },
                    new Project
                    {
                        Title = "Exam Management System",
                        Client = "Symphony Softtech",
                        ClientTag = "Internal",
                        Icon = "📝",
                        Color = "#da77f2",
                        IsFeatured = false,
                        Description = "Exam scheduling, result processing, and student performance tracking with large dataset management.",
                        LongDescription = "Complete exam lifecycle management with scheduling, seating, result calculation, and analytics.",
                        Features = new List<string>
                        {
                            "Exam scheduling & seating",
                            "Result processing & grade calculation",
                            "Performance analytics",
                            "Efficient database for large datasets"
                        },
                        Tech = new List<string> { "C#", ".NET", "MS SQL", "Kendo UI", "JavaScript" }
                    }
                },

                Skills = new List<SkillGroup>
                {
                    new SkillGroup { Category = "Languages",  Color = "#6c63ff", Items = new List<string> { "C#", "JavaScript" } },
                    new SkillGroup { Category = "Frameworks", Color = "#ff6b6b", Items = new List<string> { ".NET Framework", "ASP.NET MVC", "Angular" } },
                    new SkillGroup { Category = "Frontend",   Color = "#43e97b", Items = new List<string> { "HTML5", "CSS3", "Bootstrap", "Kendo UI" } },
                    new SkillGroup { Category = "Databases",  Color = "#ffa94d", Items = new List<string> { "MS SQL Server", "MongoDB" } },
                    new SkillGroup { Category = "Tools",      Color = "#74c0fc", Items = new List<string> { "Visual Studio", "Git", "Postman", "Swagger", "Crystal Reports" } },
                    new SkillGroup { Category = "Soft Skills",Color = "#da77f2", Items = new List<string> { "Problem Solving", "Teamwork", "Communication", "Quick Learner", "Time Management" } }
                },

                Educations = new List<Education>
                {
                    new Education
                    {
                        Degree = "Diploma in Computer Science Engineering",
                        Institution = "Shariatpur Polytechnic Institute",
                        Period = "2019 — 2023",
                        Grade = "GPA 3.28 / 4.00"
                    },
                    new Education
                    {
                        Degree = "Secondary School Certificate (SSC)",
                        Institution = "Nagerpara ML High School",
                        Period = "2017 — 2019",
                        Grade = "GPA 4.11 / 5.00"
                    }
                }
            };

            return View(model);
        }

        public ActionResult About()
        {
            return RedirectToAction("Index");
        }

        public ActionResult Contact()
        {
            return RedirectToAction("Index");
        }
    }
}