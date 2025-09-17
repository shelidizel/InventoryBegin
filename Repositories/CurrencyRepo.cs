using CodesByAniz.Tools;
using InventoryBeginners.Data;
using InventoryBeginners.Interfaces;
using InventoryBeginners.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryBeginners.Repositories
{
    public class CurrencyRepo : ICurrency
    {

        private readonly InventoryContext _context;

        private string _errors = "";


        public CurrencyRepo(InventoryContext context)
        {
            _context = context;
        }
        public bool Create(Currency currency)
        {
            try
            {
                if (!IsDescriptionValid(currency)) return false;
                if (IsItemExists(currency)) return false;

                _context.Currencies.Add(currency);
                _context.SaveChanges();
                return true;
            } 
            catch (Exception ex)
            {
                _errors = "Create Failed : Sql exception occured " + ex.Message;
                return false;
            }
        }

        public bool Delete(Currency currency)
        {
            try
            {
                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Deleted;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _errors = "Delete Failed : Sql exception occured " + ex.Message;
                return false;
            }
        }

        public bool Edit(Currency currency)
        {
            try
            {


                if(!IsDescriptionValid(currency)) return false;
                if (IsItemExists(currency.Name, currency.Id)) return false;


                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Modified;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _errors = "Edit Failed : Sql exception occured " + ex.Message;
                return false;
            }
        }

        public string GetErrors()
        {
            return _errors;
        }

        private List<Currency> DoSort(List<Currency> items, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "name")
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(n => n.Name).ToList();
                else
                    items = items.OrderByDescending(n => n.Name).ToList();
            }
            else
            {
                if (sortOrder == SortOrder.Ascending)
                    items = items.OrderBy(d => d.Description).ToList();
                else
                    items = items.OrderByDescending(d => d.Description).ToList();
            }

            return items;
        }

        public Currency GetItem(int id)
        {
            Currency item = _context.Currencies.Where(u => u.Id == id).FirstOrDefault();
            return item;
        }

        public PaginatedList<Currency> GetItems(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Currency> items;

            if (SearchText != "" && SearchText != null)
            {
                items = _context.Currencies.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                items = _context.Currencies.ToList();

            items = DoSort(items, SortProperty, sortOrder);

            PaginatedList<Currency> retItems = new PaginatedList<Currency>(items, pageIndex, pageSize);

            return retItems;
        }

        public bool IsCurrencyCombExists(int srcCurrencyId, int excCurrencyId)
        {
            int ct = _context.Currencies.Where(n => n.Id == srcCurrencyId && n.ExchangeCurrencyId == excCurrencyId).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsItemExists(string name)
        {
            int ct = _context.Currencies.Where(n => n.Name == name).Count();
            if (ct > 0)
            {
                _errors = " Name " + name + " Exists Already";
                return true;
            }
            else
                return false;
        }

        public bool IsItemExists(string name, int Id)
        {
            int ct = _context.Currencies.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
            {
                _errors = " Name " + name + " Exists Already";
                return true;
            }    
                
            else
                return false;
        }

        //rulles
        private bool IsDescriptionValid(Currency item)
        {
            if (item.Description.Length < 4 || item.Description == null)
            { 
                _errors = "Description Must be atleast 4 Characters";
                return false;
            }
            return true;
        }

        private bool IsItemExists(Currency Item)
        {
            int ct = _context.Currencies.Where(n => n.Name == Item.Name).Count();
            if (ct > 0)
            {
                _errors =  " Name " + Item.Name + " Exists Already";
                return true;
            }
            else 
                return false;
        }
    }
}
