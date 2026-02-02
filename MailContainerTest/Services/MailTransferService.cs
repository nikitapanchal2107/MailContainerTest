using MailContainerTest.Data;
using MailContainerTest.Factory;
using MailContainerTest.Logging;
using MailContainerTest.Types;
using System.Configuration;

namespace MailContainerTest.Services
{
    public class MailTransferService : IMailTransferService
    {
        private readonly IMailContainerDataStoreFactory _dataStoreFactory;
        private readonly IMailTransferValidator _validator;
        private readonly ILogger _logger;

        public MailTransferService(IMailContainerDataStoreFactory dataStoreFactory, IMailTransferValidator validator ,ILogger logger)
        {
            _dataStoreFactory = dataStoreFactory ?? throw new ArgumentNullException(nameof(dataStoreFactory));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        }

        public MakeMailTransferResult MakeMailTransfer(MakeMailTransferRequest request)
        {
            _logger.Information($"Started MakeMailTransfer for {request.SourceMailContainerNumber}");
            var result = new MakeMailTransferResult() { Success = false };
            try
            {
                if (request == null)
                    return Warning($"Mail Transer Request for {request.SourceMailContainerNumber} is null");
                    
                var dataStore = _dataStoreFactory.GetDataStore();
                var mailContainer = dataStore.GetMailContainer(request.SourceMailContainerNumber);

                if (mailContainer == null)
                    return Warning($"Mail container for {request.SourceMailContainerNumber} is not found");

                if (!_validator.IsValid(mailContainer, request))
                    return Warning($"Mail container is not valid for {request.MailType}");

                mailContainer.Capacity -= request.NumberOfMailItems;
                dataStore.UpdateMailContainer(mailContainer);

                result.Success = true;
                _logger.Information($"Finished MakeMailTransfer for {request.SourceMailContainerNumber}");
                return result;
            }
            catch (Exception ex) {
                _logger.Error("Unexpected error occured while tranfering mail", ex);
                return result;
            }

            MakeMailTransferResult Warning(string message)
            {
                _logger.Warning(message);
                return result;
            }

        }



    }
}
