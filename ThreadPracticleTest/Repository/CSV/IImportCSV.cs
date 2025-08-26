using System.Collections.Generic;
using ThreadPracticleTest.Modal;

namespace ThreadPracticleTest.Repository.CSV
{
    public interface IImportCSV
    {
        List<TaskInfo> ImportTaskInfos(string csvFilePath);
    }
}