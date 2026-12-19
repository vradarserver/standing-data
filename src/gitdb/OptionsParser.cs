using System;
using System.Globalization;

namespace GitDB
{
    static class OptionsParser
    {
        /// <summary>
        /// Parses the command-line options passed across.
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static Options Parse(string[] args)
        {
            var result = new Options();

            if(args.Length == 0) {
                Usage(null);
            }

            for(var i = 0;i < args.Length;++i) {
                var arg = args[i] ?? "";
                var normalisedArg = arg.ToLowerInvariant();
                var nextArg = GetNextArg(args, i);

                switch(normalisedArg) {
                    case "-creditsday":
                        result.UpdateCreditsOnDayOfWeek = UseNextArg(arg, nextArg, ref i);
                        break;
                    case "-folder":
                        result.Folder = UseNextArg(arg, nextArg, ref i);
                        break;
                    case "-maxage":
                        result.MaxAgeHours = ParsePositiveInt(arg, nextArg, ref i);
                        break;
                    case "-sqbfile":
                        result.SqbFile = UseNextArg(arg, nextArg, ref i);
                        break;
                    case "-update-repo":
                        result.Command = Command.UpdateRepository;
                        break;
                    default:
                        Usage($"Invalid argument {arg}");
                        break;
                }
            }

            return result;
        }

        private static string GetNextArg(string[] args, int i)
        {
            return i + 1 < args.Length ? args[i + 1] : null;
        }

        private static string UseNextArg(string arg, string nextArg, ref int argIndex)
        {
            if(String.IsNullOrWhiteSpace(nextArg)) {
                Usage($"{arg} argument missing");
            }
            ++argIndex;

            return nextArg;
        }

        private static int ParsePositiveInt(string arg, string nextArg, ref int argIndex)
        {
            var text = UseNextArg(arg, nextArg, ref argIndex);
            if(!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result == 0) {
                Usage($"{arg} argument {text} is not a whole number above zero");
            }

            return result;
        }

        public static void Usage(string message)
        {
            var defaults = new Options();

            //                  123456789.123456789.123456789.123456789.123456789.123456789.123456789.123456789
            Console.WriteLine($"usage: gitdb <command> [options]");
            Console.WriteLine($"Commands:");
            Console.WriteLine($"  -update-repo             Update the repository");
            Console.WriteLine();
            Console.WriteLine($"update-repo options:");
            Console.WriteLine($"  -sqbFile    <path>       The SQLite extract to read (mandatory)");
            Console.WriteLine($"  -folder     <path>       The root of the git folder to update (mandatory)");
            Console.WriteLine($"  -creditsDay <day>        The 3 character day of week when credits are updated [{defaults.UpdateCreditsOnDayOfWeek}]");
            Console.WriteLine($"  -maxAge     <hours>      The age of the oldest extract to accept [{defaults.MaxAgeHours}]");

            if(!String.IsNullOrEmpty(message)) {
                Console.WriteLine();
                Console.Error.WriteLine(message);
            }

            Environment.Exit(1);
        }
    }
}
