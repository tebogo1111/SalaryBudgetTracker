using System.Collections.Generic;
using System.Threading.Tasks;
using SalaryBudgetTracker.Application.DTOs.DebitOrders;

namespace SalaryBudgetTracker.Application.Interfaces;

public interface IDebitOrderService
{
    Task CreateDebitOrderAsync(string userId, CreateDebitOrderDto dto);
    Task<List<DebitOrderDto>> GetDebitOrdersAsync(string userId);
}
