using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MEPDemo.Models;
using MEPDemo.Views;

namespace MEPDemo.Services
{
    public class MEPProcessorService
    {
        private readonly Document _document;
        private readonly MEPCollectorService _collectorService;
        private readonly BoundingBoxService _bboxService;
        private readonly ViewService _viewService;
        private readonly SheetService _sheetService;
        private readonly StatisticsService _statsService;
        private readonly GraphicOverrideService _graphicService;

        public MEPProcessorService(Document document)
        {
            _document = document;
            _collectorService = new MEPCollectorService(document);
            _bboxService = new BoundingBoxService();
            _viewService = new ViewService(document);
            _sheetService = new SheetService(document);
            _statsService = new StatisticsService();
            _graphicService = new GraphicOverrideService();
        }

        public View Process(MEPOptions options)
        {
            List<Element> pipes = _collectorService.CollectPipes();
            List<Element> fittings = _collectorService.CollectPipeFittings();
            List<Element> allElements = new List<Element>();
            allElements.AddRange(pipes);
            allElements.AddRange(fittings);

            if (allElements.Count == 0)
            {
                TaskDialog.Show("Thong bao", "Khong tim thay Pipe hoac Fitting nao trong model!");
                return null;
            }

            MEPStatistics stats = null;

            if (options.GenerateStatistics)
            {
                stats = _statsService.CalculateStatistics(pipes, fittings);
                
                StatisticsWindow statsWindow = new StatisticsWindow(stats);
                statsWindow.ShowDialog();
            }

            if (options.CreateViewPerSystemType)
            {
                CreateViewsPerSystemType(pipes, fittings, options);
                return null;
            }
            else if (options.Create3DView)
            {
                return CreateSingleView(allElements, options);
            }

            return null;
        }


        private View CreateSingleView(List<Element> allElements, MEPOptions options)
        {
            BoundingBoxXYZ totalBBox = _bboxService.CalculateTotalBoundingBox(allElements);

            View3D view3D = _viewService.CreateIsometricViewWithSectionBox(totalBBox, "MEP 3D View");

            if (options.ColorizeBySystemType)
            {
                _graphicService.ApplyColorBySystemType(view3D, allElements);
            }

            View viewToReturn = view3D;

            if (options.CreateSheet)
            {
                ViewSheet sheet = _sheetService.CreateSheet("MEP DEMO SHEET");
                _sheetService.PlaceViewOnSheet(sheet, view3D);
                viewToReturn = sheet;
            }

            TaskDialog.Show("Thanh cong", $"Da tao view: {view3D.Name}");
            
            return viewToReturn;
        }

        private void CreateViewsPerSystemType(List<Element> pipes, List<Element> fittings, MEPOptions options)
        {
            var systemGroups = pipes
                .GroupBy(p => _statsService.GetSystemTypeName(p))
                .Where(g => !string.IsNullOrEmpty(g.Key))
                .ToList();

            if (systemGroups.Count == 0)
            {
                TaskDialog.Show("Thong bao", "Khong co system nao duoc gan cho cac pipe!");
                return;
            }

            int viewCount = 0;
            int sheetCount = 0;

            foreach (var systemGroup in systemGroups)
            {
                try
                {
                    string systemName = systemGroup.Key;
                    List<Element> systemPipes = systemGroup.ToList();

                    List<Element> systemFittings = fittings
                        .Where(f => _statsService.GetSystemTypeName(f) == systemName)
                        .ToList();

                    List<Element> systemElements = new List<Element>();
                    systemElements.AddRange(systemPipes);
                    systemElements.AddRange(systemFittings);

                    if (systemElements.Count == 0)
                        continue;

                    BoundingBoxXYZ bbox = _bboxService.CalculateTotalBoundingBox(systemElements);

                    string viewName = $"MEP - {systemName}";
                    View3D view3D = _viewService.CreateIsometricViewWithSectionBox(bbox, viewName);
                    viewCount++;

                    if (options.ColorizeBySystemType)
                    {
                        _graphicService.ApplyColorBySystemType(view3D, systemElements);
                    }

                    if (options.CreateSheet)
                    {
                        string sheetName = $"MEP - {systemName}";
                        ViewSheet sheet = _sheetService.CreateSheet(sheetName);
                        _sheetService.PlaceViewOnSheet(sheet, view3D);
                        sheetCount++;
                    }
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Loi", $"Loi khi xu ly system: {ex.Message}");
                    continue;
                }
            }

            string message = $"Da tao thanh cong:\n";
            message += $"- {viewCount} View(s)\n";
            if (options.CreateSheet)
            {
                message += $"- {sheetCount} Sheet(s)";
            }

            TaskDialog.Show("Hoan thanh", message);
        }
    }
}
