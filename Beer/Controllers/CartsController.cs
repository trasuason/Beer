using Beer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Beer.Controllers
{
    public class CartsController : Controller
    {
        // GET: Carts
        public ActionResult Index()
        {
            BeerShopDBEntities db= new BeerShopDBEntities();
            List<Carts> cart = db.Carts.ToList();
            return View(cart);
        }
    }
}