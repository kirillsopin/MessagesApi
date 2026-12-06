namespace MessagesApi.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderAddress { get; set; } = string.Empty;    // Від кого (адреса)
        public string RecipientAddress { get; set; } = string.Empty; // Кому (адреса)
        public string Text { get; set; } = string.Empty;             // Текст повідомлення
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;   // Дата і час
        public bool IsDelivered { get; set; }                        // Доставлено (так/ні)
    }
}
