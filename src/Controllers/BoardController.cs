using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using src.Models;


namespace BoardAPI.Controllers
{
    [ApiController]
    [Route("boards")]
    public class BoardController : ControllerBase
    {
        private readonly ILogger<BoardController> _logger;
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public BoardController(
            ILogger<BoardController> logger,
            AppDbContext context,
            IHttpClientFactory httpClientFactory
            )
        {
            _logger = logger;
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        //Board---------------
        [HttpPost]
        public async Task<IActionResult> CreateBoard([FromBody] Board board, CancellationToken cancellationToken)
        {
            if (board.ExpiryDate < DateOnly.FromDateTime(DateTime.UtcNow))
                return BadRequest("Expiry date must be in the future.");
            board.Id = Guid.NewGuid();
            _context.Boards.Add(board);
            await _context.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetBoardById), new { id = board.Id }, board);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteBoard(Guid id, CancellationToken cancellationToken)
        {
            var board = await _context.Boards.FindAsync(new object[] { id }, cancellationToken);
            if (board is null)
                return NotFound();
            _context.Boards.Remove(board);
            await _context.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetBoards(CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var boards = await _context.Boards
                .AsNoTracking()
                .Where(b => b.ExpiryDate >= today)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync(cancellationToken);

            var usernamesByUserId = await GetUsernamesAsync(boards.Select(b => b.UserId), cancellationToken);

            var result = boards.Select(b => new BoardListItemDto(
                b.Id,
                b.ExpiryDate,
                usernamesByUserId.TryGetValue(b.UserId, out var username) ? username : null,
                b.MountainId,
                b.TourTime,
                b.Difficulty));

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBoardById(Guid id, CancellationToken cancellationToken)
        {
            var board = await _context.Boards
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

            if (board is null)
                return NotFound();

            return Ok(board);
        }

        [HttpGet("{id:guid}/chats")]
        public async Task<IActionResult> GetBoardChats(Guid id, CancellationToken cancellationToken)
        {
            var boardExists = await _context.Boards
                .AsNoTracking()
                .AnyAsync(b => b.Id == id, cancellationToken);

            if (!boardExists)
                return NotFound();

            var chats = await _context.BoardChats
                .AsNoTracking()
                .Where(c => c.BoardId == id)
                .OrderBy(c => c.Timestamp)
                .ToListAsync(cancellationToken);

            return Ok(chats);
        }

        [Authorize]
        [HttpPost("{id:guid}/chats")]
        public async Task<IActionResult> CreateBoardChat(Guid id, [FromBody] CreateBoardChatRequest request, CancellationToken cancellationToken)
        {
            var boardExists = await _context.Boards.AnyAsync(b => b.Id == id, cancellationToken);
            if (!boardExists)
                return NotFound();
            
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();
            

            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message is required.");

            var chat = new BoardChat
            {
                Id = Guid.NewGuid(),
                BoardId = id,
                UserId = userId,
                Message = request.Message.Trim(),
                Timestamp = DateTime.Now
            };

            _context.BoardChats.Add(chat);
            await _context.SaveChangesAsync(cancellationToken);

            return Created($"/boards/{id}/chats", chat);
        }

        [Authorize]
        [HttpDelete("{board_id:guid}/chats/{chat_id:guid}")]
        public async Task<IActionResult> DeleteBoardChat(Guid board_id, Guid chat_id, CancellationToken cancellationToken)
        {
            var boardExists = await _context.Boards.AnyAsync(b => b.Id == board_id, cancellationToken);
            if (!boardExists)
                return NotFound();

            var chat = await _context.BoardChats.FirstOrDefaultAsync(c => c.Id == chat_id && c.BoardId == board_id, cancellationToken);
            if (chat is null)
                return NotFound();
            
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            if (chat.UserId != userId)
                return Forbid();
            
            _context.BoardChats.Remove(chat);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        private async Task<Dictionary<Guid, string>> GetUsernamesAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
        {
            var ids = userIds.Distinct().ToArray();
            if (ids.Length == 0)
                return new Dictionary<Guid, string>();

            var client = _httpClientFactory.CreateClient("UserService");
            //userid v parametru
            var query = string.Join("&", ids.Select(id => $"id={id}"));
            var response = await client.GetAsync($"/user/username?{query}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("User service call failed with status {StatusCode}", response.StatusCode);
                return new Dictionary<Guid, string>();
            }

            var rows = await response.Content.ReadFromJsonAsync<List<string[]>>(cancellationToken: cancellationToken)
                       ?? new List<string[]>();

            var result = new Dictionary<Guid, string>();
            foreach (var row in rows)
            {
                if (row.Length >= 2 && Guid.TryParse(row[0], out var userId))
                    result[userId] = row[1];
            }

            return result;
        }

        public sealed record BoardListItemDto(
            Guid Id,
            DateOnly ExpiryDate,
            string? Username,
            Guid MountainId,
            int TourTime,
            int Difficulty);

        public sealed record CreateBoardChatRequest(string Message);
    }
}
