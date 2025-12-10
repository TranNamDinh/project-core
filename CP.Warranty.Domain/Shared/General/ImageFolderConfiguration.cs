using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Domain.Shared.General
{
    public interface IImageFolderConfiguration
    {
        string FolderName { get; }
        string FolderFullPath { get; }
        string VoucherDefaultImageName { get; }
    }

    public class ImageFolderConfiguration : IImageFolderConfiguration
    {
        public string FolderName { get; set; }

        public string FolderFullPath { get; set; }

        public string VoucherDefaultImageName { get; set; }
    }
}
