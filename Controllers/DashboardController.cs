using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationSupportSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _svc;
    public DashboardController(IDashboardService svc) => _svc = svc;

    /// <summary>
    /// Tổng hợp thông tin thống kê dashboard (tổng đơn vị máu, người dùng, yêu cầu chờ, v.v.).
    /// </summary>
    /// <returns>Tổng hợp số liệu tổng quan</returns>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> Summary()
        => Ok(await _svc.GetSummaryAsync());

    /// <summary>
    /// Lấy tồn kho máu theo nhóm máu và thành phần.
    /// </summary>
    /// <returns>Danh sách tồn kho máu</returns>
    [HttpGet("inventory")]
    [ProducesResponseType(typeof(IEnumerable<BloodInventoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BloodInventoryDto>>> Inventory()
        => Ok(await _svc.GetInventoryAsync());

    /// <summary>
    /// Lấy số lượt hiến máu theo từng tháng gần đây.
    /// </summary>
    /// <param name="months">Số tháng gần nhất (mặc định: 6)</param>
    /// <returns>Danh sách số lượt hiến máu theo tháng</returns>
    [HttpGet("trend")]
    [ProducesResponseType(typeof(IEnumerable<MonthlyDonationTrendDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MonthlyDonationTrendDto>>> Trend([FromQuery] int months = 6)
        => Ok(await _svc.GetMonthlyTrendAsync(months));

    /// <summary>
    /// Lấy các yêu cầu máu khẩn cấp còn đang chờ xử lý.
    /// </summary>
    /// <param name="take">Số bản ghi cần lấy (mặc định: 5)</param>
    /// <returns>Danh sách yêu cầu khẩn</returns>
    [HttpGet("urgent-requests")]
    [ProducesResponseType(typeof(IEnumerable<EmergencyRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EmergencyRequestDto>>> Urgent([FromQuery] int take = 5)
        => Ok(await _svc.GetUrgentRequestsAsync(take));

    /// <summary>
    /// Lấy danh sách các lượt hiến máu gần đây nhất.
    /// </summary>
    /// <param name="take">Số bản ghi cần lấy (mặc định: 5)</param>
    /// <returns>Danh sách hiến máu gần đây</returns>
    [HttpGet("recent-donations")]
    [ProducesResponseType(typeof(IEnumerable<RecentDonationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RecentDonationDto>>> Recent([FromQuery] int take = 5)
        => Ok(await _svc.GetRecentDonationsAsync(take));

    /// <summary>
    /// Xuất danh sách hiến máu ra file Excel trong khoảng thời gian chỉ định.
    /// </summary>
    /// <param name="from">Từ ngày</param>
    /// <param name="to">Đến ngày</param>
    /// <returns>File Excel (.xlsx)</returns>
    [HttpGet("reports/donations")]
    [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportDonationsExcel([FromQuery] DateOnly from,
                                                          [FromQuery] DateOnly to)
    {
        var file = await _svc.ExportDonationsExcelAsync(from, to);
        return File(file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Donations_{from}_{to}.xlsx");
    }
}
