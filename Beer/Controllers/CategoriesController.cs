using Beer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Beer.Controllers
{
    public class CategoriesController : Controller
    {
        // GET: Categories
        public ActionResult Index()
        {
            BeerShopDBEntities db=new BeerShopDBEntities();
            List<Categories> category= db.Categories.ToList();

            return View(category);
        }
    }
}   