using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Infrastructure.DataAccess;
using CashFlow.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Repository.Tests
{
    public class ExpensesRepositoryTests
    {
        private readonly User _owner = new() { Id = 1 };
        private readonly User _other = new() { Id = 2 };

        [Fact]
        public async Task GetAll_ReturnsOnlyOwnExpenses()
        {
            await using var context = await CreateContext();
            var repository = new ExpensesRepository(context);

            var result = await repository.GetAll(_owner);

            var expense = Assert.Single(result);
            Assert.Equal(10, expense.Id);
        }

        [Fact]
        public async Task GetById_DoesNotReturnExpenseOfAnotherUser()
        {
            await using var context = await CreateContext();
            IExpensesReadOnlyRepository repository = new ExpensesRepository(context);

            Assert.NotNull(await repository.GetById(_owner, 10));
            Assert.Null(await repository.GetById(_other, 10));
        }

        [Fact]
        public async Task GetByIdForUpdate_DoesNotReturnExpenseOfAnotherUser()
        {
            await using var context = await CreateContext();
            IExpensesUpdateOnlyRepository repository = new ExpensesRepository(context);

            Assert.NotNull(await repository.GetById(_owner, 10));
            Assert.Null(await repository.GetById(_other, 10));
        }

        [Fact]
        public async Task Delete_DoesNotRemoveExpenseOfAnotherUser()
        {
            await using var context = await CreateContext();
            var repository = new ExpensesRepository(context);

            var deleted = await repository.Delete(_other, 10);
            await context.SaveChangesAsync();

            Assert.False(deleted);
            Assert.True(await context.Expenses.AnyAsync(e => e.Id == 10));
        }

        [Fact]
        public async Task FilterByMonth_ReturnsOnlyOwnExpenses()
        {
            await using var context = await CreateContext();
            var repository = new ExpensesRepository(context);

            var result = await repository.FilterByMonth(_owner, new DateOnly(2026, 12, 1));

            var expense = Assert.Single(result);
            Assert.Equal(10, expense.Id);
        }

        // cada teste usa um banco novo, com uma despesa para cada usuário
        private async Task<CashFlowDbContext> CreateContext()
        {
            var options = new DbContextOptionsBuilder<CashFlowDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new CashFlowDbContext(options);
            var date = new DateTime(2026, 12, 10);

            context.Expenses.AddRange(
                new Expense { Id = 10, Title = "Mercado", Amount = 50, Date = date, UserId = _owner.Id },
                new Expense { Id = 20, Title = "Aluguel", Amount = 900, Date = date, UserId = _other.Id });

            await context.SaveChangesAsync();
            return context;
        }
    }
}