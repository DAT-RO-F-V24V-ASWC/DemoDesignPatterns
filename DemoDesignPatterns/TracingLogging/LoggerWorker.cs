using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoDesignPatterns.TracingLogging
{
    public class LoggerWorker
    {
        public void StartLoggerService()
        {
            TraceSource ts = new TraceSource("Peters Log", SourceLevels.All);
            ts.Switch = new SourceSwitch("log", SourceLevels.All.ToString());



            TraceListener clistner = new ConsoleTraceListener();
            ts.Listeners.Add(clistner);
            clistner.Filter = new EventTypeFilter(SourceLevels.Error);

            ts.Listeners.Add(new TextWriterTraceListener("peterslog.txt"));
            ts.Listeners.Add(new XmlWriterTraceListener("peterslog.xml"));

            TraceListener eventLogger = new EventLogTraceListener("Application");
            ts.Listeners.Add(eventLogger);

            // I stedet for Console writelne 
            ts.TraceEvent(TraceEventType.Information, 2, "info");
            ts.TraceEvent(TraceEventType.Warning, 2, "warning");
            ts.TraceEvent(TraceEventType.Error, 2, "error");
            ts.TraceEvent(TraceEventType.Critical, 2, "crit");


            // alternativt kald flush efter hvert ts.TrcaeEvent
            ts.Close();
        }
    }
}
