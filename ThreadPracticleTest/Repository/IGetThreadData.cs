using System.Collections.Generic;
using ThreadPracticleTest.Modal;

namespace ThreadPracticleTest.Repository
{
    public interface IGetThreadData
    {
        /// <summary>
        /// in memory data interface
        /// </summary>
        /// <returns></returns>
        List<TaskInfo> GetTaskInfos();
    }
}
