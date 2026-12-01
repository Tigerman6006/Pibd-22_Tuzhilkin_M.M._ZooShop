
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ZooShop.Data;
using ZooShop.Entities;

namespace ZooShop.Services
{
    public class ChartReportService
    {
        private readonly DataContext _context;

        public ChartReportService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<ChartSlice>> GetChartDataAsync(
            DateTime date)
        {
            DateTime startDate = date.Date;
            DateTime endDate = startDate.AddDays(1);

            var sales = await _context.SaleItems
                .AsNoTracking()
                .Where(item =>
                    item.Sale != null &&
                    item.Salable is Product &&
                    item.Sale.SaleDate >= startDate &&
                    item.Sale.SaleDate < endDate)
                .Select(item => new
                {
                    CategoryName =
                        ((Product)item.Salable!).Category != null
                            ? ((Product)item.Salable!).Category!.CategoryName
                            : "Без категории",

                    Amount = item.Quantity * item.Price *
                        (1m - item.Discount / 100m)
                })
                .ToListAsync();

            List<ChartSlice> chartData = sales
                .GroupBy(item => item.CategoryName)
                .Select(group => new ChartSlice(
                    group.Key,
                    (double)group.Sum(item => item.Amount)))
                .Where(slice => slice.Value > 0)
                .OrderByDescending(slice => slice.Value)
                .ToList();

            return chartData;
        }
    }
}
