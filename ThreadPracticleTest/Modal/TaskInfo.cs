using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreadPracticleTest.Modal
{
    /// <summary>
    /// Task Summery DTO
    /// </summary>
   public class TaskInfo
    {
        public int Id { get; set; }
        public int Runtime { get; set; }
        public int? Dependency { get; set; }
        public TaskCompletionSource<bool> CompletionSource { get; } = new TaskCompletionSource<bool>();
    }
}
