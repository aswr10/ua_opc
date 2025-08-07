using Opc.Ua.Server;
using Opc.Ua.Configuration;
using Opc.Ua;
using System;
class Program

{
    static void Main(string[] args)

    {

        ApplicationInstance application = new ApplicationInstance

        {

            ApplicationName = "My OPC UA Server",

            ApplicationType = ApplicationType.Server,

            ConfigSectionName = "MyOpcServer"

        };


        // load the application configuration.
        application.LoadApplicationConfiguration("C:/Study/Asp.NET/UaServer/UaServer/MyOpcServer.Config.xml", false).Wait();

        // check the application certificate.
        application.CheckApplicationInstanceCertificate(false, 0).Wait();

        application.Start(new MyOpcServer()).Wait();

        Console.WriteLine("Server started. Press Enter to exit...");

        Console.ReadLine();

    }

}