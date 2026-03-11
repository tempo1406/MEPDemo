using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEPDemo.Views;
using MEPDemo.Models;
using MEPDemo.Services;

namespace MEPDemo.Commands
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class CreateMEPViewSheetCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                MEPOptionsWindow optionsWindow = new MEPOptionsWindow();
                bool? dialogResult = optionsWindow.ShowDialog();

                if (dialogResult != true)
                {
                    return Result.Cancelled;
                }

                MEPOptions options = optionsWindow.ViewModel.Options;

                View viewToOpen = null;

                using (Transaction trans = new Transaction(doc, "MEP Processing"))
                {
                    trans.Start();

                    try
                    {
                        MEPProcessorService processor = new MEPProcessorService(doc);
                        viewToOpen = processor.Process(options);

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.RollBack();
                        message = $"Loi khi xu ly: {ex.Message}";
                        TaskDialog.Show("Loi", message);
                        return Result.Failed;
                    }
                }

                if (viewToOpen != null)
                {
                    try
                    {
                        uidoc.ActiveView = viewToOpen;
                    }
                    catch
                    {
                    }
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = $"Loi: {ex.Message}\n{ex.StackTrace}";
                TaskDialog.Show("Loi", message);
                return Result.Failed;
            }
        }
    }
}
