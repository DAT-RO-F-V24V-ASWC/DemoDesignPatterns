using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace DemoDesignPatterns.Configuration
{
    public class ConfigReaderWorker
    {
        public void StartReadConfigfile(string configfile)
        {
            XmlDocument cnf = new XmlDocument();
            cnf.Load(configfile);

            XmlNode? portNode = cnf.DocumentElement?.SelectSingleNode("Port");
            if (portNode != null)
            {
                int portNo = Convert.ToInt32(portNode.InnerText.Trim());
                Console.WriteLine($"Port nummer {portNo}");
            }

            XmlNode? nameNode = cnf.DocumentElement?.SelectSingleNode("Name");
            if (nameNode != null)
            {
                string name = nameNode.InnerText.Trim();
                Console.WriteLine($"Name is {name}");
            }
        }
    }
}
