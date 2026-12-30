// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using TrashInspection.Pn.Infrastructure.Models;

namespace TrashInspection.Pn.Messages
{
    public class TrashInspectionCaseCreated
    {
        public int TemplateId { get; protected set; }
        public int TrashInspectionCaseId { get; protected set; }
        public TrashInspectionModel TrashInspectionModel { get; protected set; }
        public int FractionId  { get; protected set; }
        public int SegmentId  { get; protected set; }

        public TrashInspectionCaseCreated(int templateId, int trashInspectionCaseId,
            TrashInspectionModel trashInspectionModel, int segmentId, int fractionId)
        {
            TemplateId = templateId;
            TrashInspectionCaseId = trashInspectionCaseId;
            TrashInspectionModel = trashInspectionModel;
            SegmentId = segmentId;
            FractionId = fractionId;
        }
    }
}