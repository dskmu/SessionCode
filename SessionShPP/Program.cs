using System;
using System.Collections.Generic;
using SessionShPP;

class Program
{
    static void Main()
    {
        IServerBuilder developmentBuilder = new DevelopmentServerBuilder();
        VirtualServer developmentServer = developmentBuilder.Build();
        Console.WriteLine("Development Server Details:");
        Console.WriteLine(developmentServer.GetServerDetails());
        IServerBuilder productionBuilder = new ProductionServerBuilder();
        VirtualServer productionServer = productionBuilder.Build();
        Console.WriteLine("Production Server Details:");
        Console.WriteLine(productionServer.GetServerDetails());

    }
}