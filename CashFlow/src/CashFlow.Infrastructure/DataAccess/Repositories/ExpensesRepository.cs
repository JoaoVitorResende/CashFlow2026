using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories
{
    internal class ExpensesRepository : IExpensesReadOnlyRepository, IExpensesWriteOnlyRepository, IExpensesUpdateOnlyRepository
    {
        private readonly CashFlowDbContext _dbcontext;

        public ExpensesRepository(CashFlowDbContext dbContext)
        {
            _dbcontext = dbContext;
        }

        public async Task Add(Expense expense)
        {
            await _dbcontext.Expenses.AddAsync(expense);
        }

        public async Task<bool> Delete(User user, long id)
        {
            var result = await _dbcontext.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == user.Id);
            if (result is null)
                return false;
            _dbcontext.Expenses.Remove(result);
            return true;
        }

        public async Task<List<Expense>> GetAll(User user)
        {
            return await _dbcontext.Expenses.AsNoTracking()
                .Where(e => e.UserId == user.Id)
                .ToListAsync();
        }

        async Task<Expense?> IExpensesReadOnlyRepository.GetById(User user, long id)
        {
            return await _dbcontext.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id && e.UserId == user.Id);
        }

        async Task<Expense?> IExpensesUpdateOnlyRepository.GetById(User user, long id)
        {
            return await _dbcontext.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == user.Id);
        }

        public void Update(Expense expense)
        {
            _dbcontext.Expenses.Update(expense);
        }

        public async Task<List<Expense>> FilterByMonth(User user, DateOnly date)
        {
            var startDate = new DateTime(date.Year, date.Month, 1);
            var daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
            var endDate = new DateTime(date.Year, date.Month, daysInMonth, 23, 59, 59);

            return await _dbcontext.Expenses.AsNoTracking()
                .Where(e => e.UserId == user.Id && e.Date >= startDate && e.Date <= endDate)
                .OrderBy(e => e.Date)
                .ToListAsync();
        }
    }
}