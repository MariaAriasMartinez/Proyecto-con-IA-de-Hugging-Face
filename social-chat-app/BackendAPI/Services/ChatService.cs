using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackendAPI.Data;
using BackendAPI.DTOs;
using BackendAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace BackendAPI.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChatResponseDto> SendMessageAsync(ChatRequestDto request, int userId)
        {
            var responseMessage = "Esta es una respuesta simulada.";

            var chatHistory = new ChatHistory
            {
                UserId = userId,
                Message = request.Message,
                Response = responseMessage,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatHistories.Add(chatHistory);
            await _context.SaveChangesAsync();

            return new ChatResponseDto
            {
                Response = responseMessage,
                CreatedAt = chatHistory.CreatedAt
            };
        }

        public async Task<IEnumerable<ChatHistory>> GetChatHistoryAsync(int userId)
        {
            return await _context.ChatHistories
                .Where(ch => ch.UserId == userId)
                .OrderByDescending(ch => ch.CreatedAt)
                .ToListAsync();
        }
    }
}