using Beer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Beer.Controllers
{
    public class ProductsController : Controller
    {
        // GET: Products
        public ActionResult Index(string search="")
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            //List<Products> products = db.Products.ToList();
            List<Products> products = db.Products.Where(row => row.ProductName.Contains(search)).ToList();
            ViewBag.Search = search;

            
            return View(products);
        }
        public ActionResult Detail(int?id)
        {
            BeerShopDBEntities db= new BeerShopDBEntities();
            Products pro= db.Products.Where(row=>row.ProductId == id).FirstOrDefault();
            return View(pro);

        }
        public ActionResult Create()
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            ViewBag.CategoryList = new SelectList(db.Categories, "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]
        public ActionResult Create(Products product)
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            if (!ModelState.IsValid)
            {
                return Content("Model lỗi");
            }

            db.Products.Add(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            Products product = db.Products.Where(row => row.ProductId == id).FirstOrDefault();

            return View(product);
        }
        [HttpPost]
        public ActionResult Edit(Products pro)
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            Products product = db.Products.Where(row => row.ProductId == pro.ProductId).FirstOrDefault();
            product.ProductName= pro.ProductName;
            product.ProductId = pro.ProductId;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            BeerShopDBEntities db = new BeerShopDBEntities();

            Products product = db.Products.FirstOrDefault(row => row.ProductId == id);

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            return View(product);
        }
        [HttpPost]

        public ActionResult Delete(int id, Products P)
        {
            BeerShopDBEntities db = new BeerShopDBEntities();
            Products product = db.Products.Where(row => row.ProductId == id).FirstOrDefault();
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
