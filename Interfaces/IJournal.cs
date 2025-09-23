

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryBeginners.Models;
using CodesByAniz.Tools;

namespace InventoryBeginners.Interfaces
{
    public interface IJournal
    {
        PaginatedList<Journal> GetItems(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Journal GetItem(int id); // read particular item

        bool Create(Journal supplier);
        bool Edit(Journal supplier);
        bool Delete(Journal supplier);
        public bool IsPoNumberExists(string poNumber);
        public bool IsPoNumberExists(string poNumber, int id);

        public bool IsQuotationNumberExists(string qoNumber);
        public bool IsQuotationNumberExists(string qoNumber, int id);

        public string GetErrors();
    }
}

