using System.Collections.Generic;
using System.Web.Mvc;
using RakibulPortfolio.Models;

namespace RakibulPortfolio.Controllers
{
    public class HomeController : Controller
    {
        // ── shared data ────────────────────────────────────────────────
        private static PortfolioViewModel BuildModel()
        {
            return new PortfolioViewModel
            {
                Personal = new PersonalInfo
                {
                    Name = "Rakibul Islam Tusar",
                    Title = "Jr. Software Developer",
                    Tagline = "Building scalable .NET systems & real-world business solutions",
                    Location = "Dhaka, Bangladesh",
                    Email = "rakibulislamtusar7@gmail.com",
                    Phone = "01612264439",
                    GitHub = "https://github.com/",        // ← তোমার link
                    LinkedIn = "https://linkedin.com/in/",   // ← তোমার link
                    Bio = "Passionate .NET developer with 2+ years of experience building enterprise management systems. I specialize in C#, ASP.NET, and MS SQL Server — turning complex business requirements into clean, efficient software.",
                    ProfileImage = "~/Content/Images/profile.png"
                },

                // ── About photos ──────────────────────────────────────
                AboutPhotos = new List<AboutPhoto>
                {
                    new AboutPhoto
                    {
                        ImageUrl    = "~/Content/Images/about1.jpg",
                        Heading     = "Annual Conference 2025",
                        Description = "Representing Symphony Softtech Ltd at the annual company conference. Presented project updates and contributed to strategic planning discussions.",
                        Year        = "2025"
                    },
                    new AboutPhoto
                    {
                        ImageUrl    = "~/Content/Images/about2.jpg",
                        Heading     = "Office Life at Symphony",
                        Description = "Day-to-day at Symphony Softtech Ltd — building enterprise solutions, collaborating with the team, and always learning something new.",
                        Year        = "2026"
                    },
                    new AboutPhoto
                    {
                        ImageUrl    = "~/Content/Images/about3.jpg",
                        Heading     = "Training & Development",
                        Description = "Participating in Symphony Softtech's internal training sessions to stay updated with the latest development practices and technologies.",
                        Year        = "2026"
                    },
                    new AboutPhoto
                    {
                        ImageUrl    = "~/Content/Images/about4.jpg",
                        Heading     = "Team Collaboration",
                        Description = "Working closely with colleagues at Symphony Softtech to deliver high-quality software solutions on time.",
                        Year        = "2026"
                    }
                },

                // ── Experience ────────────────────────────────────────
                Experiences = new List<Experience>
                {
                    new Experience
                    {
                        Company    = "Symphony Softtech Ltd",
                        Role       = "Jr. Software Developer",
                        Period     = "Jan 2025 — Present",
                        IsCurrent  = true,
                        Highlights = new List<string>
                        {
                            "Led development of Distribution Management System (DMS) for Osaka — handling module development, business logic, and complex database operations",
                            "Led development of Tailoring Management System for FitElegance — managing customer orders, measurements, and full delivery lifecycle",
                            "Contributed to Hospital Management System — built patient UI (MVC), connected Core API for data, implemented booking and patient information modules independently",
                            "Developed Exam Management System (MCQ-based) and Task Management System",
                            "Designed and implemented MS SQL databases for multiple enterprise projects",
                            "Built real-time chat systems for user-to-user and group communication"
                        },
                        Tech = new List<string> { "C#", ".NET", "MS SQL", "Kendo UI", "JavaScript", "Bootstrap" }
                    },
                    new Experience
                    {
                        Company    = "US Software Limited",
                        Role       = "Software Engineer Intern",
                        Period     = "Apr 2024 — Dec 2024",
                        IsCurrent  = false,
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
                        Company    = "Tactsoft Limited",
                        Role       = "Software Engineer Intern",
                        Period     = "Sep 2023 — Jan 2024",
                        IsCurrent  = false,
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

                // ── Projects ──────────────────────────────────────────
                Projects = new List<Project>
                {
                    new Project
                    {
                        Title          = "Distribution Management System",
                        Client         = "Osaka",
                        ClientTag      = "Enterprise Client",
                        Icon           = "📦",
                        Color          = "#6c63ff",
                        IsFeatured     = true,
                        ThumbnailImage = "~/Content/Images/dms.jpg",
                        MyRole         = "Concern Person & Lead Developer — responsible for full module development, business logic design, and database architecture.",
                        Impact         = "Digitized the complete distribution workflow for Osaka, reducing manual errors and enabling real-time sales & inventory visibility.",
                        Description    = "A comprehensive module-based distribution system handling the full business operations flow — from procurement to delivery.",
                        LongDescription= "Built for Osaka as the concern person, this enterprise-grade DMS handles sales orders, delivery tracking, inventory management, and reporting. The system integrates multiple business modules with a centralized MS SQL database, supporting real-time operational data across the distribution network.",
                        Features       = new List<string>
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
                        Title          = "Tailoring Management System",
                        Client         = "FitElegance",
                        ClientTag      = "Business Client",
                        Icon           = "✂️",
                        Color          = "#ff6b6b",
                        IsFeatured     = true,
                        ThumbnailImage = "",  // tailoring screenshot নেই
                        MyRole         = "Concern Person & Lead Developer — designed and built the complete system independently.",
                        Impact         = "Fully digitized FitElegance's tailoring operations — from order intake to delivery, eliminating paperwork and tracking errors.",
                        Description    = "End-to-end tailoring operations management — from customer measurements and order booking to production tracking and delivery.",
                        LongDescription= "Developed for FitElegance as the concern person, this system digitizes the entire tailoring workflow. Shop owners can manage customer profiles, record measurements, track order stages, schedule deliveries, and maintain payment records — all in one system.",
                        Features       = new List<string>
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
                        Title          = "Hospital Management System",
                        Client         = "Symphony Softtech",
                        ClientTag      = "Module Contributor",
                        Icon           = "🏥",
                        Color          = "#43e97b",
                        IsFeatured     = false,
                        ThumbnailImage = "~/Content/Images/hospital.jpg",
                        MyRole         = "Built the Patient UI (MVC) independently — connected to Core API, implemented OPD booking, patient information, and appointment modules solo. Also handled CRUD operations under senior lead.",
                        Impact         = "Delivered a fully functional patient-facing interface integrated with the hospital's core backend API.",
                        Description    = "Modules for patient records, appointments, and treatment tracking — built patient UI independently, connected to Core API.",
                        LongDescription= "Contributed to the Hospital Management System at Symphony Softtech. Independently built the patient-facing MVC UI connecting to the Core API for data retrieval. Implemented OPD booking, patient information management, and appointment modules. Also performed CRUD operations for other modules under senior developer guidance.",
                        Features       = new List<string>
                        {
                            "Patient UI built independently with MVC",
                            "Core API integration for real-time data",
                            "OPD booking & appointment management",
                            "Patient records & medical history",
                            "Department & doctor management (CRUD)",
                            "Reports & Analytics dashboard"
                        },
                        Tech = new List<string> { "C#", ".NET", "ASP.NET MVC", "Core API", "MS SQL", "Bootstrap", "JavaScript" }
                    },
                    new Project
                    {
                        Title          = "Exam Management System (MCQ)",
                        Client         = "Symphony Softtech",
                        ClientTag      = "Concern Person",
                        Icon           = "📝",
                        Color          = "#ffa94d",
                        IsFeatured     = false,
                        ThumbnailImage = "~/Content/Images/exam.jpg",
                        MyRole         = "Concern Person — led exam module development, question bank management, result processing, and analytics.",
                        Impact         = "Enabled fully automated MCQ-based exam conduction with instant result evaluation and performance analytics.",
                        Description    = "MCQ-based exam scheduling, auto-evaluation, result processing and student performance tracking.",
                        LongDescription= "Led as concern person for the Exam Management System at Symphony Softtech. Built a complete MCQ-based examination platform supporting online and offline exams with auto-evaluation, detailed result analytics, and question bank management.",
                        Features       = new List<string>
                        {
                            "Question Bank with categories & difficulty levels",
                            "MCQ exam scheduling & seating",
                            "Online / offline exam support",
                            "Auto evaluation & instant results",
                            "Student performance analytics",
                            "Security & anti-cheating measures"
                        },
                        Tech = new List<string> { "C#", ".NET", "MS SQL", "Kendo UI", "JavaScript", "Bootstrap" }
                    },
                    new Project
                    {
                        Title          = "Real-time Chat System",
                        Client         = "Internal",
                        ClientTag      = "Core Feature",
                        Icon           = "💬",
                        Color          = "#74c0fc",
                        IsFeatured     = false,
                        ThumbnailImage = "",
                        MyRole         = "Sole developer — designed and implemented full chat architecture.",
                        Impact         = "Enabled seamless real-time team communication within enterprise applications.",
                        Description    = "Full-featured real-time messaging supporting one-to-one and group communication with persistent message history.",
                        LongDescription= "Built a real-time chat application supporting private and group messaging with persistent storage in both MS SQL and MongoDB.",
                        Features       = new List<string>
                        {
                            "One-to-one private messaging",
                            "Group chat rooms",
                            "Persistent message storage (MS SQL / MongoDB)",
                            "Real-time updates via SignalR",
                            "User presence indicators"
                        },
                        Tech = new List<string> { "C#", ".NET", "SignalR", "MS SQL", "MongoDB", "JavaScript" }
                    },
                    new Project
                    {
                        Title          = "School / TSP Management System",
                        Client         = "US Software",
                        ClientTag      = "Client Project",
                        Icon           = "🏫",
                        Color          = "#da77f2",
                        IsFeatured     = false,
                        ThumbnailImage = "",
                        MyRole         = "Developer — database design, CRUD operations, and reporting modules.",
                        Impact         = "Streamlined student and trainee data management for educational institutions.",
                        Description    = "Student and trainee data management for educational institutions with complete CRUD operations.",
                        LongDescription= "Full student lifecycle management from enrollment to result processing for schools and Training Service Providers.",
                        Features       = new List<string>
                        {
                            "Student & trainee enrollment",
                            "Attendance tracking",
                            "Course & batch management",
                            "Result & performance records"
                        },
                        Tech = new List<string> { "C#", "ASP.NET", "Angular", "MS SQL", "Bootstrap" }
                    }
                },

                // ── Skills ────────────────────────────────────────────
                Skills = new List<SkillGroup>
                {
                    new SkillGroup { Category = "Languages",   Color = "#6c63ff", Items = new List<string> { "C#", "JavaScript" } },
                    new SkillGroup { Category = "Frameworks",  Color = "#ff6b6b", Items = new List<string> { ".NET Framework", "ASP.NET MVC", "Angular" } },
                    new SkillGroup { Category = "Frontend",    Color = "#43e97b", Items = new List<string> { "HTML5", "CSS3", "Bootstrap", "Kendo UI" } },
                    new SkillGroup { Category = "Databases",   Color = "#ffa94d", Items = new List<string> { "MS SQL Server", "MongoDB" } },
                    new SkillGroup { Category = "Tools",       Color = "#74c0fc", Items = new List<string> { "Visual Studio", "Git", "Postman", "Swagger", "Crystal Reports" } },
                    new SkillGroup { Category = "Soft Skills", Color = "#da77f2", Items = new List<string> { "Problem Solving", "Teamwork", "Communication", "Quick Learner", "Time Management" } }
                },

                // ── Education ─────────────────────────────────────────
                Educations = new List<Education>
                {
                    new Education
                    {
                        Degree      = "Diploma in Computer Science Engineering",
                        Institution = "Shariatpur Polytechnic Institute",
                        Period      = "2019 — 2023",
                        Grade       = "GPA 3.98 / 4.00"
                    },
                    new Education
                    {
                        Degree      = "Secondary School Certificate ( Scince )",
                        Institution = "Nagerpara ML High School",
                        Period      = "2017 — 2019",
                        Grade       = "GPA 5.00 / 5.00"
                    }
                }
            };
        }

        // ── Actions ───────────────────────────────────────────────────
        public ActionResult Index()
        {
            return View(BuildModel());
        }

        public ActionResult ProjectDetail(int id)
        {
            var model = BuildModel();
            if (id < 0 || id >= model.Projects.Count)
                return RedirectToAction("Index");

            ViewBag.Project = model.Projects[id];
            ViewBag.ProjectIndex = id;
            return View(model);
        }

        public ActionResult About() { return RedirectToAction("Index"); }
        public ActionResult Contact() { return RedirectToAction("Index"); }
    }
}
