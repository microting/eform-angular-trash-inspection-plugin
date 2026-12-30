// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models
{
    public class 
        TrashInspectionBaseSettings
    {
        public string LogLevel { get; set; }
        
        public string LogLimit { get; set; }
        
        public string SdkConnectionString { get; set; }
        
        public string MaxParallelism { get; set; }
        
        public int NumberOfWorkers { get; set; }
        
        public string Token { get; set; }
        
        public string CallBackUrl { get; set; }
        
        public string CallBackCredentialDomain { get; set; }
        
        public string CallbackCredentialUserName { get; set; }
        
        public string CallbackCredentialPassword { get; set; }
        
        public string CallbackCredentialAuthType { get; set; }
        
        public int ExtendedInspectioneFormId { get; set; }

        public bool UtcAdjustment { get; set; }
    }

    public class TrashInspectionBaseToken
    {
        public string Token { get; set; }
    }
}