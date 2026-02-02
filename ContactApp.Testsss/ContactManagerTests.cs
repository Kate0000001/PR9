namespace ContactApp.Testsss
{
    [TestClass]
    public class ContactManagerTests
    {
        private ContactManager _contactManager;

        [TestInitialize]
        public void Setup()
        {
            _contactManager = new ContactManager();
        }

        [TestMethod]
        public void AddContact_ShouldIncreaseCount()
        {
            int initialCount = _contactManager.Contacts.Count;
            _contactManager.AddContact("Валентина", "333-33-33");
            Assert.AreEqual(initialCount + 1, _contactManager.Contacts.Count);
        }

        [TestMethod]
        public void AddContact_ShouldReturnTrue_WhenSuccessful()
        {
            bool result = _contactManager.AddContact("Иван", "123-45-67");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AddContact_ShouldReturnFalse_WhenDuplicate()
        {
            _contactManager.AddContact("Петр", "222-22-22");
            bool result = _contactManager.AddContact("Петр", "999-99-99");
            Assert.IsFalse(result);
            Assert.AreEqual(1, _contactManager.Contacts.Count);
        }

        [TestMethod]
        public void AddContact_ShouldBeCaseInsensitive()
        {
            _contactManager.AddContact("Петр", "222-22-22");
            bool result = _contactManager.AddContact("ПЕТР", "999-99-99");
            Assert.IsFalse(result);
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void AddContact_ShouldThrowException_WhenNameIsEmpty()
        {
            _contactManager.AddContact("", "123-45-67");
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void AddContact_ShouldThrowException_WhenPhoneIsEmpty()
        {
            _contactManager.AddContact("Иван", "");
        }

        [TestMethod]
        public void RemoveContact_ShouldDecreaseCount()
        {
            _contactManager.AddContact("Василий", "222-22-22");
            int initialCount = _contactManager.Contacts.Count;
            _contactManager.RemoveContact("Василий");
            Assert.AreEqual(initialCount - 1, _contactManager.Contacts.Count);
        }

        [TestMethod]
        public void RemoveContact_ShouldReturnTrue_WhenSuccessful()
        {
            _contactManager.AddContact("Николай", "666-66-66");
            bool result = _contactManager.RemoveContact("Николай");
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void RemoveContact_ShouldReturnFalse_WhenNotFound()
        {
            bool result = _contactManager.RemoveContact("НесуществующийКонтакт");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void RemoveContact_ShouldBeCaseInsensitive()
        {
            _contactManager.AddContact("Мария", "777-77-77");
            bool result = _contactManager.RemoveContact("мария");
            Assert.IsTrue(result);
            Assert.AreEqual(0, _contactManager.Contacts.Count);
        }

        [TestMethod]
        public void FindContact_ShouldReturnContact_WhenFound()
        {
            _contactManager.AddContact("Ирина", "555-55-55");
            var contact = _contactManager.FindContact("Ирина");
            Assert.IsNotNull(contact);
            Assert.AreEqual("Ирина", contact.Name);
            Assert.AreEqual("555-55-55", contact.Phone);
        }

        [TestMethod]
        public void FindContact_ShouldReturnNull_WhenNotFound()
        {
            var contact = _contactManager.FindContact("УтконосЕдинорог");
            Assert.IsNull(contact);
        }

        [TestMethod]
        public void FindContact_ShouldBeCaseInsensitive()
        {
            _contactManager.AddContact("Юлия", "888-88-88");
            var contact = _contactManager.FindContact("ЮЛИЯ");
            Assert.IsNotNull(contact);
        }

        [TestMethod]
        public void SearchContacts_ShouldReturnPartialMatches()
        {
            _contactManager.AddContact("Владимир", "111-11-11");
            _contactManager.AddContact("Вадим", "222-22-22");
            _contactManager.AddContact("Петр", "333-33-33");
            var results = _contactManager.SearchContacts("В");
            Assert.AreEqual(2, results.Count);
        }

        [TestMethod]
        public void SearchContacts_ShouldReturnEmpty_WhenQueryIsEmpty()
        {
            _contactManager.AddContact("Александр", "999-99-99");
            var results = _contactManager.SearchContacts("");
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void SearchContacts_ShouldReturnEmpty_WhenNoMatches()
        {
            _contactManager.AddContact("Анна", "444-44-44");
            var results = _contactManager.SearchContacts("Зинаида");
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void ClearAll_ShouldRemoveAllContacts()
        {
            _contactManager.AddContact("Контакт 1", "111-11-11");
            _contactManager.AddContact("Контакт 2", "222-22-22");
            _contactManager.AddContact("Контакт 3", "333-33-33");
            _contactManager.ClearAll();
            Assert.AreEqual(0, _contactManager.Contacts.Count);
        }

        [TestMethod]
        public void FullCycle_AddFindDelete()
        {
            bool addResult = _contactManager.AddContact("Елена", "123-45-67");
            Assert.IsTrue(addResult);

            var found = _contactManager.FindContact("Елена");
            Assert.IsNotNull(found);

            bool removeResult = _contactManager.RemoveContact("Елена");
            Assert.IsTrue(removeResult);

            var notFound = _contactManager.FindContact("Елена");
            Assert.IsNull(notFound);
        }

        [TestMethod]
        public void Contact_ToString_ShouldReturnFormatted()
        {
            var contact = new Contact("Тест", "123-456");
            string result = contact.ToString();
            Assert.AreEqual("Тест - 123-456", result);
        }
    }
}
