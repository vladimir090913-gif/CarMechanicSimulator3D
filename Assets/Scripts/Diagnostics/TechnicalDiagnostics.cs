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

        private void AppendWheelReport(StringBuilder report)
        {
            if (parts == null) return;

            string[] wheelNames = { "ПЕРЕДНЕЕ ЛЕВОЕ", "ПЕРЕДНЕЕ ПРАВОЕ", "ЗАДНЕЕ ЛЕВОЕ", "ЗАДНЕЕ ПРАВОЕ" };
            float[,] sums = new float[4, 3];
            int[,] counts = new int[4, 3];

            foreach (VehiclePartCondition part in parts)
            {
                if (part == null) continue;
                int wheel = GetWheelIndex(part.name);
                if (wheel < 0) continue;

                int category = part.Type == VehiclePartCondition.PartType.Tires ? 0 :
                    part.Type == VehiclePartCondition.PartType.Brakes ? 1 :
                    part.Type == VehiclePartCondition.PartType.Suspension ? 2 : -1;
                if (category < 0) continue;

                sums[wheel, category] += part.IsInstalled ? part.Condition : 0f;
                counts[wheel, category]++;
            }

            report.AppendLine("ПОКОЛЁСНАЯ ДИАГНОСТИКА:");
            for (int wheel = 0; wheel < 4; wheel++)
            {
                report.Append(wheelNames[wheel]).Append(": ");
                string[] labels = { "шина", "тормоза", "подвеска" };
                for (int category = 0; category < 3; category++)
                {
                    if (category > 0) report.Append(" | ");
                    if (counts[wheel, category] == 0)
                    {
                        report.Append(labels[category]).Append(": нет данных");
                        continue;
                    }

                    float condition = sums[wheel, category] / counts[wheel, category];
                    report.Append(labels[category]).Append(": ").Append(condition.ToString("0")).Append("%");
                    if (condition <= 35f) report.Append(" [КРИТИЧНО]");
                    else if (condition <= 65f) report.Append(" [ИЗНОС]");
                }
                report.AppendLine();
            }
            report.AppendLine();
        }

        private static int GetWheelIndex(string partName)
        {
            if (string.IsNullOrEmpty(partName)) return -1;
            int separator = partName.LastIndexOf(' ');
            if (separator < 0 || separator >= partName.Length - 1) return -1;
            if (!int.TryParse(partName.Substring(separator + 1), out int wheelNumber)) return -1;
            return wheelNumber >= 1 && wheelNumber <= 4 ? wheelNumber - 1 : -1;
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
            CarController diagnosticCar = GetComponent<CarController>();
            if (diagnosticCar == null) diagnosticCar = FindFirstObjectByType<CarController>();
            if (diagnosticCar != null)
            {
                report.AppendLine("ТОРМОЗНАЯ СИСТЕМА:");
                report.AppendLine("Максимальная температура дисков: " +
                    diagnosticCar.MaximumBrakeTemperature.ToString("0") + " °C");
                report.AppendLine("Текущая потеря эффективности от перегрева: " +
                    diagnosticCar.MaximumBrakeFadePercent.ToString("0") + "%");
                if (diagnosticCar.MaximumBrakeFadePercent >= 45f)
                    report.AppendLine("КРИТИЧНО: тормоза перегреты. Снизьте скорость и дайте дискам остыть.");
                else if (diagnosticCar.MaximumBrakeFadePercent >= 15f)
                    report.AppendLine("ВНИМАНИЕ: тормозная эффективность снижена из-за нагрева.");
            }
            if (drivetrain.ClutchHealth <= 0.35f || drivetrain.ClutchSlipPercent >= 35f)
                report.AppendLine("НЕИСПРАВНОСТЬ СЦЕПЛЕНИЯ: заметная пробуксовка, тяга теряется. Избегайте резкого разгона.");
            if (drivetrain.GearboxHealth <= 0.18f)
                report.AppendLine("КРИТИЧНО: КПП может отказывать при переключении под нагрузкой. Снизьте нагрузку и обслужите коробку.");
            else if (drivetrain.GearboxHealth <= 0.5f)
                report.AppendLine("ВНИМАНИЕ: переключения КПП замедлены из-за износа.");
            if (drivetrain.FuelSystemHealth <= 0.35f)
                report.AppendLine("КРИТИЧНО: топливная система не обеспечивает стабильную подачу топлива.");
            else if (drivetrain.FuelSystemHealth <= 0.65f)
                report.AppendLine("ВНИМАНИЕ: топливная система ограничивает отдачу двигателя.");

            if (drivetrain.LubricationHealth <= 0.35f)
                report.AppendLine("КРИТИЧНО: неисправность смазки быстро повреждает двигатель. Заглушите мотор.");
            else if (drivetrain.LubricationHealth <= 0.65f)
                report.AppendLine("ВНИМАНИЕ: износ системы смазки ускоряет нагрев и износ двигателя.");

            if (drivetrain.ExhaustHealth <= 0.35f)
                report.AppendLine("КРИТИЧНО: выхлопная система сильно ограничивает мощность.");
            else if (drivetrain.ExhaustHealth <= 0.65f)
                report.AppendLine("ВНИМАНИЕ: сопротивление выхлопа снижает отдачу двигателя.");
            if (drivetrain.CoolingHealth <= 0.35f)
                report.AppendLine("КРИТИЧНО: система охлаждения почти не отводит тепло. Двигатель может заглохнуть от перегрева.");
            else if (drivetrain.CoolingHealth <= 0.65f)
                report.AppendLine("ВНИМАНИЕ: запас охлаждения снижен. Избегайте длительной высокой нагрузки.");
            if (drivetrain.ElectricalHealth <= 0.2f)
                report.AppendLine("КРИТИЧНО: аккумулятор/электросистема не обеспечит надёжный запуск.");
            else if (drivetrain.ElectricalHealth <= 0.5f)
                report.AppendLine("ВНИМАНИЕ: электрический резерв снижен.");
            if (!drivetrain.EngineRunning)
                report.AppendLine("ДВИГАТЕЛЬ ВЫКЛЮЧЕН: проверьте топливо и запустите двигатель.");
            if (drivetrain.FuelPercent <= 10f)
                report.AppendLine("НИЗКИЙ УРОВЕНЬ ТОПЛИВА: требуется заправка.");
            if (!drivetrain.EngineRunning && drivetrain.FuelPercent > 10f)
                report.AppendLine("Если топлива достаточно, проверьте аккумулятор и электрическую систему.");
            if (drivetrain.EngineTemperature >= 110f)
                report.AppendLine("КРИТИЧЕСКАЯ ТЕМПЕРАТУРА: остановите двигатель. Перегрев ускоренно повреждает мотор; проверьте охлаждение и смазку.");
            else if (drivetrain.EngineTemperature >= 100f)
                report.AppendLine("ПЕРЕГРЕВ НАЧАЛСЯ: снизьте нагрузку, остановитесь и дайте мотору остыть.");
            if (drivetrain.EngineHealth <= 0.25f)
                report.AppendLine("КРИТИЧЕСКИЙ ИЗНОС ДВИГАТЕЛЯ: снижены мощность и допустимые обороты; возможна остановка.");
            else if (drivetrain.EngineHealth <= 0.6f)
                report.AppendLine("ИЗНОС ДВИГАТЕЛЯ: мощность и максимальные обороты ограничены.");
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
                AppendWheelReport(report);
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