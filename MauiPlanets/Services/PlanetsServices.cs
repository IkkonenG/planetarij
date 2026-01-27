using MauiPlanets.Models;

namespace MauiPlanets.Services
{
    internal class PlanetsServices
    {
        private static List<Planet> planets = new()
        {
            new()
            {
                Name = "Mercury",
                Subtitle = "The smallest planet",
                HeroImage = "mercury.png",
                NasaUrl = "https://science.nasa.gov/mercury/",
                Description = "Mercury is the first planet from the Sun and the smallest in the Solar System.",
                AccentColorStart = Color.FromArgb("#353535"),
                AccentColorEnd = Color.FromArgb("#8d9098"),
                Images = new()
                {
                    "https://science.nasa.gov/wp-content/uploads/2023/11/mercury-messenger-globe-pia15162.jpg"
                }
            },

            new()
            {
                Name = "Venus",
                Subtitle = "The pressure cooker",
                HeroImage = "venus.png",
                NasaUrl = "https://science.nasa.gov/venus/",
                Description = "Venus is the second planet from the Sun and has a very dense atmosphere.",
                AccentColorStart = Color.FromArgb("#a6393b"),
                AccentColorEnd = Color.FromArgb("#d17f21"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/8/85/Venus_globe.jpg"
                }
            },

            new()
            {
                Name = "Earth",
                Subtitle = "The cradle of life",
                HeroImage = "earth.png",
                NasaUrl = "https://science.nasa.gov/earth/",
                Description = "Earth is the only planet known to support life.",
                AccentColorStart = Color.FromArgb("#0e3d68"),
                AccentColorEnd = Color.FromArgb("#2e97c7"),
                Images = new()
                {
                    "https://images-assets.nasa.gov/image/GSFC_20171208_Archive_e002131/GSFC_20171208_Archive_e002131~large.jpg"
                }
            },

            new()
            {
                Name = "Mars",
                Subtitle = "The red beauty",
                HeroImage = "mars.png",
                NasaUrl = "https://science.nasa.gov/mars/",
                Description = "Mars is often called the Red Planet.",
                AccentColorStart = Color.FromArgb("#a23036"),
                AccentColorEnd = Color.FromArgb("#eb3333"),
                Images = new()
                {
                    "https://www.worldatlas.com/r/w1300-q80/upload/bb/c3/32/shutterstock-1041249343.jpg"
                }
            },

            new()
            {
                Name = "Jupiter",
                Subtitle = "The gas giant",
                HeroImage = "jupiter.png",
                NasaUrl = "https://science.nasa.gov/jupiter/",
                Description = "Jupiter is the largest planet in the Solar System.",
                AccentColorStart = Color.FromArgb("#9d4a40"),
                AccentColorEnd = Color.FromArgb("#cd8026"),
                Images = new()
                {
                    "https://solarsystem.nasa.gov/system/feature_items/images/11_Full_Jupiter-800.jpg"
                }
            },

            new()
            {
                Name = "Saturn",
                Subtitle = "The ring planet",
                HeroImage = "saturn.png",
                NasaUrl = "https://science.nasa.gov/saturn/",
                Description = "Saturn is famous for its beautiful rings.",
                AccentColorStart = Color.FromArgb("#996237"),
                AccentColorEnd = Color.FromArgb("#c6502f"),
                Images = new()
                {
                    "https://solarsystem.nasa.gov/system/feature_items/images/151_saturn_carousel_1.jpg"
                }
            },

            new()
            {
                Name = "Uranus",
                Subtitle = "The ice giant",
                HeroImage = "uranus.png",
                NasaUrl = "https://science.nasa.gov/uranus/",
                Description = "Uranus rotates on its side.",
                AccentColorStart = Color.FromArgb("#4a6b7c"),
                AccentColorEnd = Color.FromArgb("#8fbcd4"),
                Images = new()
                {
                    "https://solarsystem.nasa.gov/system/feature_items/images/88_carousel_uranus.jpg"
                }
            },

            new()
            {
                Name = "Neptune",
                Subtitle = "The god of the sea",
                HeroImage = "neptune.png",
                NasaUrl = "https://science.nasa.gov/neptune/",
                Description = "Neptune is the farthest planet from the Sun.",
                AccentColorStart = Color.FromArgb("#0c293d"),
                AccentColorEnd = Color.FromArgb("#26abe0"),
                Images = new()
                {
                    "https://solarsystem.nasa.gov/system/feature_items/images/82_carousel_neptune_1.jpg"
                }
            },

            // ===== DWARF PLANETS =====

            new()
            {
                Name = "Pluto",
                Subtitle = "The dwarf planet",
                HeroImage = "pluto.png",
                NasaUrl = "https://science.nasa.gov/dwarf-planets/pluto/",
                Description = "Pluto is a dwarf planet in the Kuiper belt.",
                AccentColorStart = Color.FromArgb("#2b2b2b"),
                AccentColorEnd = Color.FromArgb("#6d6d6d"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/e/ef/Pluto_in_True_Color_-_High-Res.jpg"
                }
            },

            new()
            {
                Name = "Ceres",
                Subtitle = "The inner dwarf",
                HeroImage = "ceres.png",
                NasaUrl = "https://science.nasa.gov/dwarf-planets/ceres/",
                Description = "Ceres is the largest object in the asteroid belt.",
                AccentColorStart = Color.FromArgb("#4b4f55"),
                AccentColorEnd = Color.FromArgb("#1f2328"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/5/5d/Ceres_-_RC3_-_Haulani_Crater.jpg"
                }
            },

            new()
            {
                Name = "Haumea",
                Subtitle = "The fast spinner",
                HeroImage = "haumea.png",
                NasaUrl = "https://science.nasa.gov/dwarf-planets/haumea/",
                Description = "Haumea has an elongated shape due to fast rotation.",
                AccentColorStart = Color.FromArgb("#2a4d6b"),
                AccentColorEnd = Color.FromArgb("#0b1f2d"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/9/9c/Haumea_Rotation.gif"
                }
            },

            new()
            {
                Name = "MakeMake",
                Subtitle = "The bright dwarf",
                HeroImage = "makemake.png",
                NasaUrl = "https://science.nasa.gov/dwarf-planets/makemake/",
                Description = "Makemake is a dwarf planet in the Kuiper belt.",
                AccentColorStart = Color.FromArgb("#a6393b"),
                AccentColorEnd = Color.FromArgb("#d17f21"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/2/29/Makemake_artist%27s_impression.jpg"
                }
            },

            new()
            {
                Name = "Eris",
                Subtitle = "The largest dwarf",
                HeroImage = "eris.png",
                NasaUrl = "https://science.nasa.gov/dwarf-planets/eris/",
                Description = "Eris is one of the most massive dwarf planets.",
                AccentColorStart = Color.FromArgb("#3a3f5c"),
                AccentColorEnd = Color.FromArgb("#111422"),
                Images = new()
                {
                    "https://upload.wikimedia.org/wikipedia/commons/d/dc/Eris_and_dysnomia2.jpg"
                }
            }
        };

        public static List<Planet> GetFeaturedPlanets()
        {
            return planets
                .OrderBy(p => Guid.NewGuid())
                .Take(2)
                .ToList();
        }

        public static List<Planet> GetAllPlanets() => planets;
    }
}