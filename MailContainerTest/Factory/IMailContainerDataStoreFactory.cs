using MailContainerTest.Data;
using MailContainerTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailContainerTest.Factory
{
    public interface IMailContainerDataStoreFactory
    {
        public IMailContainerDataStore GetDataStore();
    }
}
