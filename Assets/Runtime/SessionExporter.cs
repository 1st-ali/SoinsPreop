using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace SoinsPreop
{
    public static class SessionExporter
    {
        public static string Folder
        {
            get { return Path.Combine(Application.persistentDataPath, "Journaux"); }
        }

        public static bool Export(SessionLog log, out string message)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string baseName = "session_" + log.caseId + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string jsonPath = Path.Combine(Folder, baseName + ".json");
                string csvPath = Path.Combine(Folder, baseName + ".csv");
                File.WriteAllText(jsonPath, JsonUtility.ToJson(log, true));
                File.WriteAllText(csvPath, ToCsv(log), new UTF8Encoding(true));
                message = "Journal exporté : " + Folder;
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("[Soins] Export du journal impossible : " + ex.Message);
                message = "Export impossible : " + ex.Message;
                return false;
            }
        }

        public static string ToCsv(SessionLog log)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("temps_s;horodatage;etape;statut;note");
            foreach (var e in log.entries)
            {
                sb.Append(e.Time.ToString("0.00", CultureInfo.InvariantCulture)).Append(';')
                  .Append(Csv(e.WallClock)).Append(';')
                  .Append(Csv(e.StepId)).Append(';')
                  .Append(e.Status).Append(';')
                  .Append(Csv(e.Note)).AppendLine();
            }
            return sb.ToString();
        }

        public static bool TryLoad(string path, out SessionLog log)
        {
            log = null;
            try
            {
                log = JsonUtility.FromJson<SessionLog>(File.ReadAllText(path));
                return log != null;
            }
            catch (Exception ex)
            {
                Debug.LogError("[Soins] Journal illisible (" + path + ") : " + ex.Message);
                return false;
            }
        }

        static string Csv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.IndexOfAny(new[] { ';', '"', '\n', '\r' }) < 0) return s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
