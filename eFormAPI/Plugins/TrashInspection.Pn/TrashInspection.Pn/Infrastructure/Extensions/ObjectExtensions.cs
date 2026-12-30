// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Collections.Generic;
using System.Linq;

namespace TrashInspection.Pn.Infrastructure.Extensions
{
    public static class ObjectExtensions
    {
        public static object GetPropValue(this object src, string propName)
        {
            return src.GetType().GetProperty(propName)?.GetValue(src, null);
        }
        public static List<string> GetPropList(this object src)
        {
            return src.GetType().GetProperties().Select(x => x.Name).ToList();
        }
    }
}
