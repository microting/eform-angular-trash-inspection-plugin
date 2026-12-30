// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models.Fractions
{
    public class FractionModel
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        
        public int eFormId { get; set; }
        
        public string SelectedTemplateName { get; set; }
        
        public string Description { get; set; }
        
        public string ItemNumber { get; set; }
        
        public string LocationCode { get; set; }
    }
}