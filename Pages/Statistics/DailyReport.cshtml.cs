using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Npgsql;
using System.Data;

namespace RazorPagesMovie.Pages.Statistics
{
    [Authorize(Roles = "Admin")]
    public class DailyReportModel : PageModel
    {
        private readonly string _connectionString;

        public DailyReportModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=localhost;Database=streetcafe;Username=postgres;Persist Security Info=True";
        }

        [BindProperty(SupportsGet = true)]
        public DateTime SelectedDate { get; set; } = DateTime.Today;

        public DailyStatistics? Statistics { get; set; }
        public List<PopularDish> PopularDishes { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadStatistics();
            await LoadPopularDishes();
        }

        private async Task LoadStatistics()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new NpgsqlCommand(
    "SELECT * FROM get_daily_statistics(@p_date::date)", connection);

            command.Parameters.AddWithValue("p_date", SelectedDate.Date);


            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                Statistics = new DailyStatistics
                {
                    StatDate = reader.GetDateTime(0),
                    TotalOrders = reader.GetInt32(1),
                    CompletedOrders = reader.GetInt32(2),
                    CancelledOrders = reader.GetInt32(3),
                    ActiveOrders = reader.GetInt32(4),
                    TotalRevenue = reader.GetDecimal(5),
                    CompletedRevenue = reader.GetDecimal(6),
                    TotalBookings = reader.GetInt32(7),
                    ActiveBookings = reader.GetInt32(8),
                    CancelledBookings = reader.GetInt32(9),
                    CompletedBookings = reader.GetInt32(10),
                    UniqueClients = reader.GetInt32(11),
                    DishesSold = reader.GetInt32(12)
                };
            }
        }

        private async Task LoadPopularDishes()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new NpgsqlCommand(
    "SELECT * FROM get_popular_dishes_by_date(@p_date::date, @limit)",
    connection);

            command.Parameters.AddWithValue("p_date", SelectedDate.Date);
            command.Parameters.AddWithValue("limit", 10);


            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                PopularDishes.Add(new PopularDish
                {
                    DishName = reader.GetString(0),
                    Category = reader.GetString(1),
                    TimesOrdered = reader.GetInt64(2),
                    TotalQuantity = reader.GetInt64(3),
                    Revenue = reader.GetDecimal(4),
                    AvgQuantityPerOrder = reader.GetDecimal(5)
                });
            }
        }
    }

    public class DailyStatistics
    {
        public DateTime StatDate { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int ActiveOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal CompletedRevenue { get; set; }
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int CancelledBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int UniqueClients { get; set; }
        public int DishesSold { get; set; }
    }

    public class PopularDish
    {
        public string DishName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public long TimesOrdered { get; set; }
        public long TotalQuantity { get; set; }
        public decimal Revenue { get; set; }
        public decimal AvgQuantityPerOrder { get; set; }
    }
}