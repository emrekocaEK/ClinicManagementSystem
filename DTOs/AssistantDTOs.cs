using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs
{
    public class AssistantChatRequestDto
    {
        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string Message { get; set; } = string.Empty;

        public List<AssistantChatHistoryDto> History { get; set; } = new();
    }

    public class AssistantChatHistoryDto
    {
        [Required]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
