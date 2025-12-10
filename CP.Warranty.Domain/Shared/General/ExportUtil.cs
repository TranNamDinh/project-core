using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Domain.Shared.General
{
    public interface IExportUtil
    {
        Dictionary<string, string> TemplateFiles { get; }
    }
    public class ExportUtil : IExportUtil
    {
        public Dictionary<string, string> TemplateFiles { get; set; } = [];

    }

    public class TemplateInfo
    {
        public string Name { get; set; } = default!;

        public string PermissionName { get; set; } = default!;
    }
}
