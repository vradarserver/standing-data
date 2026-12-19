using System;
using System.IO;

namespace GitDB
{
    class CommandRunner_UpdateRepository : CommandRunner
    {
        public override bool Run()
        {
            ValidateOptions();

            Options.SqbFile = Path.GetFullPath(Options.SqbFile);
            Options.Folder = Path.GetFullPath(Options.Folder);

            var includeCredits = String.Equals(DateTime.Today.ToString("ddd"), Options.UpdateCreditsOnDayOfWeek, StringComparison.InvariantCultureIgnoreCase);

            ReportProgress($"Updating repository from extract");
            ReportProgress($"Extract:     {Options.SqbFile}");
            ReportProgress($"Folder:      {Options.Folder}");
            ReportProgress($"Maximum age: {Options.MaxAgeHours} hours");
            ReportProgress($"Credits day: {Options.UpdateCreditsOnDayOfWeek} ({(includeCredits ? "matches today" : "not today")})");

            var currentState = new CurrentState(includeCredits);

            string rejectReason;
            using(var connection = Extract.Open(Options.SqbFile)) {
                rejectReason = Extract.FindReasonToReject(connection, Options.MaxAgeHours);
                if(rejectReason == null) {
                    ReportProgress($"Loading extract into RAM");
                    currentState.LoadCurrentState(connection);
                }
            }

            if(rejectReason != null) {
                Console.Error.WriteLine($"Cannot use {Options.SqbFile}: {rejectReason}");
            } else {
                ReportProgress($"Building virtual file system from RAM copies of data");
                var virtualFileSystems = currentState.GetVirtualFileSystems();

                ReportProgress($"Writing changed files to disk");
                var now = DateTime.UtcNow;
                foreach(var fileSystem in virtualFileSystems) {
                    fileSystem.ApplyToFileSystem(Options.Folder, now);
                }

                ReportProgress($"Finished");
            }

            return rejectReason == null;
        }

        private void ValidateOptions()
        {
            if(String.IsNullOrEmpty(Options.SqbFile)) {
                OptionsParser.Usage("The SQLite extract has not been specified");
            }
            if(!File.Exists(Options.SqbFile)) {
                OptionsParser.Usage($"{Options.SqbFile} does not exist");
            }
            if(String.IsNullOrEmpty(Options.Folder)) {
                OptionsParser.Usage("Repository root folder has not been specified");
            }
            if(!Directory.Exists(Options.Folder)) {
                OptionsParser.Usage($"{Options.Folder} does not exist");
            }
            if(!IsRepositoryRoot(Options.Folder)) {
                OptionsParser.Usage($"{Options.Folder} is not the root of a git repository");
            }
        }

        private static bool IsRepositoryRoot(string folder)
        {
            var gitPath = Path.Combine(folder, ".git");

            return Directory.Exists(gitPath) || File.Exists(gitPath);
        }
    }
}
