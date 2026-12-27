using System.Text;
using UnityEngine;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.Diagnostics
{
    public class TechnicalDiagnostics : MonoBehaviour
    {
        [SerializeField] private DrivetrainSimulator drivetrain;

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
            report.AppendLine();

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