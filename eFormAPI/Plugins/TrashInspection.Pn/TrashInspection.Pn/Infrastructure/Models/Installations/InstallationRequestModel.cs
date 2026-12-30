// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class InstallationRequestModel
    {
        public string Sort { get; set; }
        
        public int PageIndex { get; set; }
        
        public string NameFilter { get; set; }
        
        public int Offset { get; set; }
        
        public bool IsSortDsc { get; set; }
        
        public int PageSize { get; set; }
    }
}
