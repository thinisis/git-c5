namespace KiemThuTuDong
{
    internal static class ExcelData
    {
        public static List<Account> ExcelDataToList(string url)
        {
            SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");

            var workbook = ExcelFile.Load(url);
            var worksheet = workbook.Worksheets[0];

            var dataTable = worksheet.CreateDataTable(new CreateDataTableOptions()
            {
                ColumnHeaders = true,
                StartRow = 1,
                StartColumn = 2,
                NumberOfColumns = 2,
                NumberOfRows = worksheet.Rows.Count - 1,
                Resolution = ColumnTypeResolution.AutoPreferStringCurrentCulture
            });

            List<Account> accountList = new();
            foreach (DataRow row in dataTable.Rows)
            {
                accountList.Add(new Account
                {
                    Username = row[0].ToString() ?? string.Empty,
                    Password = row[1].ToString() ?? string.Empty
                });
            }
            return accountList;
        }
    }
}
