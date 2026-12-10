using clubmanager.Helpers;
using clubmanager.Models;
using clubmanager.Services;
using Microsoft.AspNetCore.Mvc;

namespace clubmanager.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private const string HistoryKey = "ChatHistory";
        private const int MaxMessages = 12;

        private readonly RagChatService _rag;
        private readonly PostIndexer _indexer;
        private readonly ILogger<ChatController> _logger;
        private readonly IWebHostEnvironment _env;

        public ChatController(
            RagChatService rag,
            PostIndexer indexer,
            ILogger<ChatController> logger,
            IWebHostEnvironment env)
        {
            _rag = rag;
            _indexer = indexer;
            _logger = logger;
            _env = env;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request, CancellationToken ct)
        {
            var message = request?.Message?.Trim();
            if (string.IsNullOrEmpty(message) || message.Length > 500)
                return BadRequest(new { error = "Tin nhắn không hợp lệ (1–500 ký tự)." });

            var turns = HttpContext.Session.Get<List<ChatTurn>>(HistoryKey) ?? new List<ChatTurn>();
            try
            {
                var answer = await _rag.AnswerAsync(message, turns, ct);

                turns.Add(new ChatTurn { Role = "user", Content = message });
                turns.Add(new ChatTurn { Role = "assistant", Content = answer.Text });
                if (turns.Count > MaxMessages) turns = turns.Skip(turns.Count - MaxMessages).ToList();
                HttpContext.Session.Set(HistoryKey, turns);

                return Ok(new { reply = answer.Text, sources = answer.Sources });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xử lý câu hỏi RAG");
                string error = _env.IsDevelopment()
                    ? "Lỗi (chỉ hiện khi phát triển): " + ex.Message
                    : "Trợ lý đang bận, vui lòng thử lại sau.";
                return StatusCode(502, new { error });
            }
        }

        // Gọi endpoint này để nạp dữ liệu từ bảng Clubs vào dbo.tblPostChunk
        [HttpGet("reindex")]
        [HttpPost("reindex")]
        public async Task<IActionResult> Reindex(CancellationToken ct)
        {
            try
            {
                // Nếu hàm trong PostIndexer của bạn tên khác (vd: IndexAllAsync, SyncAsync, RunAsync...)
                // thì đổi đúng tên hàm ở dòng dưới
                await _indexer.IndexAllAsync(true, ct);
                return Ok(new { message = "Đã lập chỉ mục dữ liệu câu lạc bộ thành công." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi chạy PostIndexer");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}