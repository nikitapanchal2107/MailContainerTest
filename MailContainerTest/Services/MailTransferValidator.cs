using MailContainerTest.Logging;
using MailContainerTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailContainerTest.Services
{
    public class MailTransferValidator : IMailTransferValidator
    {
       
        public bool IsValid(MailContainer? mailContainer, MakeMailTransferRequest request)
        {

            return request.MailType switch
            {
                MailType.StandardLetter =>
                    (mailContainer.AllowedMailType & AllowedMailType.StandardLetter) == AllowedMailType.StandardLetter,

                MailType.LargeLetter =>
                    (mailContainer.AllowedMailType & AllowedMailType.LargeLetter) == AllowedMailType.LargeLetter
                    && mailContainer.Capacity >= request.NumberOfMailItems,

                MailType.SmallParcel =>
                    (mailContainer.AllowedMailType & AllowedMailType.SmallParcel) == AllowedMailType.SmallParcel
                    && mailContainer.Status == MailContainerStatus.Operational,

                _ => false,
            };
        }
    }
}
