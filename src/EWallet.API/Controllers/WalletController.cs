using EWallet.Application.Features.Wallets.Commands;
using EWallet.Application.Features.Wallets.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EWallet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WalletController : ControllerBase
{
    private readonly IMediator _mediator;
    public WalletController(IMediator mediator) => _mediator = mediator;

    /// <summary>Xem thông tin ví + số dư</summary>
    [HttpGet]
    public async Task<IActionResult> GetWallet()
    {
        var result = await _mediator.Send(new GetWalletQuery());
        return result != null ? Ok(result) : NotFound("Wallet not found.");
    }

    /// <summary>Nạp tiền vào ví</summary>
    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositCommand command)
    {
        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
