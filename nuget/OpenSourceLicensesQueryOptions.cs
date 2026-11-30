using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.OpenSourceLicenses
{
    /// <summary>
    /// Query options for the Open Source Licenses API
    /// </summary>
    public class OpenSourceLicensesQueryOptions
    {
        /// <summary>
        /// The name of the open source license to get information about. Accepts SPDX ids, full titles and common written forms (Apache 2.0, GPLv3, The MIT License), plus SPDX expressions like MIT OR Apache-2.0
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
