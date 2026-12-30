// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Newtonsoft.Json.Linq;

namespace TrashInspection.Pn.Infrastructure.Helpers
{
    using Models.Fractions;

    public static class FractionsHelper
    {
        public static FractionModel ComposeValues(FractionModel fraction, JToken headers, JToken fractionObj)
        {
            if (int.TryParse(headers[0]?["headerValue"]?.ToString(), out var locationId))
            {
                fraction.ItemNumber = fractionObj[locationId]?.ToString(); // Number
            }
            if (int.TryParse(headers[1]?["headerValue"]?.ToString(), out locationId))
            {
                fraction.Name = fractionObj[locationId]?.ToString(); //Name
            }
            if (int.TryParse(headers[2]?["headerValue"]?.ToString(), out locationId))
            {
                fraction.LocationCode = fractionObj[locationId]?.ToString(); //Location Code
            }
            if (int.TryParse(headers[3]?["headerValue"]?.ToString(), out locationId))
            {
                fraction.eFormId = (int)fractionObj[locationId]; //eFormId
            }
            //if (int.TryParse(headers[4]["headerValue"].ToString(), out locationId))
            //{
            //    fraction.Statutoryeform = fractionObj[locationId].ToString(); //CustomerNumber
            //}
            if (int.TryParse(headers[5]?["headerValue"]?.ToString(), out locationId))
            {
                fraction.Description = fractionObj[locationId]?.ToString();
            }
            return fraction;
        }
    }
}