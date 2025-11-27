using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System.Net;

namespace Lab5
{
    public class Tests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void ForgotPassword_Submit_ShowsInternalServerError()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/forgot_password");

            var emailInput = driver.FindElement(By.Id("email"));
            var submitBtn = driver.FindElement(By.Id("form_submit"));

            emailInput.SendKeys("test@example.com");

            submitBtn.Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            var header = wait.Until(d => d.FindElement(By.TagName("h1")));

            Assert.That(header.Text, Is.EqualTo("Internal Server Error"));
        }


        [TestCase(0.5)]
        [TestCase(2.0)]
        [TestCase(3.5)]
        [TestCase(5.0)]
        public void HorizontalSlider_Value_Should_Be_Correct(double expected)
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/horizontal_slider");

            var slider = driver.FindElement(By.CssSelector("input[type='range']"));
            var value = driver.FindElement(By.Id("range"));
            double step = 0.5;

            Actions actions = new Actions(driver);
            actions.MoveToElement(slider, -slider.Size.Width / 2 + 2, 0).Click().Perform();

            for (double i = 0; i < expected; i += step)
            {
                slider.SendKeys(Keys.ArrowRight);
            }

            double actual = double.Parse(value.Text, System.Globalization.CultureInfo.InvariantCulture);
            Assert.That(actual, Is.EqualTo(expected));
        }

        [TestCase("Option 1", "1")]
        [TestCase("Option 2", "2")]
        public void Dropdown_Select_ShouldBeCorrect(string optionText, string optionValue)
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");

            var dropdown = driver.FindElement(By.Id("dropdown"));
            var selectElement = new SelectElement(dropdown);

            selectElement.SelectByValue(optionValue);

            Assert.That(selectElement.SelectedOption.Text, Is.EqualTo(optionText));
        }

        [Test]
        public void Typos_Texts_ShouldBeCorrect()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/typos");


            var header = driver.FindElement(By.CssSelector(".example h3"));
            Assert.That(header.Text, Is.EqualTo("Typos"));

            var firstParagraph = driver.FindElement(By.CssSelector(".example p:nth-of-type(1)"));
            Assert.That(firstParagraph.Text, Is.EqualTo("This example demonstrates a typo being introduced. It does it randomly on each page load."));

            var secondParagraph = driver.FindElement(By.CssSelector(".example p:nth-of-type(2)"));
            string text = secondParagraph.Text;

            Assert.That(text == "Sometimes you'll see a typo, other times you won't." ||
                            text == "Sometimes you'll see a typo, other times you won,t.",
                            "Second paragraph does not match expected text.");
        }

        [Test]
        public void EntryAd_ModalShouldAppear_AndCanBeClosed()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/entry_ad");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IWebElement modal = driver.FindElement(By.CssSelector(".modal"));
            Thread.Sleep(2000);
            Assert.That(modal.Displayed);

            IWebElement closeBtn = modal.FindElement(By.CssSelector(".modal-footer p"));
            closeBtn.Click();

            IWebElement modalAfterClose = driver.FindElement(By.CssSelector(".modal"));
            Assert.That(modalAfterClose.Displayed, Is.EqualTo(false));

        }

        [Test]
        public void EntryAd_ModalShouldNotAppearAfterReload()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/entry_ad");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IWebElement modal = driver.FindElement(By.CssSelector(".modal"));
            Thread.Sleep(2000);

            IWebElement closeBtn = modal.FindElement(By.CssSelector(".modal-footer p"));
            closeBtn.Click();
            Thread.Sleep(1000);
            driver.Navigate().Refresh();
            Thread.Sleep(1000);

            var modalAfterReload = driver.FindElement(By.Id("modal"));
            Assert.That(modalAfterReload.Displayed, Is.EqualTo(false));
        }

        [Test]
        public void FileDownload_FilesShouldBeAccessible()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/download");

            var files = driver.FindElements(By.CssSelector(".example a"));
            Assert.That(files.Count, Is.GreaterThan(0));

            var firstFile = files[0];
            string url = firstFile.GetAttribute("href");
            Assert.That(!string.IsNullOrEmpty(url), Is.True);

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "HEAD";

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "File should be accessible for download");
            }
        }

        [Test]
        public void BasicAuth_ShouldLoginSuccessfully()
        {
            driver.Navigate().GoToUrl("https://admin:admin@the-internet.herokuapp.com/basic_auth");

            var message = driver.FindElement(By.CssSelector(".example p")).Text;
            Assert.That(message, Does.Contain("Congratulations! You must have the proper credentials."));
        }

        [Test]
        public void BasicAuth_ShouldFailWithWrongCredentials_Clean()
        {
            string url = "https://the-internet.herokuapp.com/basic_auth";
            var request = (HttpWebRequest)WebRequest.Create(url);

            request.Credentials = new NetworkCredential("wrong", "wrong");
            request.Method = "GET";

            HttpWebResponse response = null;

            try
            {
                response = (HttpWebResponse)request.GetResponse();
                Assert.Fail();
            }
            catch (WebException ex)
            {
                response = (HttpWebResponse)ex.Response;
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            }
        }

        [Test]
        public void DynamicLoading_Example1_ShouldLoadAndShowText()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading");

            var example1Link = driver.FindElement(By.LinkText("Example 1: Element on page that is hidden"));
            example1Link.Click();

            var helloWorld = driver.FindElement(By.CssSelector("#finish h4"));
            Assert.That(helloWorld.Displayed, Is.EqualTo(false));

            var startButton = driver.FindElement(By.CssSelector("#start button"));
            startButton.Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => helloWorld.Displayed);

            Assert.That(helloWorld.Text, Is.EqualTo("Hello World!"));
        }

        [Test]
        public void DynamicLoading_Example2_ShouldLoadAndShowText()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading");

            var example2Link = driver.FindElement(By.LinkText("Example 2: Element rendered after the fact"));
            example2Link.Click();

            Assert.That(driver.FindElements(By.CssSelector("#finish h4")).Count, Is.EqualTo(0));

            var startButton = driver.FindElement(By.CssSelector("#start button"));
            startButton.Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var helloWorld = wait.Until(d =>
            {
                var elements = d.FindElements(By.CssSelector("#finish h4"));
                return elements.Count > 0 && elements[0].Displayed ? elements[0] : null;
            });

            Assert.That(helloWorld.Text, Is.EqualTo("Hello World!"));
        }

        [Test]
        public void ContextMenu_ShouldShowAlert()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/context_menu");

            var hotSpot = driver.FindElement(By.Id("hot-spot"));
            Assert.That(hotSpot.Displayed, Is.True);

            Actions actions = new Actions(driver);
            actions.ContextClick(hotSpot).Perform();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IAlert alert = wait.Until(d =>
            {
                try
                {
                    return d.SwitchTo().Alert();
                }
                catch (NoAlertPresentException)
                {
                    return null;
                }
            });

            Assert.That(alert, Is.Not.Null);
            Assert.That(alert.Text, Is.EqualTo("You selected a context menu"));

            alert.Accept();
        }

        [Test]
        [TestCase("200")]
        [TestCase("301")]
        [TestCase("404")]
        [TestCase("500")]
        public void Redirector_StatusCodePage_ShouldShowCorrectMessage(string statusCode)
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/redirector");

            var redirectLink = driver.FindElement(By.Id("redirect"));
            redirectLink.Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.Url.Contains("/status_codes"));

            var codeLink = driver.FindElement(By.LinkText(statusCode));
            codeLink.Click();

            var message = wait.Until(d => d.FindElement(By.CssSelector(".example p")));

            Assert.That(message.Text, Does.Contain($"This page returned a {statusCode} status code."));
        }



        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
