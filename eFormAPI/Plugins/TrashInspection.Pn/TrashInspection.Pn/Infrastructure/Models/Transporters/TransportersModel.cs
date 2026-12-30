// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class TransportersModel
    {
        public int Total { get; set; }
        
        public List<TransporterModel> TransporterList { get; set; }

        public TransportersModel()
        {
            TransporterList = new List<TransporterModel>();
        }
    }
}