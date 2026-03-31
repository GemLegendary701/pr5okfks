using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;
using Xunit;

namespace Pr3
{
    public class SeleniumTest : IDisposable
    {
        IWebDriver _driver = new ChromeDriver();

        public void Dispose()
        {
            _driver.Quit();
        }

        [Fact]
        public void Test01_OpenSite()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "📝 Сервис заметок";
            string xpath = "/html/body/div/header/div[1]/h1";
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Thread.Sleep(1000);
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test02_RegisterNewUser()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Регистрация успешна. Теперь выполните вход.";
            string xpath = "//*[@id=\"message\"]/span";
            _driver.FindElement(By.Id("registerTab")).Click();
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser5556663332");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass5556663332");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test03_RegisterWithExistingLogin()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Пользователь с таким логином уже существует.";
            string xpath = "//*[@id=\"message\"]/span";
            _driver.FindElement(By.Id("registerTab")).Click();
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test04_LoginWithValidCredentials()
        {
            string expected = "Здравствуйте, TestUser555666333!";
            _driver.Url = "https://test.webmx.ru";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.Id("welcomeText"));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test05_LoginWithEmptyUsername()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заполните это поле.";
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            string message = loginInput.GetAttribute("validationMessage");
            Assert.Equal(expected, message);
            _driver.Close();
        }

        [Fact]
        public void Test06_LoginWithEmptyPassword()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заполните это поле.";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            string message = passwordInput.GetAttribute("validationMessage");
            Assert.Equal(expected, message);
            _driver.Close();
        }

        [Fact]
        public void Test07_LoginWithShortUsername()
        {
            _driver.Url = "https://test.webmx.ru";
            string login = "Te";
            string expected = "Минимально допустимое количество символов: 3. Длина текста сейчас: 2.";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys(login);
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            string message = loginInput.GetAttribute("validationMessage");
            Assert.Equal(expected, message);
            _driver.Close();
        }

        [Fact]
        public void Test08_LoginWithShortPassword()
        {
            _driver.Url = "https://test.webmx.ru";
            string password = "Tes";
            string expected = "Минимально допустимое количество символов: 6. Длина текста сейчас: 3.";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys(password);
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            string message = passwordInput.GetAttribute("validationMessage");
            Assert.Equal(expected, message);
            _driver.Close();
        }

        [Fact]
        public void Test09_LoginWithWrongUsername()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Неверный логин или пароль.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("WrongUser");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test10_LoginWithWrongPassword()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Неверный логин или пароль.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("WrongPass");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test11_LogoutFromProfile()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Вы вышли из системы.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement logoutbtn = _driver.FindElement(By.Id("logoutBtn"));
            logoutbtn.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test12_CreateNewNote()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заметка создана.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement newNoteBtn = _driver.FindElement(By.Id("newNoteBtn"));
            newNoteBtn.Click();
            Thread.Sleep(500);
            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.SendKeys("Моя первая заметка");
            IWebElement descInput = _driver.FindElement(By.Id("noteContent"));
            descInput.SendKeys("Содержание моей заметки");
            IWebElement savebtn = _driver.FindElement(By.Id("saveBtn"));
            savebtn.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test13_CreateNoteWithoutTitle()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заполните это поле.";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);
            IWebElement newNoteBtn = _driver.FindElement(By.Id("newNoteBtn"));
            newNoteBtn.Click();
            Thread.Sleep(500);
            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.Clear();
            IWebElement descInput = _driver.FindElement(By.Id("noteContent"));
            descInput.SendKeys("Содержание без заголовка");
            IWebElement savebtn = _driver.FindElement(By.Id("saveBtn"));
            savebtn.Click();
            Thread.Sleep(1000);
            string message = titleInput.GetAttribute("validationMessage");
            Assert.Equal(expected, message);
            _driver.Close();
        }

        [Fact]
        public void Test14_EditExistingNote()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заметка обновлена.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(2000);
            IWebElement newNoteBtn = _driver.FindElement(By.Id("newNoteBtn"));
            newNoteBtn.Click();
            Thread.Sleep(500);
            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.SendKeys("Моя первая заметка");
            IWebElement descInput = _driver.FindElement(By.Id("noteContent"));
            descInput.SendKeys("Содержание моей заметки");
            IWebElement savebtn = _driver.FindElement(By.Id("saveBtn"));
            savebtn.Click();
            Thread.Sleep(1000);
            titleInput.Clear();
            titleInput.SendKeys("Измененная заметка");
            savebtn.Click();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test15_DeleteExistingNote()
        {
            _driver.Url = "https://test.webmx.ru";
            string expected = "Заметка удалена.";
            string xpath = "//*[@id=\"message\"]/span";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(2000);
            IWebElement newNoteBtn = _driver.FindElement(By.Id("newNoteBtn"));
            newNoteBtn.Click();
            Thread.Sleep(500);
            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.SendKeys("Заметка для удаления");
            IWebElement descInput = _driver.FindElement(By.Id("noteContent"));
            descInput.SendKeys("Содержание для удаления");
            IWebElement savebtn = _driver.FindElement(By.Id("saveBtn"));
            savebtn.Click();
            Thread.Sleep(1000);
            IWebElement deletebtn = _driver.FindElement(By.Id("deleteBtn"));
            deletebtn.Click();
            Thread.Sleep(500);
            _driver.SwitchTo().Alert().Accept();
            Thread.Sleep(1000);
            IWebElement result = _driver.FindElement(By.XPath(xpath));
            Assert.Equal(expected, result.Text);
            _driver.Close();
        }

        [Fact]
        public void Test16_SearchNotes()
        {
            _driver.Url = "https://test.webmx.ru";
            IWebElement loginInput = _driver.FindElement(By.Id("authUsername"));
            loginInput.SendKeys("TestUser555666333");
            IWebElement passwordInput = _driver.FindElement(By.Id("authPassword"));
            passwordInput.SendKeys("TestPass555666333");
            IWebElement authsumbit = _driver.FindElement(By.Id("authSubmit"));
            authsumbit.Click();
            Thread.Sleep(1000);

            string searchWord = "первая";
            IWebElement searchInput = _driver.FindElement(By.Id("searchInput"));
            searchInput.SendKeys(searchWord);
            Thread.Sleep(2000);

            IWebElement notesList = _driver.FindElement(By.Id("notesList"));
            Assert.Contains(searchWord, notesList.Text);
            _driver.Close();
        }
    }
}