using EWallet.Application.Features.Transactions.Commands;
using EWallet.Application.Features.Transactions.Queries;
using EWallet.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EWallet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionController : ControllerBase
{
    private readonly IMediator _mediator;
    public TransactionController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Chuyển tiền — có Idempotency key để chống double click
    /// Client phải tạo UUID và gửi kèm header X-Idempotency-Key
    /// </summary>
    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
    {
        // Lấy idempotency key từ header
        var idempotencyKey = Request.Headers["X-Idempotency-Key"].FirstOrDefault()
            ?? Guid.NewGuid().ToString();

        var command = new TransferCommand(
            request.ReceiverAccountNumber,
            request.Amount,
            request.Description,
            idempotencyKey);

        var result = await _mediator.Send(command);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Lịch sử giao dịch — có filter và phân trang</summary>
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] TransactionType? type,
        [FromQuery] TransactionStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _mediator.Send(new GetTransactionsQuery(from, to, type, status, page, pageSize));
        return Ok(result);
    }
}

public record TransferRequest(string ReceiverAccountNumber, decimal Amount, string? Description);
