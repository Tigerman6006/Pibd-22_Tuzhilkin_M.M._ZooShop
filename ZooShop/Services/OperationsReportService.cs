
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ZooShop.Data;
using ZooShop.Entities;

namespace ZooShop.Services
{
    public class OperationsReportService
    {
        private readonly DataContext _context;

        public OperationsReportService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<ProductCategory>> GetCategoriesAsync()
        {
            return await _context.ProductCategories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<ReportTable> GetOperationsAsync(
            int categoryCode,
            DateTime dateFrom,
            DateTime dateTo)
        {
            var table = new ReportTable();

            table.Columns.Add(new ReportColumn("Дата", 2));
            table.Columns.Add(new ReportColumn("Операция", 2));
            table.Columns.Add(new ReportColumn("Товар", 3));
            table.Columns.Add(new ReportColumn("Продано, шт.", 2));
            table.Columns.Add(new ReportColumn("Сумма продаж", 2));
            table.Columns.Add(new ReportColumn("Получено, шт.", 2));
            table.Columns.Add(new ReportColumn("Сумма закупки", 2));

            // Продажи
            var sales = await _context.SaleItems
                .AsNoTracking()
                .Include(x => x.Sale)
                .Include(x => x.Salable)
                .Where(x =>
                    x.Sale != null &&
                    x.Salable is Product &&
                    ((Product)x.Salable).CategoryCode == categoryCode &&
                    x.Sale.SaleDate >= dateFrom &&
                    x.Sale.SaleDate < dateTo.AddDays(1))
                .Select(x => new
                {
                    Date = x.Sale!.SaleDate,
                    Name = x.Salable!.Name,
                    Quantity = x.Quantity,
                    Amount = x.Quantity * x.Price *
                        (1m - x.Discount / 100m)
                })
                .ToListAsync();

            foreach (var sale in sales)
            {
                table.Rows.Add(new List<object?>
                {
                    sale.Date,
                    "Продажа",
                    sale.Name,
                    sale.Quantity,
                    sale.Amount,
                    0,
                    0m
                });
            }

            var batches = await _context.ProductBatches
                .AsNoTracking()
                .Include(x => x.Products)
                .Where(x =>
                    x.Products != null &&
                    x.Products.CategoryCode == categoryCode &&
                    x.ArrivalDate >= dateFrom &&
                    x.ArrivalDate < dateTo.AddDays(1))
                .Select(x => new
                {
                    Date = x.ArrivalDate,
                    Name = x.Products!.Name,
                    Quantity = x.QuantityReceived,
                    Amount = x.QuantityReceived *
                        x.Products!.PurchasePrice
                })
                .ToListAsync();

            foreach (var batch in batches)
            {
                table.Rows.Add(new List<object?>
                {
                    batch.Date,
                    "Поступление",
                    batch.Name,
                    0,
                    0m,
                    batch.Quantity,
                    batch.Amount
                });
            }

            table.Rows = table.Rows
                .OrderBy(row => Convert.ToDateTime(row[0]))
                .ToList();

            return table;
        }
    }
}


