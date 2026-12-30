// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Rebus.Config;

namespace TrashInspection.Pn.Installers
{
    public class RebusInstaller : IWindsorInstaller
    {
        private readonly string customerNo;
        private readonly string connectionString;
        private readonly int maxParallelism;
        private readonly int numberOfWorkers;
        private readonly string rabbitMqUser;
        private readonly string rabbitMqPassword;
        private readonly string rabbitMqHost;

        public RebusInstaller(string customerNo, string connectionString, int maxParallelism, int numberOfWorkers,
                              string rabbitMqUser, string rabbitMqPassword, string rabbitMqHost)
        {
            if (string.IsNullOrEmpty(connectionString)) throw new ArgumentNullException(nameof(connectionString));
            this.customerNo = customerNo;
            this.connectionString = connectionString;
            this.maxParallelism = maxParallelism;
            this.numberOfWorkers = numberOfWorkers;
            this.rabbitMqUser = rabbitMqUser;
            this.rabbitMqPassword = rabbitMqPassword;
            this.rabbitMqHost = rabbitMqHost;
        }

        public void Install(IWindsorContainer container, IConfigurationStore store)
        {
            Configure.With(new CastleWindsorContainerAdapter(container))
                .Logging(l => l.ColoredConsole())
                .Transport(t => t.UseRabbitMq(
                    $"amqp://{rabbitMqUser}:{rabbitMqPassword}@{rabbitMqHost}",
                    $"{customerNo}-eform-angular-trashinspection-plugin"))
                .Options(o =>
                {
                    o.SetMaxParallelism(maxParallelism);
                    o.SetNumberOfWorkers(numberOfWorkers);
                })
                .Start();
        }
    }
}
