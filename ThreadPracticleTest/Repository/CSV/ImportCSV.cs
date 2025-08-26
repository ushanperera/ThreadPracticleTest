using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ThreadPracticleTest.Modal;

namespace ThreadPracticleTest.Repository.CSV
{
    public class ImportCSV : IImportCSV
    {
        public List<TaskInfo> ImportTaskInfos(string csvFilePath)
        {
            var taskInfos = new List<TaskInfo>();

            foreach (var line in File.ReadLines(csvFilePath))
            {
                // Skip header if present
                if (line.StartsWith("Id", true, CultureInfo.InvariantCulture))
                    continue;

                var parts = line.Split(',');

                if (parts.Length < 2)
                    continue;

                int id = int.Parse(parts[0]);
                int runtime = int.Parse(parts[1]);
                int? dependency = null;
                if (parts.Length > 2 && int.TryParse(parts[2], out int dep))
                    dependency = dep;

                taskInfos.Add(new TaskInfo
                {
                    Id = id,
                    Runtime = runtime,
                    Dependency = dependency
                });
            }

            return taskInfos;
        }
    }
}