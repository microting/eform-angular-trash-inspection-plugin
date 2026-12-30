// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.ComponentModel.DataAnnotations;

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class SegmentModel
    {
        public int Id { get; set; }
        
        public DateTime? CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
        
        [StringLength(255)] 
        public string WorkflowState { get; set; }
        
        public int Version { get; set; }
        
        public int CreatedByUserId { get; set; }
        
        public int UpdatedByUserId { get; set; }
        
        public string Name { get; set; }
        
        public string Description { get; set; }
        
        public int SdkFolderId { get; set; }

    }
}