using System;
using System.Linq;
using Autodesk.Revit.DB;

namespace MEPDemo.Services
{
    public class SheetService
    {
        private readonly Document _document;

        public SheetService(Document document)
        {
            _document = document;
        }

        private FamilySymbol GetFirstTitleBlock()
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            FamilySymbol titleBlock = collector
                .OfCategory(BuiltInCategory.OST_TitleBlocks)
                .WhereElementIsElementType()
                .Cast<FamilySymbol>()
                .FirstOrDefault();

            if (titleBlock == null)
            {
                throw new InvalidOperationException("Khong tim thay Title Block nao trong project");
            }

            return titleBlock;
        }

        public ViewSheet CreateSheet(string sheetName, string sheetNumber = null)
        {
            FamilySymbol titleBlock = GetFirstTitleBlock();

            if (string.IsNullOrEmpty(sheetNumber))
            {
                sheetNumber = GetUniqueSheetNumber("MEP-001");
            }

            ViewSheet sheet = ViewSheet.Create(_document, titleBlock.Id);
            
            sheet.Name = sheetName;
            sheet.SheetNumber = sheetNumber;

            return sheet;
        }

        public Viewport PlaceViewOnSheet(ViewSheet sheet, View view)
        {
            if (sheet == null)
            {
                throw new ArgumentNullException(nameof(sheet), "Sheet khong duoc null");
            }

            if (view == null)
            {
                throw new ArgumentNullException(nameof(view), "View khong duoc null");
            }

            if (Viewport.CanAddViewToSheet(_document, sheet.Id, view.Id))
            {
                BoundingBoxUV outline = sheet.Outline;
                XYZ center = new XYZ(
                    (outline.Min.U + outline.Max.U) / 2.0,
                    (outline.Min.V + outline.Max.V) / 2.0,
                    0
                );

                Viewport viewport = Viewport.Create(_document, sheet.Id, view.Id, center);
                
                return viewport;
            }
            else
            {
                throw new InvalidOperationException($"Khong the dat view '{view.Name}' len sheet '{sheet.Name}'");
            }
        }

        private string GetUniqueSheetNumber(string baseNumber)
        {
            string sheetNumber = baseNumber;
            int counter = 1;

            while (IsSheetNumberExists(sheetNumber))
            {
                sheetNumber = $"MEP-{counter:D3}";
                counter++;
            }

            return sheetNumber;
        }

        private bool IsSheetNumberExists(string sheetNumber)
        {
            FilteredElementCollector collector = new FilteredElementCollector(_document);
            return collector
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .Any(s => s.SheetNumber.Equals(sheetNumber, StringComparison.OrdinalIgnoreCase));
        }
    }
}
