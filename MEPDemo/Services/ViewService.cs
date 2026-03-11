using System;
using System.Linq;
using Autodesk.Revit.DB;

namespace MEPDemo.Services
{
    public class ViewService
    {
        private readonly Document _document;

        public ViewService(Document document)
        {
            _document = document;
        }

        private ViewFamilyType GetView3DType()
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            ViewFamilyType viewFamilyType = collector
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.ThreeDimensional);

            if (viewFamilyType == null)
            {
                throw new InvalidOperationException("Khong tim thay ViewFamilyType cho 3D View");
            }

            return viewFamilyType;
        }

        public View3D CreateIsometricViewWithSectionBox(BoundingBoxXYZ boundingBox, string viewName = "MEP 3D View")
        {
            ViewFamilyType viewFamilyType = GetView3DType();

            View3D view3D = View3D.CreateIsometric(_document, viewFamilyType.Id);
            
            view3D.Name = GetUniqueViewName(viewName);

            view3D.IsSectionBoxActive = true;

            view3D.SetSectionBox(boundingBox);

            view3D.CropBoxActive = false;
            view3D.CropBoxVisible = false;

            return view3D;
        }

        private string GetUniqueViewName(string baseName)
        {
            string viewName = baseName;
            int counter = 1;

            while (IsViewNameExists(viewName))
            {
                viewName = $"{baseName} {counter}";
                counter++;
            }

            return viewName;
        }

        private bool IsViewNameExists(string viewName)
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            return collector
                .OfClass(typeof(View))
                .Cast<View>()
                .Any(v => v.Name.Equals(viewName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
