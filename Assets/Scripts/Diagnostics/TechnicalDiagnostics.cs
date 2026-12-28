using System.Text;
using UnityEngine;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.Diagnostics
{
    public class TechnicalDiagnostics : MonoBehaviour
    {
        [SerializeField] private DrivetrainSimulator drivetrain;
        [SerializeField] private VehiclePartCondition[] parts;

        public void Configure(DrivetrainSimulator simulator, VehiclePartCondition[] vehicleParts)
        {
            drivetrain = simulator;
            parts = vehicleParts;
        }

        public string CreateReport()
        {
            var report = new StringBuilder();
            report.AppendLine("ТЕХНИЧЕСКИЙ ОТЧЁТ");
            report.AppendLine($"Дата: {System.DateTime.Now:dd.MM.yyyy HH:mm}");
            report.AppendLine();

            if (drivetrain == null)
            {
                report.AppendLine("Симулятор трансмиссии не подключён.");
                return report.ToString();
            }

            report.AppendLine(drivetrain.GetDrivetrainStatus());
            if (!drivetrain.EngineRunning)
                report.AppendLine("ДВИГАТЕЛЬ ВЫКЛЮЧЕН: проверьте топливо и запустите двигатель.");
            if (drivetrain.FuelPercent <= 10f)
                report.AppendLine("НИЗКИЙ УРОВЕНЬ ТОПЛИВА: требуется заправка.");
            if (!drivetrain.EngineRunning && drivetrain.FuelPercent > 10f)
                report.AppendLine("Если топлива достаточно, проверьте аккумулятор и электрическую систему.");
            if (drivetrain.EngineTemperature >= 110f)
                report.AppendLine("КРИТИЧЕСКАЯ ТЕМПЕРАТУРА: остановите двигатель и проверьте систему охлаждения.");
            else if (drivetrain.EngineTemperature >= 100f)
                report.AppendLine("Температура повышена: проверьте радиатор и систему охлаждения.");
            report.AppendLine();

            if (parts != null && parts.Length > 0)
            {
                report.AppendLine("СОСТОЯНИЕ УЗЛОВ:");
                foreach (VehiclePartCondition part in parts)
                {
                    if (part == null) continue;
                    report.AppendLine(part.GetStatus());
                    report.AppendLine("  АНАЛИЗ: " + part.GetBehaviorAnalysis());
                    if (!part.IsInstalled)
                    {
                        report.AppendLine("  ДЕЙСТВИЕ: установить исправный компонент; связанная система сейчас ограничена.");
                    }
                    else if (part.NeedsService)
                    {
                        report.AppendLine("  СИМПТОМЫ: " + part.GetFailureSymptoms());
                        report.AppendLine("  ДЕЙСТВИЕ: проверить узел и выполнить ремонт либо замену.");
                    }
                }
                report.AppendLine();
            }

            if (drivetrain.EngineWear >= 70f)
                report.AppendLine("ВНИМАНИЕ: сильный износ двигателя. Рекомендуется обслуживание.");
            else if (drivetrain.EngineWear >= 35f)
                report.AppendLine("Есть заметный износ двигателя. Следите за нагрузкой и температурой.");
            else
                report.AppendLine("Критического износа двигателя по текущим данным не обнаружено.");

            return report.ToString();
        }
    }
}