using System;
using System.Collections.Generic;
using System.Text;

namespace EDI837.Common.Settings;

public interface IEdiFabricSettings
{
    string? LicenseKey { get; }

    int CacheRefreshRateInMinutes { get; }
}
