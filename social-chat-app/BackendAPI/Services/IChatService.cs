using BackendAPI.DTOs;
using BackendAPI.Entities;

namespace BackendAPI.Services
{
    public interface IChatService
    {
        Task<ChatResponseDto> SendMessageAsync(ChatRequestDto request, int userId);
        Task<IEnumerable<ChatHistory>> GetChatHistoryAsync(int userId);
    }
}