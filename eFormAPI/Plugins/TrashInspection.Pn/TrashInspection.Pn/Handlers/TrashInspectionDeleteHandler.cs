// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eFormCore;
using Microsoft.EntityFrameworkCore;
using Microting.eFormTrashInspectionBase.Infrastructure.Data;
using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using TrashInspection.Pn.Infrastructure.Helpers;
using TrashInspection.Pn.Infrastructure.Models;
using TrashInspection.Pn.Messages;

namespace TrashInspection.Pn.Handlers
{
    public class TrashInspectionDeleteHandler
    {
        private readonly Core _core;
        private readonly TrashInspectionPnDbContext _dbContext;

        public TrashInspectionDeleteHandler(Core core, DbContextHelper dbContextHelper)
        {
            _core = core;
            _dbContext = dbContextHelper.GetDbContext();
        }

        #pragma warning disable 1998
        public async Task Handle(TrashInspectionDeleted message)
        {
            try
            {
                TrashInspectionModel createModel = message.TrashInspectionModel;

                List<TrashInspectionCase> trashInspectionCases = _dbContext.TrashInspectionCases
                    .Where(x => x.TrashInspectionId == createModel.Id).ToList();

                foreach (TrashInspectionCase trashInspectionCase in trashInspectionCases)
                {
                    bool result = await _core.CaseDelete(int.Parse(trashInspectionCase.SdkCaseId));
                    if (result)
                    {
                        await trashInspectionCase.Delete(_dbContext);
                    }

                }

                Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities.TrashInspection trashInspection = await
                    _dbContext.TrashInspections.SingleAsync(x => x.Id == createModel.Id);

                trashInspection.InspectionDone = true;
                await trashInspection.Update(_dbContext);

                if (message.ShouldDelete)
                {
                    await trashInspection.Delete(_dbContext);
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}