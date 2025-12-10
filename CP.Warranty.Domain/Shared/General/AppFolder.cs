using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Domain.Shared.General
{
    public interface IAppFolders
    {
        string TempFileDownloadFolder { get; }
        string GiftImageFolder { get; }

        string SampleProfileImagesFolder { get; }

        string WebLogsFolder { get; set; }
        string WebRootPath { get; }
        string EnviromentWebRoot { get; }
        string ImageRootFolder { get; }
        string ImportFolderName { get; }
        string TemplateFolderName { get; }
        string ImageCMSFolderName { get; }
        string ImageRootBaseFolderName { get; }
        string ImageSocialImageFolderName { get; set; }
        string ImageGameSettingFolderName { get; set; }
        string ImageGiftCampaignFolderName { get; set; }
        string ImageQRImageFolderName { get; set; }
        string GetPathTemplate(string fileName);
        string GetPathTempFileDownload(string fileName);
    }

    public class AppFolders : IAppFolders
    {
        public string TempFileDownloadFolder { get; set; } = "";

        public string SampleProfileImagesFolder { get; set; }

        public string WebLogsFolder { get; set; }

        public string GiftImageFolder { get; set; }

        public string WebRootPath { get; set; }
        public string EnviromentWebRoot { get; set; }
        public string ImageRootFolder { get; set; }
        public string ImageRootBaseFolderName { get; set; }
        public string ImageCMSFolderName { get; set; }
        public string ImportFolderName { get; set; }
        public string ImageSocialImageFolderName { get; set; }
        public string ImageGameSettingFolderName { get; set; }
        public string ImageGiftCampaignFolderName { get; set; }
        public string ImageQRImageFolderName { get; set; }
        public string TemplateFolderName { get; set; } = "Templates";

        public string GetPathTempFileDownload(string fileName)
        {
            return Path.Combine(TempFileDownloadFolder, fileName);
        }

        public string GetPathTemplate(string fileName)
        {
            return Path.Combine(EnviromentWebRoot, TemplateFolderName, fileName);
        }

    }
}
