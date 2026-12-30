// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using TrashInspection.Pn.Infrastructure.Models;

namespace TrashInspection.Pn.Messages
{
    public class TrashInspectionReceived
    {
        public TrashInspectionModel TrashInspectionModel { get; protected set; }
        public int FractionId { get; protected set; }
        public int SegmentId { get; protected set; }
        public int InstallationId { get; protected set; }

        public TrashInspectionReceived(TrashInspectionModel trashInspectionModel, int fractionId, int segmentId, int installationId)
        {

            TrashInspectionModel = trashInspectionModel;
            FractionId = fractionId;
            SegmentId = segmentId;
            InstallationId = installationId;
        }
    }
}