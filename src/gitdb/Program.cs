using System;
using System.Globalization;

namespace GitDB
{
    class Program
    {
        static void Main(string[] args)
        {
            var exitCode = 0;

            try {
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

                CommandRunner commandRunner = null;
                var options = OptionsParser.Parse(args);
                switch(options.Command) {
                    case Command.UpdateRepository:  commandRunner = new CommandRunner_UpdateRepository(); break;
                    default:                        OptionsParser.Usage("Missing command"); break;
                }

                commandRunner.Options = options;
                if(!commandRunner.Run()) {
                    exitCode = 1;
                }
            } catch(Exception ex) {
                Console.Error.WriteLine($"Caught exception: {ex}");
                exitCode = 2;
            }

            Environment.Exit(exitCode);
        }
    }
}
