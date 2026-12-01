using Microsoft.EntityFrameworkCore;
using ZooShop.Data;
using ZooShop.Entities;

namespace ZooShop.Services
{
    public class DictionaryReportService
    {
        private readonly DataContext _context;

        public DictionaryReportService(DataContext context)
        {
            _context = context;
        }

        public async Task<ReportTable> GetCategories()
        {
            var items = await _context.ProductCategories
                .OrderBy(x => x.CategoryCode)
                .Select(x => new
                {
                    x.CategoryCode,
                    x.CategoryName
                })
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Код", 1),
                    new ReportColumn("Название категории", 3)
                }
            };

            foreach (var item in items)
            {
                table.Rows.Add(new List<object?>
                {
                    item.CategoryCode,
                    item.CategoryName
                });
            }

            return table;
        }

        public async Task<ReportTable> GetSuppliers()
        {
            var items = await _context.Suppliers
                .OrderBy(x => x.SupplierCode)
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Код", 1),
                    new ReportColumn("Название", 3),
                    new ReportColumn("Телефон", 2),
                    new ReportColumn("Срок доставки, дни", 2)
                }
            };

            foreach (var item in items)
            {
                table.Rows.Add(new List<object?>
                {
                    item.SupplierCode,
                    item.Name,
                    item.PhoneNumber,
                    item.DeliveryLeadTime
                });
            }

            return table;
        }

        public async Task<ReportTable> GetProducts()
        {
            var items = await _context.Products
                .Include(x => x.Category)
                .OrderBy(x => x.SalableCode)
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Код", 1),
                    new ReportColumn("Название", 3),
                    new ReportColumn("Закупочная цена", 2),
                    new ReportColumn("Цена продажи", 2),
                    new ReportColumn("Срок годности", 2),
                    new ReportColumn("Категория", 2)
                }
            };

            foreach (var item in items)
            {
                table.Rows.Add(new List<object?>
                {
                    item.SalableCode,
                    item.Name,
                    item.PurchasePrice,
                    item.SellingPrice,
                    item.ExpirationDate.ToString("dd.MM.yyyy"),
                    item.Category?.CategoryName ?? "Не указана"
                });
            }

            return table;
        }

        public async Task<ReportTable> GetAnimals()
        {
            var items = await _context.Animals
                .OrderBy(x => x.SalableCode)
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Код", 1),
                    new ReportColumn("Название", 2),
                    new ReportColumn("Вид", 2),
                    new ReportColumn("Порода", 2),
                    new ReportColumn("Дата рождения", 2),
                    new ReportColumn("Закупочная цена", 2),
                    new ReportColumn("Цена продажи", 2)
                }
            };

            foreach (var item in items)
            {
                table.Rows.Add(new List<object?>
                {
                    item.SalableCode,
                    item.Name,
                    item.Species,
                    item.Breed,
                    item.DateOfBirth.ToString("dd.MM.yyyy"),
                    item.PurchasePrice,
                    item.SellingPrice
                });
            }

            return table;
        }

        public async Task<ReportTable> GetStockNorms()
        {
            var items = await _context.Products
                .OrderBy(x => x.SalableCode)
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Товар", 3),
                    new ReportColumn("Минимальный запас", 2),
                    new ReportColumn("Максимальный запас", 2),
                    new ReportColumn("Период проверки", 2)
                }
            };

            foreach (var item in items)
            {
                if (item.StockNorm == null)
                    continue;

                table.Rows.Add(new List<object?>
                {
                    item.Name,
                    item.StockNorm.MinimumStockLevel,
                    item.StockNorm.MaximumStockLevel,
                    item.StockNorm.ReviewPeriod
                });
            }

            return table;
        }

        public async Task<ReportTable> GetStorageConditions()
        {
            var items = await _context.Products
                .OrderBy(x => x.SalableCode)
                .ToListAsync();

            var table = new ReportTable
            {
                Columns =
                {
                    new ReportColumn("Товар", 3),
                    new ReportColumn("Температура", 2),
                    new ReportColumn("Влажность", 2),
                    new ReportColumn("Особые требования", 3)
                }
            };

            foreach (var item in items)
            {
                if (item.StorageConditions == null)
                    continue;

                table.Rows.Add(new List<object?>
                {
                    item.Name,
                    item.StorageConditions.Temperature,
                    item.StorageConditions.Humidity,
                    item.StorageConditions.SpecialRequirements.ToString()
                });
            }

            return table;
        }
    }
}
