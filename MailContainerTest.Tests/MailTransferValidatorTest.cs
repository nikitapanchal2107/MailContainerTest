using MailContainerTest.Services;
using MailContainerTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MailContainerTest.Tests
{
    public class MailTransferValidatorTest
    {
        private MailTransferValidator _validator;

        public MailTransferValidatorTest(){
             _validator = new MailTransferValidator();
            }

        [Fact]
        private void IsValid_StandardLetter_Allowed()
        {
            var mailContainer = new MailContainerTest.Types.MailContainer
            {
                AllowedMailType = MailContainerTest.Types.AllowedMailType.StandardLetter
            };
            var request = new MailContainerTest.Types.MakeMailTransferRequest
            {
                MailType = MailContainerTest.Types.MailType.StandardLetter
            };
            var result = _validator.IsValid(mailContainer, request);
            Assert.True(result);
        }

        [Fact]
        public void IsValidTransfer_WithValidMailType_ReturnsSuccess()
        {
            var mailContainer = CreateMailContainer(AllowedMailType.StandardLetter, 10, MailContainerStatus.Operational);
            var request = CreateMailTransferRequest(MailType.StandardLetter, 2);

            var result = _validator.IsValid(mailContainer, request);

            Assert.True(result);
        }

        [Fact]
        public void IsValidTransfer_WithInValidMailType_ReturnsFailure()
        {
            // Arrange
            var mailContainer = CreateMailContainer(AllowedMailType.LargeLetter, 10, MailContainerStatus.Operational);
            var request = CreateMailTransferRequest(MailType.StandardLetter, 2);

            // Act
            var result = _validator.IsValid(mailContainer, request);

            // Assert
            Assert.False(result);
        }

        private MakeMailTransferRequest CreateMailTransferRequest(MailType mailType,int numberOfMailItems)
        {
            return new MakeMailTransferRequest
            {
                SourceMailContainerNumber = "sc123",
                MailType = mailType,
                NumberOfMailItems = numberOfMailItems
            };
        }

        private MailContainer CreateMailContainer(AllowedMailType allowedMailType,int capacity,MailContainerStatus mailContainerStatus)
        {
            return new MailContainer
            {
                MailContainerNumber = "123",
                Capacity = capacity,
                Status = mailContainerStatus,
                AllowedMailType = allowedMailType
            };
        }
    }
}
