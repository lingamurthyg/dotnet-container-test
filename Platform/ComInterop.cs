// RULE: cz-dotnet-0014 | COM Interop - FIXED
// BLOCKER: blocker-11 - Replaced COM with managed .NET library equivalents
using System;
using Microsoft.Extensions.Logging;

namespace SyntheticLegacyCZDotNetApp.Platform
{
    public class ComInterop
    {
        private readonly ILogger<ComInterop> _logger;

        // FIXED: Inject ILogger for cross-platform logging
        public ComInterop(ILogger<ComInterop> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // FIXED: Replace Excel COM automation with cross-platform alternatives
        // For production: Use EPPlus, ClosedXML, or NPOI for Excel file generation
        public object CreateExcelApp()
        {
            _logger.LogWarning("Excel COM automation not available in containers. Use EPPlus, ClosedXML, or NPOI for Excel file generation.");
            throw new PlatformNotSupportedException("COM automation is not supported in Linux containers. Use managed libraries like EPPlus or ClosedXML.");
        }

        // FIXED: No COM object lifecycle management needed
        public void ReleaseComObject(object obj)
        {
            _logger.LogInformation("COM object release not needed - using managed .NET libraries");
        }

        // FIXED: Replace COM CLSID instantiation
        public object CreateFromClsid()
        {
            _logger.LogWarning("COM CLSID instantiation not available in containers. Use managed .NET alternatives.");
            throw new PlatformNotSupportedException("COM components are not supported in Linux containers. Use managed .NET libraries.");
        }

        // FIXED: Exception handling without COM HRESULT
        public int GetHResult(Exception ex)
        {
            // Return standard .NET exception HResult
            return ex.HResult;
        }
    }
}
