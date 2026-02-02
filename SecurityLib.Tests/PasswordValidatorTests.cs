using SecurityLib;
using Xunit;
using System.Linq;

namespace SecurityLib.Tests
{
    public class PasswordValidatorTests
    {
        private readonly PasswordValidator _validator = new();

        [Fact]
        public void Empty_ReturnsError()
        {
            var password = string.Empty;

            var errors = _validator.Validate(password);

            Assert.Contains(errors, e => e.Code == "EMPTY");
        }

    
        [Theory]
        [InlineData(" Short1!", "LEN")]          
        [InlineData("nouppercase1!", "UPPER")]   
        [InlineData("NOLOWERCASE1!", "LOWER")]   
        [InlineData("NoDigits!!!", "DIGIT")]     
        [InlineData("NoSpecials1234", "SPECIAL")] 
        public void MissingRequirements_ReturnsProperCodes(string password, string expectedCode)
        {
            var errors = _validator.Validate(password);

            Assert.Contains(errors, e => e.Code == expectedCode);
        }

        [Theory]
        [InlineData("password")]   
        [InlineData("qwerty")]        
        [InlineData("123456")]        
        [InlineData("admin")]          
        [InlineData("PASSWORD")]      
        [InlineData("QwErTy")]         
        public void Banned_CommonPasswords(string password)
        {
            var errors = _validator.Validate(password);

            Assert.Contains(errors, e => e.Code == "BANNED");
        }

        [Fact]
        public void LeadingOrTrailingSpaces_Disallowed()
        {
            var password = " Abcdef1!Abcd "; 

            var errors = _validator.Validate(password);

            Assert.Contains(errors, e => e.Code == "TRIM");
        }

        [Fact]
        public void InnerSpaces_Allowed()
        {
            var password = "Abcdef 1!Abcd";  

            var errors = _validator.Validate(password);

            Assert.DoesNotContain(errors, e => e.Code == "TRIM");
        }


        [Fact]
        public void RepeatingCharacter4Times_Disallowed()
        {
            var password = "AAAAbcdef1!"; 

            var errors = _validator.Validate(password);

            Assert.Contains(errors, e => e.Code == "REPEAT");
        }

        [Fact]
        public void RepeatingCharacter3Times_Allowed()
        {
            var password = "AAABcdef1!Za";  

            var errors = _validator.Validate(password);

            Assert.DoesNotContain(errors, e => e.Code == "REPEAT");
        }

        [Theory]
        [InlineData("GoodPassw0rd!")]   
        [InlineData("MySecure#Pass123")]   
        [InlineData("Test@Password999")]   
        [InlineData("Abc123!@#Def")]      
        public void StrongPassword_NoErrors(string password)
        {
            var errors = _validator.Validate(password);

            Assert.Empty(errors);
        }


        [Fact]
        public void MultipleViolations_ReturnsMultipleErrors()
        {
            var password = "abc";

            var errors = _validator.Validate(password);

            Assert.True(errors.Count >= 4, $"ќжидали минимум 4 ошибки, получили {errors.Count}");

            Assert.Contains(errors, e => e.Code == "LEN");
            Assert.Contains(errors, e => e.Code == "UPPER");
            Assert.Contains(errors, e => e.Code == "DIGIT");
            Assert.Contains(errors, e => e.Code == "SPECIAL");
        }
    }
}
