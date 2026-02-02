using MailContainerTest.Data;
using MailContainerTest.Types;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailContainerTest.Factory
{
    public class MailContainerDataStoreFactory: IMailContainerDataStoreFactory
    {
        public IMailContainerDataStore GetDataStore()
        {
            var dataStoreType = ConfigurationManager.AppSettings["DataStoreType"];

            return Enum.TryParse(dataStoreType, out DataStoreType result)
                ? new BackupMailContainerDataStore()
                : new MailContainerDataStore();
        }

    }
}
