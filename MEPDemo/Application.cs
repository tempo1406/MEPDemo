using System;
using System.Reflection;
using Autodesk.Revit.UI;

namespace MEPDemo
{

    public class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string tabName = "MEP Demo";
                application.CreateRibbonTab(tabName);

                RibbonPanel panel = application.CreateRibbonPanel(tabName, "MEP Tools");

                string assemblyPath = Assembly.GetExecutingAssembly().Location;
                
                PushButtonData buttonData = new PushButtonData(
                    "CreateMEPViewSheet",
                    "Tao MEP\n3D View",
                    assemblyPath,
                    "MEPDemo.Commands.CreateMEPViewSheetCommand"
                );

                buttonData.ToolTip = "Tu dong tao 3D View + Section Box + Sheet cho he thong MEP";
                buttonData.LongDescription = 
                    "Tinh nang nay se:\n" +
                    "1. Thu thap tat ca Pipe va Pipe Fitting\n" +
                    "2. Tinh BoundingBox tong\n" +
                    "3. Tao 3D Isometric View voi Section Box\n" +
                    "4. Tao Sheet moi\n" +
                    "5. Dat View vao Sheet\n" +
                    "6. To mau theo System Type\n" +
                    "7. Hien thi thong ke";

                PushButton button = panel.AddItem(buttonData) as PushButton;

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Loi khoi dong", $"Loi khi khoi dong Add-in: {ex.Message}");
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
