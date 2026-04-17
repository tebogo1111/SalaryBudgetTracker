using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.SalaryEntries;

namespace SalaryBudgetTracker.Application.Interfaces;

public interface ISalaryService
{
    Task CreateSalaryEntryAsync(string userId, CreateSalaryEntryDto dto);
    Task<SalaryEntryDto?> GetSalaryEntryAsync(string userId, int year, int month);
}
