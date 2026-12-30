// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models.Nav
{
    /// <summary>
    /// The subset of TrashInspectionBaseSettings needed to post a weighing to the NAV endpoint.
    /// </summary>
    public class NavCallbackSettings
    {
        public string CallBackUrl { get; set; }

        public string CallBackCredentialDomain { get; set; }

        public string CallbackCredentialUserName { get; set; }

        public string CallbackCredentialPassword { get; set; }

        public string CallbackCredentialAuthType { get; set; }
    }
}
