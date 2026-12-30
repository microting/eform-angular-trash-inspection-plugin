// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Castle.MicroKernel.Registration;
using Castle.Windsor;
using eFormCore;
using Microting.eForm.Dto;
using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormTrashInspectionBase.Infrastructure.Data;
using Microting.eFormTrashInspectionBase.Infrastructure.Data.Factories;
using Rebus.Bus;
using TrashInspection.Pn.Abstractions;
using TrashInspection.Pn.Infrastructure.Helpers;
using TrashInspection.Pn.Installers;

namespace TrashInspection.Pn.Services
{
    public class RebusService : IRebusService
    {
        private IBus _bus;
        private IWindsorContainer _container;
        private string _connectionString;
        private string _sdkConnectionString;
        private readonly IEFormCoreService _coreHelper;
        private DbContextHelper _dbContextHelper;

        public RebusService(IEFormCoreService coreHelper)
        {
            _coreHelper = coreHelper;
            _container = new WindsorContainer();
        }

        public async Task Start(string sdkConnectionString, string connectionString, int maxParallelism, int numberOfWorkers)
        {
            _connectionString = connectionString;
            _sdkConnectionString = sdkConnectionString;

            Core core = await _coreHelper.GetCore();
            _dbContextHelper = new DbContextHelper(connectionString);

            var dbPrefix = Regex.Match(_connectionString, @"Database=(\d*)_").Groups[1].Value;
            var rabbitMqHost = core.GetSdkSetting(Settings.rabbitMqHost).GetAwaiter().GetResult();
            var rabbitMqUser = core.GetSdkSetting(Settings.rabbitMqUser).GetAwaiter().GetResult();
            var rabbitMqPassword = core.GetSdkSetting(Settings.rabbitMqPassword).GetAwaiter().GetResult();

            _container.Register(Component.For<Core>().Instance(core));
            _container.Register(Component.For<DbContextHelper>().Instance(_dbContextHelper));
            _container.Install(
                new RebusHandlerInstaller(),
                new RebusInstaller(dbPrefix, connectionString, maxParallelism, numberOfWorkers,
                                   rabbitMqUser, rabbitMqPassword, rabbitMqHost)
            );

            _bus = _container.Resolve<IBus>();
        }

        public IBus GetBus()
        {
            return _bus;
        }
        private TrashInspectionPnDbContext GetContext()
        {
            TrashInspectionPnContextFactory contextFactory = new TrashInspectionPnContextFactory();
            return contextFactory.CreateDbContext(new[] {_connectionString});

        }

        public WindsorContainer GetContainer()
        {
            return (WindsorContainer)_container;
        }
    }
}