using CashFlow.Domain.Repositories;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Domain.Services.LoggedUser;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionsBase;

namespace CashFlow.Application.UseCases.Expenses.Delete
{
    public class DeleteExpenseUsecase : IDeleteExpenseUsecase
    {
        private readonly IExpensesWriteOnlyRepository _repository;
        private readonly IUnityOfWork _unitOfWork;
        private readonly ILoggedUser _loggedUser;

        public DeleteExpenseUsecase(IExpensesWriteOnlyRepository repository, IUnityOfWork unityOfWork, ILoggedUser loggedUser)
        {
            _repository = repository;
            _unitOfWork = unityOfWork;
            _loggedUser = loggedUser;
        }

        public async Task Execute(long id)
        {
            var loggedUser = await _loggedUser.Get();
            var result = await _repository.Delete(loggedUser, id);

            if (!result)
            {
                throw new NotFoundException(ResourceErrorMessages.EXPENSE_NOT_FOUND);
            }
            await _unitOfWork.Commit();
        }
    }
}