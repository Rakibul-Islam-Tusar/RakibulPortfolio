using System.Collections.Generic;

namespace RakibulPortfolio.Models
{
    public class PersonalInfo
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Tagline { get; set; }
        public string Location { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string GitHub { get; set; }
        public string LinkedIn { get; set; }
        public string Bio { get; set; }
        public string ProfileImage { get; set; }
    }

    public class AboutPhoto
    {
        public string ImageUrl { get; set; }
        public string Heading { get; set; }
        public string Description { get; set; }
        public string Year { get; set; }
    }

    public class Experience
    {
        public string Company { get; set; }
        public string Role { get; set; }
        public string Period { get; set; }
        public bool IsCurrent { get; set; }
        public List<string> Highlights { get; set; }
        public List<string> Tech { get; set; }
    }

    public class Project
    {
        public string Title { get; set; }
        public string Client { get; set; }
        public string ClientTag { get; set; }
        public string Description { get; set; }
        public string LongDescription { get; set; }
        public List<string> Features { get; set; }
        public List<string> Tech { get; set; }
        public string Color { get; set; }
        public string Icon { get; set; }
        public bool IsFeatured { get; set; }
        public string ThumbnailImage { get; set; }
        public string MyRole { get; set; }
        public string Impact { get; set; }
    }

    public class SkillGroup
    {
        public string Category { get; set; }
        public string Color { get; set; }
        public List<string> Items { get; set; }
    }

    public class Education
    {
        public string Degree { get; set; }
        public string Institution { get; set; }
        public string Period { get; set; }
        public string Grade { get; set; }
    }

    public class PortfolioViewModel
    {
        public PersonalInfo Personal { get; set; }
        public List<AboutPhoto> AboutPhotos { get; set; }
        public List<Experience> Experiences { get; set; }
        public List<Project> Projects { get; set; }
        public List<SkillGroup> Skills { get; set; }
        public List<Education> Educations { get; set; }
    }
}
