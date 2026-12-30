// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models
{
    using Microting.eFormApi.BasePn.Infrastructure.Models.Common;

    public class TrashInspectionRequestModel : PaginationModel
    {
        public string Sort { get; set; }
        
        public bool IsSortDsc { get; set; }

        public string NameFilter { get; set; }

        /// <summary>
        /// NAV delivery state to filter on: notSent, failed, unconfirmed, sent. Null or "all"
        /// applies no filter.
        /// </summary>
        public string NavStatusFilter { get; set; }
    }
}
