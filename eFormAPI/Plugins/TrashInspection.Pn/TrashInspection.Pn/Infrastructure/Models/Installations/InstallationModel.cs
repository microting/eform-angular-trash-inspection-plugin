// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microting.eForm.Dto;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class InstallationModel
    {
        public int Id { get; set; }
        
        public DateTime? CreatedAt { get; set; }
        
        public DateTime? Updated_at { get; set; }
        
        [StringLength(255)]
        public string Workflow_state { get; set; }
        
        public int Version { get; set; }
        
        public int CreatedByUserId { get; set; }
        
        public int UpdatedByUserId { get; set; }
        
        public string Name { get; set; }
        
        public List<SiteNameDto> DeployedSites { get; set; }
        
        public List<DeployCheckbox> DeployCheckboxes { get; set; }        
    }
}
