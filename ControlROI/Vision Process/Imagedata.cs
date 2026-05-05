using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace ControlROI.Vision_Process
{
    public class Imagedata
    {
        public Mat RoiImage { get; set; }
        public double X { get; set; }
        public double Y { get; set; }

        public Imagedata(Mat roiimg, double x, double y)
        {
            RoiImage = roiimg;
            X = x;
            Y = y;
        }
    }
}
