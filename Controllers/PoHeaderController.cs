using CodesByAniz.Tools;
using InventoryBeginners.Interfaces;
using InventoryBeginners.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryBeginners.Controllers
{
    public class PoHeaderController : Controller
    {


        private readonly IPurchaseOrder _Repo;

        private readonly IProduct _productRepo;

        private readonly ISupplier _supplierRepo;

        private readonly ICurrency _currencyRepo;

        
        public PoHeaderController(IPurchaseOrder repo, IProduct productRepo, ISupplier supplierRepo, ICurrency currencyRepo)
        {
            _Repo = repo;
            _productRepo = productRepo;
            _supplierRepo = supplierRepo;
            _currencyRepo = currencyRepo;
          
        }

        public IActionResult Index(string sortExpression = "", string SearchText = "", int pg = 1, int pageSize = 5)
        {
            SortModel sortModel = new SortModel();
            sortModel.AddColumn("po number");
            sortModel.AddColumn("description");
            sortModel.ApplySort(sortExpression);
            ViewData["sortModel"] = sortModel;

            ViewBag.SearchText = SearchText;

            PaginatedList<PoHeader> items = _Repo.GetItems(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);


            var pager = new PagerModel(items.TotalRecords, pg, pageSize);
            pager.SortExpression = sortExpression;
            this.ViewBag.Pager = pager;


            TempData["CurrentPage"] = pg;


            return View(items);
        }



        public IActionResult Create()
        {

            PoHeader item = new PoHeader();
            item.PoDetails.Add(new PoDetail() { Id = 1 });
            ViewBag.ProductList = GetProducts();
            ViewBag.SupplierList = GetSuppliers();
            ViewBag.CurrencyList = GetCurrencies();
            return View(item);

        }

        [HttpPost]
        public IActionResult Create(PoHeader item)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {

                bolret = _Repo.Create(item);

            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }
            if (bolret == false)
            {
                errMessage = errMessage + " " + _Repo.GetErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(item);
            }
            else
            {
                TempData["SuccessMessage"] = "" + item.PoNumber + " Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        private List<SelectListItem> GetProducts() 
        { 
            var lstProducts = new List<SelectListItem>();

            PaginatedList<Product> products = _productRepo.GetItems("Name", SortOrder.Ascending, "", 1, 1000);

            lstProducts = products.Select(ut => new SelectListItem()
            {
                Value = ut.Code.ToString(),
                Text = ut.Name
            }).ToList();

            var defItem =  new SelectListItem()
            {
                Value = "",
                Text = "------- Select Product ------"
            };

            lstProducts.Insert(0, defItem);

            return lstProducts;
        }

        private List<SelectListItem> GetSuppliers()
        {
            var listSuppliers = new List<SelectListItem>();

            PaginatedList<Supplier> suppliers = _supplierRepo.GetItems("Name", SortOrder.Ascending, "", 1, 1000);

            listSuppliers = suppliers.Select(ut => new SelectListItem()
            {
                Value = ut.Id.ToString(),
                Text = ut.Name,
            }).ToList();

            var defItem = new SelectListItem()
            {
                Value = "",
                Text = "------- Select Supplier ------"
            };

            listSuppliers.Insert(0, defItem);

            return listSuppliers;
           
        }

        private List<SelectListItem> GetCurrencies()
        {
            var listCurrencies = new List<SelectListItem>();

            PaginatedList<Currency> currencies = _currencyRepo.GetItems("Name", SortOrder.Ascending, "", 1, 1000);

            listCurrencies = currencies.Select(ut => new SelectListItem()
            {
                Value = ut.Id.ToString(),
                Text = ut.Name,
            }).ToList();

            var defItem = new SelectListItem()
            {
                Value = "",
                Text = "------- Select Currency ------"
            };

            listCurrencies.Insert(0, defItem);

            return listCurrencies;

        }

    }
}
