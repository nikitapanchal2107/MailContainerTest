using Castle.Core.Logging;
using MailContainerTest.Data;
using MailContainerTest.Factory;
using MailContainerTest.Services;
using MailContainerTest.Types;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MailContainerTest.Tests
{
    public class MailTransferServiceTest
    {
        private readonly Mock<IMailContainerDataStoreFactory> _dataStoreFactoryMock;
        private readonly Mock<IMailContainerDataStore> _dataStoreMock;
        private readonly Mock<IMailTransferValidator> _validatorMock;
        private readonly Mock<MailContainerTest.Logging.ILogger> _logger;
        private readonly IMailTransferService _mailTransferService;

        public MailTransferServiceTest()
        {
            _dataStoreFactoryMock = new Mock<IMailContainerDataStoreFactory>();
            _dataStoreMock = new Mock<IMailContainerDataStore>();
            _validatorMock = new Mock<IMailTransferValidator>();
            _logger = new Mock<MailContainerTest.Logging.ILogger>();

            _dataStoreFactoryMock.Setup(f => f.GetDataStore()).Returns(_dataStoreMock.Object);

            _mailTransferService = new MailTransferService(
                _dataStoreFactoryMock.Object,
                _validatorMock.Object,
                _logger.Object);
        }

        [Fact]
        public void MakeMailTransfer_Success_ValidatorAndUpdateCapacity()
        {
            var request = CreateMailTransferRequest("SC123", 2);
            var mailContainer = CreateMailContainer(10); 
            
            _dataStoreMock.Setup(ds => ds.GetMailContainer(request.SourceMailContainerNumber)).Returns(mailContainer);
            _validatorMock.Setup(v => v.IsValid(mailContainer, request)).Returns(true);

            var result = _mailTransferService.MakeMailTransfer(request);

            Assert.True(result.Success);
            Assert.Equal(8, mailContainer.Capacity);
            _dataStoreMock.Verify(ds => ds.UpdateMailContainer(mailContainer), Times.Once);

        }


        [Fact]
        public void MakeMailTransfer_Failure_DoesNotUpdateCapacity()
        {
            var request = CreateMailTransferRequest("SC123", 2);
            var mailContainer = CreateMailContainer(10);

            _dataStoreMock.Setup(ds => ds.GetMailContainer(request.SourceMailContainerNumber)).Returns(mailContainer);
            _validatorMock.Setup(v => v.IsValid(mailContainer, request)).Returns(false);

            var result = _mailTransferService.MakeMailTransfer(request);

            Assert.False(result.Success); 
            _dataStoreMock.Verify(ds => ds.UpdateMailContainer(mailContainer), Times.Never);
        }

        [Fact]
        public void MakeMailTransfer_NullContainer_DoesNotCallValidatorOrCapacityUpdater()
        {

            var request = CreateMailTransferRequest("SC123", 2);
            var mailContainer = (MailContainer?)null;
            var req = new MakeMailTransferRequest { SourceMailContainerNumber = "MC123", MailType = MailType.StandardLetter, NumberOfMailItems = 1 };
            _dataStoreMock.Setup(ds => ds.GetMailContainer(request.SourceMailContainerNumber)).Returns(mailContainer);

            var result = _mailTransferService.MakeMailTransfer(req);

            Assert.False(result.Success);
            _validatorMock.Verify(v => v.IsValid(mailContainer,request), Times.Never);
            _dataStoreMock.Verify(ds => ds.UpdateMailContainer(mailContainer), Times.Never);
        }

        
        private MakeMailTransferRequest CreateMailTransferRequest(string sourceMailContainerNumber, int numberOfMailItems)
        {
            return new MakeMailTransferRequest 
            { 
                SourceMailContainerNumber = sourceMailContainerNumber, 
                MailType = MailType.StandardLetter, 
                NumberOfMailItems = numberOfMailItems
            };
        }
        
        private MailContainer CreateMailContainer(int capacity)
        {
            return new MailContainer
            {
                MailContainerNumber = "123",
                Capacity = capacity,
                Status = MailContainerStatus.Operational,
                AllowedMailType = AllowedMailType.StandardLetter
            };
        }
    }
}
