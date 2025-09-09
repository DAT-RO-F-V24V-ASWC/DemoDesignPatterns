// See https://aka.ms/new-console-template for more information

using DemoDesignPatterns;
using DemoDesignPatterns.Comments;
using DemoDesignPatterns.Configuration;
using DemoDesignPatterns.TemplatePettern;
using DemoDesignPatterns.TracingLogging;

Console.WriteLine("Hello, World!");

DesignWorkerTemplate dworker = new DesignWorkerTemplate();
//dworker.Start();

CommentWorker cworker = new CommentWorker();
//int res = cworker.SomeSillyMethod(45, "3");

ConfigReaderWorker confworker = new ConfigReaderWorker();
//confworker.StartReadConfigfile("C:\\Users\\PELE\\source\\repos\\DemoDesignPatterns\\DemoDesignPatterns\\Configuration\\ConfigDemo.xml");

LoggerWorker lworker = new LoggerWorker();
lworker.StartLoggerService();

