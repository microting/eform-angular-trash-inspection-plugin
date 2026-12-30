// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class ProducerModel
    {
        public int Id { get; set; }
        
        public DateTime? CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
        
        [StringLength(255)]
        public string WorkflowState { get; set; }
        
        public int CreatedByUserId { get; set; }
        
        public int UpdatedByUserId { get; set; }
        
        public int Version { get; set; }


        public string Name { get; set; }

        public string Description { get; set; }

        public string ForeignId { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string ZipCode { get; set; }

        public string Phone { get; set; }

        public string ContactPerson { get; set; }                
    }
}