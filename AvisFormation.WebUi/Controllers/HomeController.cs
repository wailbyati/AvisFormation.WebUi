using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AvisFormation.WebUi.Models;

namespace AvisFormation.WebUi.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Store()
        {
            var items = new List<StoreItemViewModel>
            {
                new StoreItemViewModel
                {
                    Id = 1,
                    Name = "Formation C# pour Débutants",
                    Description = "Apprenez les bases de C# et construisez vos premières applications.",
                    Price = 49.99m,
                    Category = "Développement"
                },
                new StoreItemViewModel
                {
                    Id = 2,
                    Name = "Maîtriser ASP.NET MVC",
                    Description = "Créez des applications web robustes avec ASP.NET MVC.",
                    Price = 79.99m,
                    Category = "Web"
                },
                new StoreItemViewModel
                {
                    Id = 3,
                    Name = "SQL Server Essentiel",
                    Description = "Modélisez, interrogez et optimisez vos bases de données SQL.",
                    Price = 59.99m,
                    Category = "Data"
                },
                new StoreItemViewModel
                {
                    Id = 4,
                    Name = "Docker pour les Développeurs",
                    Description = "Conteneurisez vos applications pour des déploiements plus simples.",
                    Price = 69.99m,
                    Category = "DevOps"
                }
            };

            return View(items);
        }
    }
}
