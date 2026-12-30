// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class ProducersModel
    {
        public int Total { get; set; }
        
        public List<ProducerModel> ProducerList { get; set; }

        public ProducersModel()
        {
            ProducerList = new List<ProducerModel>();
        }
    }
}