using Microsoft.EntityFrameworkCore;
using SnapFolio.Domain.Entities;

namespace SnapFolio.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (!await context.Profiles.AnyAsync(cancellationToken))
        {
            var profile = new Profile
            {
                FullName = "Alexander Chen",
                Title = "UI/UX Designer, Web Developer, Brand Strategist, Creative Director",
                Intro = "Passionate about creating exceptional digital experiences that blend innovative design with functional development.",
                AboutText = "Driven software architect and creative developer with expertise in building scalable, user-centric web applications and digital brand experiences.",
                ProfileImageUrl = "assets/img/profile/profile-2.webp",
                Email = "contact@example.com",
                Phone = "+1 (555) 123-4567",
                Location = "San Francisco, CA",
                BirthDate = new DateTime(1995, 5, 14),
                Website = "https://snapfolio.example.com",
                IsAvailableForFreelance = true,
                SocialLinks =
                [
                    new SocialLink { Platform = "Dribbble", Url = "https://dribbble.com", Icon = "bi bi-dribbble" },
                    new SocialLink { Platform = "Behance", Url = "https://behance.net", Icon = "bi bi-behance" },
                    new SocialLink { Platform = "GitHub", Url = "https://github.com", Icon = "bi bi-github" },
                    new SocialLink { Platform = "LinkedIn", Url = "https://linkedin.com", Icon = "bi bi-linkedin" }
                ]
            };

            await context.Profiles.AddAsync(profile, cancellationToken);
        }

        if (!await context.Counters.AnyAsync(cancellationToken))
        {
            await context.Counters.AddRangeAsync(
                [
                    new Counter { Title = "Happy Clients", Value = 232, Icon = "bi bi-emoji-smile" },
                    new Counter { Title = "Projects Completed", Value = 521, Icon = "bi bi-journal-richtext" },
                    new Counter { Title = "Hours Of Support", Value = 1463, Icon = "bi bi-headset" },
                    new Counter { Title = "Hard Workers", Value = 15, Icon = "bi bi-people" }
                ],
                cancellationToken);
        }

        if (!await context.Skills.AnyAsync(cancellationToken))
        {
            await context.Skills.AddRangeAsync(
                [
                    new Skill { Name = "HTML/CSS", Percentage = 95 },
                    new Skill { Name = "JavaScript", Percentage = 85 },
                    new Skill { Name = "React", Percentage = 80 },
                    new Skill { Name = "C# / ASP.NET Core", Percentage = 90 },
                    new Skill { Name = "Python", Percentage = 70 },
                    new Skill { Name = "SQL Server", Percentage = 85 }
                ],
                cancellationToken);
        }

        if (!await context.Experiences.AnyAsync(cancellationToken))
        {
            await context.Experiences.AddRangeAsync(
                [
                    new Experience
                    {
                        Position = "Senior Software Architect",
                        Company = "Tech Innovations Inc.",
                        StartDate = new DateTime(2022, 1, 1),
                        EndDate = null,
                        Description = "Lead architectural design and implementation of enterprise-scale cloud-native web applications."
                    },
                    new Experience
                    {
                        Position = "Lead Developer",
                        Company = "Digital Solutions Corp.",
                        StartDate = new DateTime(2019, 1, 1),
                        EndDate = new DateTime(2022, 1, 1),
                        Description = "Spearheaded flagship product development and CI/CD automation across multiple engineering teams."
                    }
                ],
                cancellationToken);
        }

        if (!await context.Educations.AnyAsync(cancellationToken))
        {
            await context.Educations.AddRangeAsync(
                [
                    new Education
                    {
                        Degree = "Master of Science in Computer Science",
                        Institution = "Stanford University",
                        StartDate = new DateTime(2017, 9, 1),
                        EndDate = new DateTime(2019, 6, 1),
                        Description = "Specialized in Artificial Intelligence and Distributed Systems."
                    },
                    new Education
                    {
                        Degree = "Bachelor of Science in Software Engineering",
                        Institution = "MIT",
                        StartDate = new DateTime(2013, 9, 1),
                        EndDate = new DateTime(2017, 6, 1),
                        Description = "Graduated with honors."
                    }
                ],
                cancellationToken);
        }

        if (!await context.ProjectCategories.AnyAsync(cancellationToken) && !await context.Projects.AnyAsync(cancellationToken))
        {
            var photography = new ProjectCategory { Name = "Photography" };
            var design = new ProjectCategory { Name = "Design" };
            var automotive = new ProjectCategory { Name = "Automotive" };
            var nature = new ProjectCategory { Name = "Nature" };

            await context.ProjectCategories.AddRangeAsync([photography, design, automotive, nature], cancellationToken);

            await context.Projects.AddRangeAsync(
                [
                    new Project
                    {
                        Title = "Capturing Moments",
                        Description = "Editorial portrait photography showcase with minimal framing and warm natural lighting.",
                        ImageUrl = "assets/img/portfolio/portfolio-portrait-1.webp",
                        ProjectUrl = "https://example.com/projects/capturing-moments",
                        ProjectCategory = photography
                    },
                    new Project
                    {
                        Title = "Woodcraft Design",
                        Description = "Bespoke web experience and brand identity system crafted for an artisan studio.",
                        ImageUrl = "assets/img/portfolio/portfolio-2.webp",
                        ProjectUrl = "https://example.com/projects/woodcraft-design",
                        ProjectCategory = design
                    },
                    new Project
                    {
                        Title = "Classic Beauty",
                        Description = "Automotive visual storytelling campaign highlighting timeless mechanical craftsmanship.",
                        ImageUrl = "assets/img/portfolio/portfolio-portrait-2.webp",
                        ProjectUrl = "https://example.com/projects/classic-beauty",
                        ProjectCategory = automotive
                    },
                    new Project
                    {
                        Title = "Natural Growth",
                        Description = "Environmental documentary series capturing organic textures and seasonal landscapes.",
                        ImageUrl = "assets/img/portfolio/portfolio-portrait-4.webp",
                        ProjectUrl = "https://example.com/projects/natural-growth",
                        ProjectCategory = nature
                    },
                    new Project
                    {
                        Title = "Urban Stories",
                        Description = "Street photography collection exploring modern architecture and city rhythm.",
                        ImageUrl = "assets/img/portfolio/portfolio-5.webp",
                        ProjectUrl = "https://example.com/projects/urban-stories",
                        ProjectCategory = photography
                    },
                    new Project
                    {
                        Title = "Digital Experience",
                        Description = "Interactive product design system built for cross-platform web applications.",
                        ImageUrl = "assets/img/portfolio/portfolio-6.webp",
                        ProjectUrl = "https://example.com/projects/digital-experience",
                        ProjectCategory = design
                    }
                ],
                cancellationToken);
        }

        if (!await context.Services.AnyAsync(cancellationToken))
        {
            await context.Services.AddRangeAsync(
                [
                    new Service
                    {
                        Title = "Creative Branding",
                        Description = "Cohesive visual identities, typography systems, and brand guidelines tailored for digital products.",
                        Icon = "bi bi-palette"
                    },
                    new Service
                    {
                        Title = "Design Systems",
                        Description = "Scalable UI component libraries and design tokens that unify engineering and design teams.",
                        Icon = "bi bi-gem"
                    },
                    new Service
                    {
                        Title = "Marketing Strategies",
                        Description = "Data-informed positioning and digital campaign architecture to accelerate audience growth.",
                        Icon = "bi bi-megaphone"
                    },
                    new Service
                    {
                        Title = "Digital Platforms",
                        Description = "Full-stack ASP.NET Core MVC applications built with clean architecture and reliable performance.",
                        Icon = "bi bi-code-slash"
                    },
                    new Service
                    {
                        Title = "Growth Acceleration",
                        Description = "Conversion optimization, analytics instrumentation, and iterative product improvements.",
                        Icon = "bi bi-graph-up"
                    },
                    new Service
                    {
                        Title = "Media Solutions",
                        Description = "Art direction and high-impact visual assets for web launches and product showcases.",
                        Icon = "bi bi-camera-video"
                    }
                ],
                cancellationToken);
        }

        if (!await context.Testimonials.AnyAsync(cancellationToken))
        {
            await context.Testimonials.AddRangeAsync(
                [
                    new Testimonial
                    {
                        ClientName = "Rachel Bennett",
                        ClientJobTitle = "Strategy Director",
                        Content = "Implementing innovative strategies has revolutionized our approach to market challenges and competitive positioning.",
                        PhotoUrl = "assets/img/person/person-f-7.webp"
                    },
                    new Testimonial
                    {
                        ClientName = "Daniel Morgan",
                        ClientJobTitle = "Chief Innovation Officer",
                        Content = "Exceptional service delivery and innovative solutions have transformed our business operations, leading to remarkable growth.",
                        PhotoUrl = "assets/img/person/person-m-7.webp"
                    },
                    new Testimonial
                    {
                        ClientName = "Emma Thompson",
                        ClientJobTitle = "Digital Lead",
                        Content = "Strategic partnership has enabled seamless digital transformation and operational excellence.",
                        PhotoUrl = "assets/img/person/person-f-8.webp"
                    },
                    new Testimonial
                    {
                        ClientName = "Christopher Lee",
                        ClientJobTitle = "Technical Director",
                        Content = "Professional expertise and dedication have significantly improved our project delivery timelines and quality metrics.",
                        PhotoUrl = "assets/img/person/person-m-8.webp"
                    },
                    new Testimonial
                    {
                        ClientName = "Olivia Carter",
                        ClientJobTitle = "Product Manager",
                        Content = "Collaborative approach and industry expertise have revolutionized our product development cycle.",
                        PhotoUrl = "assets/img/person/person-f-9.webp"
                    },
                    new Testimonial
                    {
                        ClientName = "Nathan Brooks",
                        ClientJobTitle = "UX Director",
                        Content = "Innovative approach to user experience design has significantly enhanced our platform engagement metrics.",
                        PhotoUrl = "assets/img/person/person-m-13.webp"
                    }
                ],
                cancellationToken);
        }

        if (context.ChangeTracker.HasChanges())
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}

