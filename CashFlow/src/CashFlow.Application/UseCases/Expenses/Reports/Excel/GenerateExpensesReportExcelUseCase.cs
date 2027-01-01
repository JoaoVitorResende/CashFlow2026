using System.Globalization;
using CashFlow.Domain.Enuns;
using CashFlow.Domain.Reports;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Domain.Services.LoggedUser;
using ClosedXML.Excel;

namespace CashFlow.Application.UseCases.Expenses.Reports.Excel
{
    public class GenerateExpensesReportExcelUseCase : IGenerateExpensesReportExcelUseCase
    {
        private readonly IExpensesReadOnlyRepository _repository;
        private readonly ILoggedUser _loggedUser;

        public GenerateExpensesReportExcelUseCase(IExpensesReadOnlyRepository repository, ILoggedUser loggedUser)
        {
            _repository = repository;
            _loggedUser = loggedUser;
        }

        public async Task<byte[]> Execute(DateOnly month)
        {
            var loggedUser = await _loggedUser.Get();
            var expenses = await _repository.FilterByMonth(loggedUser, month);

            if (expenses.Count == 0)
                return [];

            using var workbook = new XLWorkbook();
            workbook.Style.Font.FontSize = 14;
            workbook.Style.Font.FontName = "Times New Roman";
            var worksheet = workbook.Worksheets.Add(month.ToString("Y"));
            InsertHeader(worksheet);

            var row = 2;

            foreach (var expense in expenses)
            {
                worksheet.Cell($"A{row}").Value = expense.Title;
                worksheet.Cell($"B{row}").Value = expense.Date;
                worksheet.Cell($"B{row}").Style.DateFormat.Format = "dd/mm/yyyy";
                worksheet.Cell($"C{row}").Value = TranslatePaymentType(expense.PaymentType);
                worksheet.Cell($"D{row}").Value = expense.Amount;
                worksheet.Cell($"D{row}").Style.NumberFormat.Format = "\"R$\" #,##0.00";
                worksheet.Cell($"E{row}").Value = expense.Description ?? string.Empty;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var file = new MemoryStream();
            workbook.SaveAs(file);
            return file.ToArray();
        }

        private static string TranslatePaymentType(PaymentType paymentType)
        {
            var isPortuguese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt";

            return paymentType switch
            {
                PaymentType.Cash => isPortuguese ? "Dinheiro" : "Cash",
                PaymentType.CreditCard => isPortuguese ? "Cartão de crédito" : "Credit card",
                PaymentType.DebitCard => isPortuguese ? "Cartão de débito" : "Debit card",
                PaymentType.EletronicTransfer => isPortuguese ? "Transferência" : "Electronic transfer",
                _ => string.Empty
            };
        }

        private static void InsertHeader(IXLWorksheet worksheet)
        {
            worksheet.Cell("A1").Value = ResourceReportGenerationMessage.TITLE;
            worksheet.Cell("B1").Value = ResourceReportGenerationMessage.DATE;
            worksheet.Cell("C1").Value = ResourceReportGenerationMessage.PAYMNENT_TYPE;
            worksheet.Cell("D1").Value = ResourceReportGenerationMessage.AMOUNT;
            worksheet.Cell("E1").Value = ResourceReportGenerationMessage.DESCRIPTION;

            var header = worksheet.Range("A1:E1");
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5C2B6");
            header.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            worksheet.Cell("D1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
        }
    }
}