using System;
using System.Diagnostics;
using System.Globalization;
using ThreadPracticleTest.Modal;
using ThreadPracticleTest.Repository;

namespace ThreadRunner
{
    class Program
    {
        /// <summary>
        /// set the timestamp as HH:mm:ss.fff
        /// </summary>
        /// <returns></returns>
        static string Timestamp()
        {
            return DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// this is the main processing thread, used asynch to run pararel process
        /// </summary>
        /// <param name="taskInfo"></param>
        /// <param name="tasks"></param>
        /// <returns></returns>
        static async Task RunTask(TaskInfo taskInfo, Dictionary<int, TaskInfo> tasks)
        {
            if (taskInfo == null)
            {
                Console.WriteLine($"{Timestamp()} TaskInfo is null. Skipping task.");
                return;
            }

            /// Added Exception handling for safty
            try
            {
                // Wait for dependency if needed
                if (taskInfo.Dependency.HasValue && tasks != null && tasks.ContainsKey(taskInfo.Dependency.Value))
                {
                    var dependencyTask = tasks[taskInfo.Dependency.Value]?.CompletionSource?.Task;
                    if (dependencyTask != null)
                        await dependencyTask;
                }

                Console.WriteLine($"{Timestamp()} Thread {taskInfo.Id} Starting");
                await Task.Delay(taskInfo.Runtime * 1000); // simulate work
                Console.WriteLine($"{Timestamp()} Thread {taskInfo.Id} Completed");

                taskInfo.CompletionSource?.SetResult(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{Timestamp()} Error in Thread {taskInfo?.Id}: {ex.Message}");
                taskInfo?.CompletionSource?.SetException(ex);
            }
        }

        /// <summary>
        /// Program Start
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        static async Task Main(string[] args)
        {
            try
            {
                //DataFrom the repository (CSV folder contains logic to import from a csv)            
                IGetThreadData threadDataRepo = new GetThreadData();
                var taskInfos = threadDataRepo.GetTaskInfos();

                if (taskInfos == null || taskInfos.Count == 0)
                {
                    Console.WriteLine("No task information found. Exiting.");
                    return;
                }

                var tasks = taskInfos.ToDictionary(t => t.Id);

                //Timer start
                var stopwatch = Stopwatch.StartNew();

                // Start all tasks parelly
                var runningTasks = taskInfos.Select(t => RunTask(t, tasks)).ToList();

                //wait till all the threads to be completed since it needs show the total time
                await Task.WhenAll(runningTasks);

                stopwatch.Stop();
                Console.WriteLine($"\nTotal time taken: {stopwatch.Elapsed.TotalSeconds:F2} seconds");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fatal error: {ex.Message}");
            }
        }


    }
}
