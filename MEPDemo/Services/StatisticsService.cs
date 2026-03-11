using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Plumbing;
using MEPDemo.Models;

namespace MEPDemo.Services
{
    public class StatisticsService
    {
        private const double FEET_TO_METERS = 0.3048;

        public MEPStatistics CalculateStatistics(List<Element> pipes, List<Element> fittings)
        {
            MEPStatistics stats = new MEPStatistics
            {
                TotalPipes = pipes.Count,
                TotalFittings = fittings.Count
            };

            double totalLengthFeet = 0;
            foreach (Element pipe in pipes)
            {
                Parameter lengthParam = pipe.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
                if (lengthParam != null && lengthParam.HasValue)
                {
                    totalLengthFeet += lengthParam.AsDouble();
                }
            }
            stats.TotalPipeLengthMeters = totalLengthFeet * FEET_TO_METERS;

            stats.SystemStatistics = CalculateSystemStatistics(pipes, fittings);

            return stats;
        }

        private List<SystemTypeStatistics> CalculateSystemStatistics(List<Element> pipes, List<Element> fittings)
        {
            Dictionary<string, SystemTypeStatistics> systemDict = new Dictionary<string, SystemTypeStatistics>();

            // Thong ke pipes
            foreach (Element pipe in pipes)
            {
                string systemName = GetSystemTypeName(pipe);
                
                if (!systemDict.ContainsKey(systemName))
                {
                    systemDict[systemName] = new SystemTypeStatistics { SystemName = systemName };
                }

                systemDict[systemName].PipeCount++;

                // Tinh chieu dai
                Parameter lengthParam = pipe.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
                if (lengthParam != null && lengthParam.HasValue)
                {
                    systemDict[systemName].TotalLengthMeters += lengthParam.AsDouble() * FEET_TO_METERS;
                }
            }

            // Thong ke fittings
            foreach (Element fitting in fittings)
            {
                string systemName = GetSystemTypeName(fitting);

                if (!systemDict.ContainsKey(systemName))
                {
                    systemDict[systemName] = new SystemTypeStatistics { SystemName = systemName };
                }

                systemDict[systemName].FittingCount++;
            }

            return systemDict.Values.OrderBy(s => s.SystemName).ToList();
        }

        public string GetSystemTypeName(Element element)
        {
            try
            {
                Parameter systemNameParam = element.get_Parameter(BuiltInParameter.RBS_SYSTEM_NAME_PARAM);
                if (systemNameParam != null && systemNameParam.HasValue)
                {
                    string sysName = systemNameParam.AsString();
                    if (!string.IsNullOrEmpty(sysName))
                        return sysName;
                }

                Parameter systemTypeParam = element.get_Parameter(BuiltInParameter.RBS_PIPING_SYSTEM_TYPE_PARAM);
                if (systemTypeParam != null && systemTypeParam.HasValue)
                {
                    ElementId typeId = systemTypeParam.AsElementId();
                    if (typeId != null && typeId != ElementId.InvalidElementId)
                    {
                        Element systemType = element.Document.GetElement(typeId);
                        if (systemType != null)
                            return systemType.Name;
                    }
                }

                // Fallback: lay tu MEPSystem
                if (element is Pipe pipe)
                {
                    MEPSystem mepSystem = pipe.MEPSystem;
                    if (mepSystem != null)
                        return mepSystem.Name;
                }
                else if (element is FamilyInstance fi)
                {
                    MEPSystem mepSystem = fi.MEPModel?.ConnectorManager?.Connectors
                        .Cast<Connector>()
                        .FirstOrDefault()?.MEPSystem;
                    if (mepSystem != null)
                        return mepSystem.Name;
                }
            }
            catch
            {
            }

            return "Unassigned";
        }

        public string FormatStatistics(MEPStatistics stats)
        {
            string result = "=== THONG KE MEP ===\n\n";
            result += $"Tong so Pipe: {stats.TotalPipes}\n";
            result += $"Tong so Fitting: {stats.TotalFittings}\n";
            result += $"Tong chieu dai Pipe: {stats.TotalPipeLengthMeters:F2} m\n\n";

            if (stats.SystemStatistics.Count > 0)
            {
                result += "=== THONG KE THEO SYSTEM ===\n\n";
                foreach (var sys in stats.SystemStatistics)
                {
                    result += $"System: {sys.SystemName}\n";
                    result += $"  - Pipes: {sys.PipeCount}\n";
                    result += $"  - Fittings: {sys.FittingCount}\n";
                    result += $"  - Chieu dai: {sys.TotalLengthMeters:F2} m\n\n";
                }
            }

            return result;
        }
    }
}
