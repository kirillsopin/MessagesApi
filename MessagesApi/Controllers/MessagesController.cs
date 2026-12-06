using Microsoft.AspNetCore.Mvc;
using MessagesApi.Models;

namespace MessagesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private static readonly List<Message> _messages = new()
        {
            new Message
            {
                Id = 1,
                SenderAddress = "ivan@example.com",
                RecipientAddress = "olena@example.com",
                Text = "Привіт! Як просувається проєкт?",
                CreatedAt = DateTime.UtcNow.AddHours(-2),
                IsDelivered = true
            },
            new Message
            {
                Id = 2,
                SenderAddress = "olena@example.com",
                RecipientAddress = "ivan@example.com",
                Text = "Привіт! Вже майже готово.",
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                IsDelivered = true
            },
            new Message
            {
                Id = 3,
                SenderAddress = "ivan@example.com",
                RecipientAddress = "support@example.com",
                Text = "Потрібна допомога з доступом до сервера.",
                CreatedAt = DateTime.UtcNow.AddMinutes(-15),
                IsDelivered = false
            }
        };

        // 1. Отримати всі повідомлення + фільтрація за відправником, отримувачем та статусом доставки
        [HttpGet]
        public ActionResult<IEnumerable<Message>> GetMessages(
            [FromQuery] string? from,
            [FromQuery] string? to,
            [FromQuery] bool? isDelivered)
        {
            var query = _messages.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(from))
            {
                query = query.Where(m => m.SenderAddress.Equals(from, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(to))
            {
                query = query.Where(m => m.RecipientAddress.Equals(to, StringComparison.OrdinalIgnoreCase));
            }

            if (isDelivered.HasValue)
            {
                query = query.Where(m => m.IsDelivered == isDelivered.Value);
            }

            return Ok(query.ToList());
        }

        // 2. Отримати одне повідомлення по ID
        [HttpGet("{id:int}")]
        public ActionResult<Message> GetMessageById(int id)
        {
            var message = _messages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                return NotFound(new { error = $"Повідомлення з ID {id} не знайдено." });
            }

            return Ok(message);
        }

        // 3. Отримати повідомлення від одного відправника (параметр адреса)
        [HttpGet("sender/{address}")]
        public ActionResult<IEnumerable<Message>> GetMessagesBySender(string address)
        {
            var result = _messages
                .Where(m => m.SenderAddress.Equals(address, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. Створити нове повідомлення (з полями Кому та Доставлено)
        [HttpPost]
        public ActionResult<Message> CreateMessage([FromBody] Message newMessage)
        {
            if (string.IsNullOrWhiteSpace(newMessage.SenderAddress) ||
                string.IsNullOrWhiteSpace(newMessage.RecipientAddress) ||
                string.IsNullOrWhiteSpace(newMessage.Text))
            {
                return BadRequest(new { error = "Поля 'SenderAddress', 'RecipientAddress' та 'Text' є обов'язковими." });
            }

            newMessage.Id = _messages.Any() ? _messages.Max(m => m.Id) + 1 : 1;
            if (newMessage.CreatedAt == default)
            {
                newMessage.CreatedAt = DateTime.UtcNow;
            }

            _messages.Add(newMessage);

            return CreatedAtAction(nameof(GetMessageById), new { id = newMessage.Id }, newMessage);
        }

        // 5. Видалити повідомлення по ID
        [HttpDelete("{id:int}")]
        public IActionResult DeleteMessage(int id)
        {
            var message = _messages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                return NotFound(new { error = $"Повідомлення з ID {id} не знайдено." });
            }

            _messages.Remove(message);
            return NoContent();
        }
    }
}
