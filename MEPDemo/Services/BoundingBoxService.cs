using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace MEPDemo.Services
{
    public class BoundingBoxService
    {
        public BoundingBoxXYZ CalculateTotalBoundingBox(List<Element> elements)
        {
            if (elements == null || elements.Count == 0)
            {
                throw new InvalidOperationException("Khong co phan tu MEP nao trong model");
            }

            XYZ minPoint = null;
            XYZ maxPoint = null;

            foreach (Element element in elements)
            {
                BoundingBoxXYZ bbox = element.get_BoundingBox(null);
                
                if (bbox == null)
                    continue;

                if (minPoint == null)
                {
                    minPoint = new XYZ(bbox.Min.X, bbox.Min.Y, bbox.Min.Z);
                    maxPoint = new XYZ(bbox.Max.X, bbox.Max.Y, bbox.Max.Z);
                    continue;
                }

                minPoint = new XYZ(
                    Math.Min(minPoint.X, bbox.Min.X),
                    Math.Min(minPoint.Y, bbox.Min.Y),
                    Math.Min(minPoint.Z, bbox.Min.Z)
                );

                maxPoint = new XYZ(
                    Math.Max(maxPoint.X, bbox.Max.X),
                    Math.Max(maxPoint.Y, bbox.Max.Y),
                    Math.Max(maxPoint.Z, bbox.Max.Z)
                );
            }

            if (minPoint == null || maxPoint == null)
            {
                throw new InvalidOperationException("Khong the tinh BoundingBox tu cac phan tu MEP");
            }

            double padding = 5.0;
            minPoint = new XYZ(minPoint.X - padding, minPoint.Y - padding, minPoint.Z - padding);
            maxPoint = new XYZ(maxPoint.X + padding, maxPoint.Y + padding, maxPoint.Z + padding);

            BoundingBoxXYZ totalBBox = new BoundingBoxXYZ
            {
                Min = minPoint,
                Max = maxPoint
            };

            return totalBBox;
        }
    }
}
