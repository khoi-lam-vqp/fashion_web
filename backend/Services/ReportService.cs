using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FashionApp.Data;
using FashionApp.DTOs.Report;
using Microsoft.EntityFrameworkCore;

namespace FashionApp.Services
{
    public class ReportService : IReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalOrders = await _context.Orders.CountAsync();
            
            // Doanh thu = Tiền hàng của những đơn Đã Giao, Đang Giao hoặc khách đã Chuyển Khoản VNPAY
            var totalRevenue = await _context.Orders
                .Where(o => o.Status == "delivered" || o.Status == "shipping" || o.Payments.Any(p => p.Status == "success"))
                .SumAsync(o => o.TotalPrice);
                
            var totalCustomers = await _context.Users.CountAsync(u => u.Role == "customer");

            return new DashboardStatsDto
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalCustomers = totalCustomers,
                TotalProducts = await _context.Products.CountAsync()
            };
        }

        public async Task<List<RevenueByDateDto>> GetRevenueByDateAsync(DateTime fromDate, DateTime toDate)
        {
            // Trích xuất doanh thu thực nhận theo Timeline
            var revenues = await _context.Orders
                .Where(o => o.CreatedAt >= fromDate && o.CreatedAt <= toDate)
                .Where(o => o.Status == "delivered" || o.Status == "shipping" || o.Payments.Any(p => p.Status == "success"))
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new RevenueByDateDto
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalPrice)
                })
                .OrderBy(r => r.Date)
                .ToListAsync();

            return revenues;
        }
    }
}
