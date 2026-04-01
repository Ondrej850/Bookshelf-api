using System.Security.Claims;
using BookshelfApi.DTOs.Shelf;
using BookshelfApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookshelfApi.Controllers;

[ApiController]
[Route("api/shelf")]
[Authorize]
public class ShelfController : ControllerBase
{
    private readonly IShelfService _shelfService;

    public ShelfController(IShelfService shelfService)
    {
        _shelfService = shelfService;
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue("sub")
                   ?? throw new UnauthorizedAccessException());

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserBookResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetShelf()
    {
        var shelf = await _shelfService.GetShelf(GetUserId());
        return Ok(shelf);
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserBookResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddToShelf([FromBody] AddToShelfRequest request)
    {
        try
        {
            var entry = await _shelfService.AddToShelf(GetUserId(), request);
            return StatusCode(StatusCodes.Status201Created, entry);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{bookId:guid}")]
    [ProducesResponseType(typeof(UserBookResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOnShelf(Guid bookId, [FromBody] UpdateShelfRequest request)
    {
        var entry = await _shelfService.UpdateOnShelf(GetUserId(), bookId, request);
        return entry == null ? NotFound() : Ok(entry);
    }

    [HttpDelete("{bookId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFromShelf(Guid bookId)
    {
        var removed = await _shelfService.RemoveFromShelf(GetUserId(), bookId);
        return removed ? NoContent() : NotFound();
    }
}
