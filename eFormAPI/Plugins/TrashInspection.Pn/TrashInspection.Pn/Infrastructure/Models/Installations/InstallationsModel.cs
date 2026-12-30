// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class InstallationsModel
    {
        public int Total { get; set; }
        
        public List<InstallationModel> InstallationList { get; set; }

        public InstallationsModel()
        {
            InstallationList = new List<InstallationModel>();
        }
    }
}
