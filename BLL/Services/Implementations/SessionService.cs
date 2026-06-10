using AutoMapper;
using BLL.Common;
using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper     _mapper;

        public SessionService(IUnitOfWork uow, IMapper mapper)
        {
            _uow    = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionDto>> GetAllAsync()
        {
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SessionDto>>(sessions);
        }

        public async Task<SessionDto?> GetByIdAsync(int id)
        {
            var session = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id);

            return session is null ? null : _mapper.Map<SessionDto>(session);
        }

        public async Task<IEnumerable<SessionDto>> GetUpcomingAsync()
        {
            var now = DateTime.Now;
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .Where(s => s.StartDate > now)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SessionDto>>(sessions);
        }

        public async Task<IEnumerable<SessionDto>> GetOngoingAsync()
        {
            var now = DateTime.Now;
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .Where(s => s.StartDate <= now && s.EndDate >= now)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SessionDto>>(sessions);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateSessionDto dto)
        {
            var result = await CreateWithResultAsync(dto);
            return (result.IsSuccess, result.Error);
        }

        public async Task<Result> CreateWithResultAsync(CreateSessionDto dto)
        {
            if (dto.EndDate <= dto.StartDate)
                return Result.Failure("End date must be after start date.");

            var trainerExists = await _uow.Trainers.ExistsAsync(t => t.Id == dto.TrainerId);
            if (!trainerExists)
                return Result.Failure("Trainer not found.");

            var categoryExists = await _uow.Categories.ExistsAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return Result.Failure("Category not found.");

            var session = new Session
            {
                Description = dto.Description,
                Capacity    = dto.Capacity,
                StartDate   = dto.StartDate,
                EndDate     = dto.EndDate,
                TrainerId   = dto.TrainerId,
                CategoryId  = dto.CategoryId
            };

            await _uow.Sessions.AddAsync(session);
            await _uow.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(UpdateSessionDto dto)
        {
            var result = await UpdateWithResultAsync(dto);
            return (result.IsSuccess, result.Error);
        }

        public async Task<Result> UpdateWithResultAsync(UpdateSessionDto dto)
        {
            var session = await _uow.Sessions.GetByIdAsync(dto.Id);
            if (session is null)
                return Result.Failure("Session not found.");

            if (dto.EndDate <= dto.StartDate)
                return Result.Failure("End date must be after start date.");

            session.Description = dto.Description;
            session.Capacity    = dto.Capacity;
            session.StartDate   = dto.StartDate;
            session.EndDate     = dto.EndDate;
            session.TrainerId   = dto.TrainerId;

            _uow.Sessions.Update(session);
            await _uow.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var result = await DeleteWithResultAsync(id);
            return (result.IsSuccess, result.Error);
        }

        public async Task<Result> DeleteWithResultAsync(int id)
        {
            var session = await _uow.Sessions.GetByIdAsync(id);
            if (session is null)
                return Result.Failure("Session not found.");

            if (session.StartDate > DateTime.Now)
                return Result.Failure("Cannot delete a future session.");

            _uow.Sessions.Delete(session);
            await _uow.SaveChangesAsync();

            return Result.Success();
        }
    }
}
