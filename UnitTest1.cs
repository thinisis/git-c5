namespace KiemThuTuDong
{
    [TestFixture]
    public class Tests
    {
        private static readonly string LoginUrl =
            Environment.GetEnvironmentVariable("LOGIN_TEST_URL") ??
            "http://thinnguyenvn-001-site1.btempurl.com/Account/Login";

        private static IEnumerable<Account> LoginAccounts()
        {
            var testCasePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestCase", "TestCase.xlsx");
            return ExcelData.ExcelDataToList(testCasePath);
        }

        [TestCaseSource(nameof(LoginAccounts))]
        public void TestLogin(Account account)
        {
            ChromeDriverService service = ChromeDriverService.CreateDefaultService();
            service.HideCommandPromptWindow = true;

            using IWebDriver driver = new ChromeDriver(service);
            driver.Navigate().GoToUrl(LoginUrl);

            driver.FindElement(By.Id("username")).SendKeys(account.Username);
            driver.FindElement(By.Id("password")).SendKeys(account.Password);
            driver.FindElement(By.Id("password")).Submit();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var message = wait.Until(d => d.FindElement(By.XPath("/html/body/div[2]/div/div/div/div/div/div/form/div[1]/div[1]")));

            Assert.That(message.Displayed, Is.True, "Expected the login result message to be displayed.");
        }
    }
}
