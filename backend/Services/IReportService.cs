using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FashionApp.DTOs.Report;

namespace FashionApp.Services
{
    public interface IReportService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<List<RevenueByDateDto>> GetRevenueByDateAsync(DateTime fromDate, DateTime toDate);
    }
}
