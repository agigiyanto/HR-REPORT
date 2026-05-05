using System.Data.SqlTypes;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.MasterData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.MasterData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BranchController : ControllerBase
{
    private readonly IBranchService _branchService;
    private readonly ILogger<BranchController> _logger;

    public BranchController(
        IBranchService branchService,
        ILogger<BranchController> logger)
    {
        _branchService = branchService;
        _logger = logger;
    }

    [HttpGet("getbranch-collect-all")]
    public async Task<ResponseNotification> GetBranchCollectAll()
    {
        try
        {
            var branch = await _branchService.GetBranchCollectAllAsync();

            if (!branch.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", branch);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during branch master");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpGet("getbranch-collect-all-active")]
    public async Task<ResponseNotification> GetBranchCollectAllActive()
    {
        try
        {
            var branch = await _branchService.GetBranchCollectAllActiveAsync();

            if (!branch.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", branch);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during branch master");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}