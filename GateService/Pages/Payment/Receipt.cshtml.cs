using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Payment
{
    public class ReceiptModel : PageModel
    {
        private readonly AppDbContext _context;

        public ReceiptModel(AppDbContext context)
        {
            _context = context;
        }

        public GateService.Models.Payment? Payment { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Payment = await _context.Payments
                .Include(p => p.Appointment).ThenInclude(a => a!.User)
                .Include(p => p.Appointment).ThenInclude(a => a!.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Payment == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnGetExportWordAsync(int id)
        {
            Payment = await _context.Payments
                .Include(p => p.Appointment).ThenInclude(a => a!.User)
                .Include(p => p.Appointment).ThenInclude(a => a!.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Payment == null)
                return NotFound();

            var clientName = $"{Payment.Appointment?.User?.FirstName} {Payment.Appointment?.User?.Patronymic}";
            var serviceName = Payment.Appointment?.Service?.Name ?? "";
            var date = Payment.PaymentDate.ToString("dd.MM.yyyy");
            var dateTime = Payment.PaymentDate.ToString("dd.MM.yyyy HH:mm");
            var appDate = Payment.Appointment?.AppointmentDate.ToString("dd.MM.yyyy") ?? "";
            var amountStr = Payment.Amount.ToString("F2");
            var words = NumberToWords(Payment.Amount);
            var receiptNum = Payment.ReceiptNumber;
            var email = Payment.Appointment?.User?.Email ?? "";
            var phone = Payment.Appointment?.User?.Phone ?? "";
            var status = Payment.Status;

            var html = $@"<html xmlns:o='urn:schemas-microsoft-com:office:office' xmlns:w='urn:schemas-microsoft-com:office:word' xmlns='http://www.w3.org/TR/REC-html40'>
<head><meta charset='utf-8'>
<style>
body {{ font-family: 'Arial', sans-serif; font-size: 12pt; padding: 40px; }}
h1 {{ text-align: center; font-size: 18pt; margin-bottom: 20px; }}
h2 {{ text-align: center; font-size: 16pt; margin: 20px 0; }}
table {{ width: 100%; border-collapse: collapse; margin: 10px 0; }}
td {{ padding: 6px 10px; border-bottom: 1px solid #ccc; }}
td.label {{ font-weight: bold; width: 200px; }}
td.amount {{ text-align: right; font-weight: bold; font-size: 13pt; }}
.total {{ background: #dce6f1; font-weight: bold; }}
hr {{ border: 1px solid #999; margin: 20px 0; }}
ul {{ margin-top: 5px; }}
li {{ margin-bottom: 4px; }}
.footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 10pt; }}
.sign {{ margin-top: 30px; }}
.sign td {{ border: none; text-align: center; }}
</style></head><body>
<h1>АВТОВОРОТА.BY - ЧЕК</h1>
<table>
<tr><td class='label'>Номер чека:</td><td>{receiptNum}</td></tr>
<tr><td class='label'>Дата:</td><td>{dateTime}</td></tr>
<tr><td class='label'>Клиент:</td><td>{clientName}</td></tr>
<tr><td class='label'>Email:</td><td>{email}</td></tr>
<tr><td class='label'>Телефон:</td><td>{phone}</td></tr>
</table>
<table>
<tr><td>Услуга</td><td class='amount'>Стоимость</td></tr>
<tr><td>{serviceName}</td><td class='amount'>{amountStr} BYN</td></tr>
<tr><td>Дата записи: {appDate}</td><td></td></tr>
<tr class='total'><td>ИТОГО к оплате:</td><td class='amount'>{amountStr} BYN</td></tr>
</table>
<p><strong>Сумма прописью:</strong> {words} белорусских рублей</p>
<p><strong>Способ оплаты:</strong> Банковская карта (онлайн) &nbsp; <strong>Статус:</strong> {status}</p>
<hr />
<h2>ГАРАНТИЙНЫЙ ТАЛОН</h2>
<table>
<tr><td class='label'>Номер гарантии:</td><td>{receiptNum}</td></tr>
<tr><td class='label'>Дата выдачи:</td><td>{date}</td></tr>
<tr><td class='label'>Клиент:</td><td>{clientName}</td></tr>
<tr><td class='label'>Услуга:</td><td>{serviceName}</td></tr>
</table>
<p><strong>Условия гарантии:</strong></p>
<ul>
<li>Гарантийный срок составляет <strong>3 года</strong> на установленные ворота</li>
<li>Гарантийный срок на привод и автоматику — <strong>2 года</strong></li>
<li>Бесплатное сервисное обслуживание в течение <strong>1 года</strong></li>
<li>Гарантия действует при соблюдении правил эксплуатации</li>
</ul>
<table class='sign'>
<tr><td>Подпись клиента: _____________</td><td>Подпись исполнителя: _____________</td></tr>
</table>
<p class='footer'>ООО ""АвтоВорота.by"" | Тел: +375 29 111-11-11 | Email: info@gates.by</p>
</body></html>";

            var bytes = Encoding.UTF8.GetBytes(html);
            return File(bytes, "application/msword", $"Check_Guarantee_{Payment.ReceiptNumber}.doc");
        }

        public async Task<IActionResult> OnGetExportExcelAsync(int id)
        {
            Payment = await _context.Payments
                .Include(p => p.Appointment).ThenInclude(a => a!.User)
                .Include(p => p.Appointment).ThenInclude(a => a!.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Payment == null)
                return NotFound();

            using var workbook = new XLWorkbook();

            var wsReceipt = workbook.Worksheets.Add("Чек");
            wsReceipt.Cell("A1").Value = "АВТОВОРОТА.BY - ЧЕК";
            wsReceipt.Cell("A1").Style.Font.Bold = true;
            wsReceipt.Cell("A1").Style.Font.FontSize = 16;
            wsReceipt.Range("A1:B1").Merge();
            wsReceipt.Cell("A3").Value = "Номер чека:";
            wsReceipt.Cell("B3").Value = Payment.ReceiptNumber;
            wsReceipt.Cell("A4").Value = "Дата:";
            wsReceipt.Cell("B4").Value = Payment.PaymentDate.ToString("dd.MM.yyyy HH:mm");
            wsReceipt.Cell("A5").Value = "Клиент:";
            wsReceipt.Cell("B5").Value = $"{Payment.Appointment?.User?.FirstName} {Payment.Appointment?.User?.Patronymic}";
            wsReceipt.Cell("A6").Value = "Email:";
            wsReceipt.Cell("B6").Value = Payment.Appointment?.User?.Email ?? "";
            wsReceipt.Cell("A7").Value = "Телефон:";
            wsReceipt.Cell("B7").Value = Payment.Appointment?.User?.Phone ?? "";
            wsReceipt.Cell("A9").Value = "Услуга";
            wsReceipt.Cell("B9").Value = "Стоимость";
            wsReceipt.Cell("A9").Style.Font.Bold = true;
            wsReceipt.Cell("B9").Style.Font.Bold = true;
            wsReceipt.Range("A9:B9").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            wsReceipt.Cell("A10").Value = Payment.Appointment?.Service?.Name ?? "";
            wsReceipt.Cell("B10").Value = Payment.Amount;
            wsReceipt.Cell("B10").Style.NumberFormat.Format = "#,##0.00";
            wsReceipt.Cell("A11").Value = $"Дата записи: {Payment.Appointment?.AppointmentDate:dd.MM.yyyy}";
            wsReceipt.Cell("A13").Value = "ИТОГО к оплате:";
            wsReceipt.Cell("B13").Value = Payment.Amount;
            wsReceipt.Cell("B13").Style.NumberFormat.Format = "#,##0.00";
            wsReceipt.Cell("A13").Style.Font.Bold = true;
            wsReceipt.Cell("B13").Style.Font.Bold = true;
            wsReceipt.Range("A13:B13").Style.Fill.BackgroundColor = XLColor.LightBlue;
            wsReceipt.Cell("A15").Value = $"Сумма прописью: {NumberToWords(Payment.Amount)} белорусских рублей";
            wsReceipt.Range("A15:B15").Merge();
            wsReceipt.Cell("A16").Value = "Способ оплаты: Банковская карта (онлайн)";
            wsReceipt.Range("A16:B16").Merge();
            wsReceipt.Cell("A17").Value = "Статус:";
            wsReceipt.Cell("B17").Value = Payment.Status;
            wsReceipt.Columns().AdjustToContents();

            var wsGuarantee = workbook.Worksheets.Add("Гарантийный талон");
            wsGuarantee.Cell("A1").Value = "ГАРАНТИЙНЫЙ ТАЛОН";
            wsGuarantee.Cell("A1").Style.Font.Bold = true;
            wsGuarantee.Cell("A1").Style.Font.FontSize = 16;
            wsGuarantee.Range("A1:B1").Merge();
            wsGuarantee.Cell("A3").Value = "Номер гарантии:";
            wsGuarantee.Cell("B3").Value = Payment.ReceiptNumber;
            wsGuarantee.Cell("A4").Value = "Дата выдачи:";
            wsGuarantee.Cell("B4").Value = Payment.PaymentDate.ToString("dd.MM.yyyy");
            wsGuarantee.Cell("A5").Value = "Клиент:";
            wsGuarantee.Cell("B5").Value = $"{Payment.Appointment?.User?.FirstName} {Payment.Appointment?.User?.Patronymic}";
            wsGuarantee.Cell("A6").Value = "Услуга:";
            wsGuarantee.Cell("B6").Value = Payment.Appointment?.Service?.Name ?? "";
            wsGuarantee.Cell("A8").Value = "Условия гарантии:";
            wsGuarantee.Cell("A8").Style.Font.Bold = true;
            wsGuarantee.Cell("A9").Value = "1. Гарантийный срок составляет 3 года на установленные ворота";
            wsGuarantee.Cell("A10").Value = "2. Гарантийный срок на привод и автоматику - 2 года";
            wsGuarantee.Cell("A11").Value = "3. Бесплатное сервисное обслуживание в течение 1 года";
            wsGuarantee.Cell("A12").Value = "4. Гарантия действует при соблюдении правил эксплуатации";
            wsGuarantee.Cell("A14").Value = "Подпись клиента: _____________";
            wsGuarantee.Cell("A15").Value = "Подпись исполнителя: _____________";
            wsGuarantee.Cell("A17").Value = "ООО \"АвтоВорота.by\" | Тел: +375 29 111-11-11 | Email: info@gates.by";
            wsGuarantee.Range("A17:B17").Merge();
            wsGuarantee.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            var fileName = $"Check_Guarantee_{Payment.ReceiptNumber}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        public string NumberToWords(decimal amount)
        {
            var n = (long)Math.Floor(amount);
            if (n == 0) return "Ноль";
            var words = "";
            if ((n / 1000000) > 0) { words += NumToWords(n / 1000000) + " миллионов "; n %= 1000000; }
            if ((n / 1000) > 0) { words += NumToWords(n / 1000) + " тысяч "; n %= 1000; }
            if (n > 0) words += NumToWords(n);
            var kop = ((int)(amount * 100 % 100)).ToString("D2");
            return words.Trim() + " " + kop + " копеек";
        }

        private string NumToWords(long n)
        {
            var units = new[] { "", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };
            var teens = new[] { "десять", "одиннадцать", "двенадцать", "тринадцать", "четырнадцать", "пятнадцать", "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать" };
            var tens = new[] { "", "", "двадцать", "тридцать", "сорок", "пятьдесят", "шестьдесят", "семьдесят", "восемьдесят", "девяносто" };
            var hundreds = new[] { "", "сто", "двести", "триста", "четыреста", "пятьсот", "шестьсот", "семьсот", "восемьсот", "девятьсот" };

            var result = "";
            if (n >= 100) { result += hundreds[n / 100] + " "; n %= 100; }
            if (n >= 20) { result += tens[n / 10] + " "; n %= 10; }
            else if (n >= 10) { result += teens[n - 10] + " "; n = 0; }
            if (n > 0) result += units[n] + " ";
            return result.Trim();
        }


    }
}
