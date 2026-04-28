using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HolonSFTP.Models
{
    public class FileItem
    {
        public string Name { get; set; }
        public string Fullpath { get; set; }
        public bool IsDirectory { get; set; }
    }
}
