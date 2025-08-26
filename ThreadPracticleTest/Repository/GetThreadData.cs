using System.Collections.Generic;
using ThreadPracticleTest.Modal;

namespace ThreadPracticleTest.Repository
{
    public class GetThreadData : IGetThreadData
    {
        /// <summary>
        /// Inmemory Data set
        /// </summary>
        /// <returns></returns>
        public List<TaskInfo> GetTaskInfos()
        {
            return new List<TaskInfo>
                            {
                                new TaskInfo { Id = 1, Runtime = 5 },
                                new TaskInfo { Id = 2, Runtime = 8 },
                                new TaskInfo { Id = 5, Runtime = 4, Dependency = 1 },
                                new TaskInfo { Id = 6, Runtime = 3, Dependency = 2 },
                                new TaskInfo { Id = 3, Runtime = 3 },
                                new TaskInfo { Id = 4, Runtime = 7 },
                                new TaskInfo { Id = 7, Runtime = 7, Dependency = 3 },
                                new TaskInfo { Id = 8, Runtime = 6, Dependency = 5 },
                                new TaskInfo { Id = 9, Runtime = 4, Dependency = 7 },
                                new TaskInfo { Id = 10, Runtime = 5, Dependency = 6 },
                                new TaskInfo { Id = 11, Runtime = 6, Dependency = 4 }
                            };
        }
    }


}
