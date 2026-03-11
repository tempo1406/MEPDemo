using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace MEPDemo.Services
{
    public class GraphicOverrideService
    {
        private readonly StatisticsService _statisticsService;

        public GraphicOverrideService()
        {
            _statisticsService = new StatisticsService();
        }

        public void ApplyColorBySystemType(View3D view, List<Element> elements)
        {
            if (view == null || elements == null || elements.Count == 0)
                return;

            int successCount = 0;
            int failCount = 0;

            foreach (Element element in elements)
            {
                try
                {
                    string systemName = _statisticsService.GetSystemTypeName(element);
                    Color color = GetColorForSystemType(systemName);

                    OverrideGraphicSettings overrideSettings = new OverrideGraphicSettings();
                    
                    overrideSettings.SetProjectionLineColor(color);
                    overrideSettings.SetProjectionLineWeight(5);
                    
                    overrideSettings.SetSurfaceForegroundPatternColor(color);
                    overrideSettings.SetSurfaceBackgroundPatternColor(color);
                    
                    overrideSettings.SetCutLineColor(color);
                    overrideSettings.SetCutLineWeight(5);
                    overrideSettings.SetCutForegroundPatternColor(color);
                    overrideSettings.SetCutBackgroundPatternColor(color);

                    view.SetElementOverrides(element.Id, overrideSettings);
                    successCount++;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Khong the set override cho element {element.Id}: {ex.Message}");
                    failCount++;
                    continue;
                }
            }

            System.Diagnostics.Debug.WriteLine($"Colorize completed: {successCount} thanh cong, {failCount} that bai");
        }


        private Color GetColorForSystemType(string systemName)
        {
            if (string.IsNullOrEmpty(systemName))
                return new Color(150, 150, 150);

            string lowerName = systemName.ToLower();

            // Fire Protection - RED (Do)
            if (lowerName.Contains("fire") || 
                lowerName.Contains("sprinkler") ||
                lowerName.Contains("standpipe"))
                return new Color(255, 0, 0);

            // Domestic Cold Water - BLUE (Xanh duong)
            if (lowerName.Contains("cold") ||
                lowerName.Contains("domestic") ||
                lowerName.Contains("potable") ||
                lowerName.Contains("drinking"))
                return new Color(0, 100, 255);

            // Hot Water - ORANGE (Cam)
            if (lowerName.Contains("hot") || 
                lowerName.Contains("heating") ||
                lowerName.Contains("dhw"))
                return new Color(255, 140, 0);

            // Sanitary/Waste - GREEN (Xanh la)
            if (lowerName.Contains("sanitary") || 
                lowerName.Contains("waste") ||
                lowerName.Contains("drain") ||
                lowerName.Contains("soil") ||
                lowerName.Contains("sewer"))
                return new Color(0, 180, 0);

            // Vent - YELLOW (Vang)
            if (lowerName.Contains("vent"))
                return new Color(255, 220, 0);

            // Storm - CYAN (Xanh lam)
            if (lowerName.Contains("storm") || 
                lowerName.Contains("rain"))
                return new Color(0, 180, 180);

            // Gas - MAGENTA (Tim)
            if (lowerName.Contains("gas") || 
                lowerName.Contains("fuel"))
                return new Color(200, 0, 200);

            // Chilled Water - LIGHT BLUE (Xanh nhat)
            if (lowerName.Contains("chill") || 
                lowerName.Contains("cooling"))
                return new Color(100, 200, 255);

            // Unassigned - GRAY (Xam)
            if (lowerName.Contains("unassigned") || 
                lowerName.Contains("undefined") ||
                lowerName.Contains("unknown"))
                return new Color(180, 180, 180);

            // Default - DARK GRAY (Xam dam)
            return new Color(120, 120, 120);
        }
        public void ClearAllOverrides(View3D view, List<Element> elements)
        {
            if (view == null || elements == null)
                return;

            foreach (Element element in elements)
            {
                try
                {
                    view.SetElementOverrides(element.Id, new OverrideGraphicSettings());
                }
                catch
                {
                    continue;
                }
            }
        }
    }
}
