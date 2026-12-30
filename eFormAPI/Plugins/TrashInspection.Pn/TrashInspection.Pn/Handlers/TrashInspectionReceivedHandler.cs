// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using eFormCore;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eFormTrashInspectionBase.Infrastructure.Data;
using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using TrashInspection.Pn.Infrastructure.Helpers;
using TrashInspection.Pn.Infrastructure.Models;
using TrashInspection.Pn.Messages;

namespace TrashInspection.Pn.Handlers
{
    public class TrashInspectionReceivedHandler
    {
        private readonly Core _core;
        private readonly TrashInspectionPnDbContext _dbContext;
        private readonly TrashInspectionCaseCreatedHandler _trashInspectionCaseCreatedHandler;

        public TrashInspectionReceivedHandler(Core core, DbContextHelper dbContextHelper,
            TrashInspectionCaseCreatedHandler trashInspectionCaseCreatedHandler)
        {
            _core = core;
            _dbContext = dbContextHelper.GetDbContext();
            _trashInspectionCaseCreatedHandler = trashInspectionCaseCreatedHandler;
        }

        #pragma warning disable 1998
        public async Task Handle(TrashInspectionReceived message)
        {

            LogEvent($"TrashInspectionReceivedHandler.Handle: called for message.TrashInspectionModel.WeighingNumber {message.TrashInspectionModel.WeighingNumber}");
            TrashInspectionModel createModel = message.TrashInspectionModel;
            //int fraction = message.FractionId;
            Fraction fraction = await _dbContext.Fractions.SingleOrDefaultAsync(x => x.Id == message.FractionId);
            //int segment = message.SegmentId;
            Segment segment = await _dbContext.Segments.SingleOrDefaultAsync(x => x.Id == message.SegmentId);
            //int installation = message.InstallationId;
            Installation installation =
                await _dbContext.Installations.SingleOrDefaultAsync(x => x.Id == message.InstallationId);

            int eFormId = fraction.eFormId;

            if (createModel.ExtendedInspection)
            {
                var result = await _dbContext.PluginConfigurationValues.SingleOrDefaultAsync(x => x.Name == "TrashInspectionBaseSettings:ExtendedInspectioneFormId");
                eFormId = int.Parse(result.Value);
            }

            List<InstallationSite> installationSites = _dbContext.InstallationSites.Where(x => x.InstallationId == installation.Id && x.WorkflowState != Constants.WorkflowStates.Removed).ToList();
            CultureInfo cultureInfo = new CultureInfo("de-DE");
            await using MicrotingDbContext microtingDbContext = _core.DbContextHelper.GetDbContext();
//            List<Task> tasks = new List<Task>();
            foreach (InstallationSite installationSite in installationSites)
            {
                Site site = await microtingDbContext.Sites.SingleAsync(x => x.MicrotingUid == installationSite.SDKSiteId);
                Language language = await microtingDbContext.Languages.SingleAsync(x => x.Id == site.LanguageId);
                var mainElement = _core.ReadeForm(eFormId, language);
                if (mainElement == null)
                {
                    return;
                }
                TrashInspectionCase trashInspectionCase = new TrashInspectionCase
                {
                    SegmentId = segment.Id,
                    Status = 0,
                    TrashInspectionId = createModel.Id,
                    SdkSiteId = installationSite.SDKSiteId,
                };

                await trashInspectionCase.Create(_dbContext);
                LogEvent("TrashInspectionReceivedHandler: trashInspectionCase created dispatching TrashInspectionCaseCreated");

                LogEvent($"TrashInspectionReceivedHandler: Segment: {segment.Name}, InstallationName: {installation.Name}, TrashFraction: {fraction.Name} ");

                if (eFormId != 0)
                {
                    await _trashInspectionCaseCreatedHandler.Handle(new TrashInspectionCaseCreated(eFormId, trashInspectionCase.Id, createModel, segment.Id,
                        fraction.Id));
                }
//                tasks.Add(sendLocal);
                LogEvent("TrashInspectionReceivedHandler: trashInspectionCase created TrashInspectionCaseCreated dispatched");
            }

//            await Task.WhenAll(tasks);

            var trashInspection = await _dbContext.TrashInspections.SingleAsync(x => x.Id == createModel.Id);

            if (trashInspection.Status < 33)
            {
                trashInspection.Status = 33;
                await trashInspection.Update(_dbContext);
            }
        }

        private void LogEvent(string appendText)
        {
            try
            {
                var oldColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("[DBG] " + appendText);
                Console.ForegroundColor = oldColor;
            }
            catch
            {
            }
        }

        private void LogException(string appendText)
        {
            try
            {
                var oldColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[ERR] " + appendText);
                Console.ForegroundColor = oldColor;
            }
            catch
            {

            }
        }
    }
}