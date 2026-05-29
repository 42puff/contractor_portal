using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractorDesktopApp.Models
{
    public class ApiResponse
    {
        public string status { get; set; }

        public string message { get; set; }

        public int contractor_id { get; set; }

        public List<GeneratedFile> generated_files { get; set; }

        public List<UploadResult> uploads { get; set; }
    }

    public class GeneratedFile
    {
        public string server { get; set; }

        public string filename { get; set; }
    }

    public class UploadResult
    {
        public string server { get; set; }

        public string filename { get; set; }

        public string status { get; set; }

        public string path { get; set; }

        public string message { get; set; }
    }
}