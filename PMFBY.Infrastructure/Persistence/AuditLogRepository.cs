using PMFBY.Application.Interfaces;
using PMFBY.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMFBY.Infrastructure.Persistence
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly PMFBYDbContext _db;
        public AuditLogRepository(PMFBYDbContext db) => _db = db;

        public async Task AddAsync(AuditLog log)
        {
            if (log.AuditId == Guid.Empty) log.AuditId = Guid.NewGuid();
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, Guid entityId)
        {
            return await _db.AuditLogs.AsNoTracking().Where(a => a.EntityType == entityType && a.EntityId == entityId).ToListAsync();
        }
    }
}