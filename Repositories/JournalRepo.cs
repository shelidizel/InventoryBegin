


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryBeginners.Data;
using InventoryBeginners.Interfaces;
using InventoryBeginners.Models;
using Microsoft.EntityFrameworkCore;
using CodesByAniz.Tools;

namespace InventoryBeginners.Repositories
{
    public class JournalRepo : IJournal
    {
        private readonly InventoryContext _context;

        private string _errors = "";
        public JournalRepo(InventoryContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(Journal PoHeader)
        {
            bool retVal = false;
            

            try
            {
                _context.PoHeaders.Add(PoHeader);
                _context.SaveChanges();
                return retVal;
            }
            catch (Exception ex)
            {
                
                if (ex.InnerException != null) 
                { 
                    _errors += "Create Action Failed " + ex.InnerException.Message;
                }
                else
                {
                    _errors += "Create Action Failed " +  ex.Message;
                }

            }
            return retVal;
                
        }

        public bool Delete(Journal PoHeader)
        {

            _context.PoHeaders.Attach(PoHeader);
            _context.Entry(PoHeader).State = EntityState.Deleted;
            _context.SaveChanges();
            return false;
        }

        public bool Edit(Journal PoHeader)
        {
            _context.PoHeaders.Attach(PoHeader);
            _context.Entry(PoHeader).State = EntityState.Modified;
            _context.SaveChanges();
            return false;
        }


        private List<Journal> DoSort(List<Journal> items, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "ponumber")
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(n => n.PoNumber).ToList();
                else
                    items = items.OrderByDescending(n => n.PoNumber).ToList();
            }
            else if (SortProperty.ToLower() == "quotationnumber")
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(n => n.QuotationNumber).ToList();
                else
                    items = items.OrderByDescending(n => n.QuotationNumber).ToList();
            }
            else
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(d => d.PoDate).ToList();
                else
                    items = items.OrderByDescending(d => d.PoDate).ToList();
            }

            return items;
        }

        public PaginatedList<Journal> GetItems(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Journal> items;

            if (SearchText != "" && SearchText != null)
            {
                items = _context.PoHeaders.Where(n => n.PoNumber.Contains(SearchText) || n.QuotationNumber.Contains(SearchText))
                    .Include(s => s.Supplier)
                    .Include(c => c.Currency)
                    .Include(f => f.POCurrency)
                    .ToList();
            }
            else
                items = _context.PoHeaders
                    .Include(s => s.Supplier)
                    .Include(c => c.Currency)
                    .Include(f => f.POCurrency)
                    .ToList();
        


        items = DoSort(items, SortProperty, sortOrder);

            PaginatedList<Journal> retItems = new PaginatedList<Journal>(items, pageIndex, pageSize);

            return retItems;
        }

        public Journal GetItem(int id)
        {
            Journal item = _context.PoHeaders.Where(u => u.Id == id)
                .Include(p => p.JournalBSs)
                .Include(p => p.JournalPLs)
                .FirstOrDefault();


            return item;
        }


      



    

        public bool IsPoNumberExists(string ponumber)
        {
            int ct = _context.PoHeaders.Where(n => n.PoNumber.ToLower() == ponumber.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
        public bool IsPoNumberExists(string ponumber, int id=0)
        {
            if (id == 0)
                return IsPoNumberExists(ponumber);
            var poHeads = _context.PoHeaders.Where(n => n.PoNumber == ponumber).Max(cd => cd.Id);
            if (poHeads == 0 || poHeads == id)
                return false;
            else
                return true;
        }
        public bool IsQuotationNumberExists(string quotationNumber)
        {
            int ct = _context.PoHeaders.Where(n => n.QuotationNumber.ToLower() == quotationNumber.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
        public bool IsQuotationNumberExists(string quotationNumber, int id=0)
        {
            if (id == 0)
                return IsQuotationNumberExists(quotationNumber);
            var strQuotationNumber = _context.PoHeaders.Where(n => n.QuotationNumber == quotationNumber).Max(nm => nm.Id);
            if (strQuotationNumber == 0 || strQuotationNumber == id)
                return false;
            else
                return true;
        }


        public string GetErrors()
        {
            return _errors;
        }

        
    }
}
