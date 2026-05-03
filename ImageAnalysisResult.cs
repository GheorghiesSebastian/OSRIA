using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OSRIA
{
    public class ImageAnalysisResult
    {
        public string? Caption { get; set; }
        public List<string> Tags { get; set; } = new List<string>();

        public class FaceInfo
        {
            public int? Age { get; set; }           
            public string? Gender { get; set; }    
            public Rectangle? BoundingBox { get; set; } 
        }

        public List<FaceInfo> Faces { get; set; } = new List<FaceInfo>();
    }

}
