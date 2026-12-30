// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using TrashInspection.Pn.Infrastructure.Models;

namespace TrashInspection.Pn.Messages
{
    public class TrashInspectionDeleted
    {
        public TrashInspectionModel TrashInspectionModel { get; protected set; }
        
        public bool ShouldDelete { get; set; }
        
        public TrashInspectionDeleted(TrashInspectionModel trashInspectionModel, bool shouldDelete)
        {
            TrashInspectionModel = trashInspectionModel;
            ShouldDelete = shouldDelete;
        }
    }
}