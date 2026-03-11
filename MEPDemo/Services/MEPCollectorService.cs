using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Plumbing;

namespace MEPDemo.Services
{
    public class MEPCollectorService
    {
        private readonly Document _document;

        public MEPCollectorService(Document document)
        {
            _document = document;
        }

        public List<Element> CollectPipes()
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            return collector
                .OfCategory(BuiltInCategory.OST_PipeCurves)
                .WhereElementIsNotElementType()
                .ToList();
        }

        public List<Element> CollectPipeFittings()
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            return collector
                .OfCategory(BuiltInCategory.OST_PipeFitting)
                .WhereElementIsNotElementType()
                .ToList();
        }

        public List<Element> CollectAllMEPElements()
        {
            List<Element> allElements = new List<Element>();
            
            allElements.AddRange(CollectPipes());
            
            allElements.AddRange(CollectPipeFittings());
            
            return allElements;
        }
    }
}
