// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace TrashInspection.Pn.Infrastructure.Models.Nav
{
    /// <summary>
    /// The outcome of a single WeighingFromMicroting2 call. Success requires a 2xx status, a
    /// non-null return_value and no soap:Fault - see the NAV resend design, decision D2.
    /// </summary>
    public class NavCallResult
    {
        public bool Success { get; set; }

        /// <summary>The NAV return_value, only set when <see cref="Success"/> is true.</summary>
        public string ReturnValue { get; set; }

        /// <summary>The failure description, only set when <see cref="Success"/> is false.</summary>
        public string Error { get; set; }
    }
}
