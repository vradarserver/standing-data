using System.IO;

namespace GitDB
{
    /// <summary>
    /// Wraps up the folder structure of the repository.
    /// </summary>
    static class GitDirectoryStructure
    {
        /// <summary>
        /// The root folder for all aircraft data.
        /// </summary>
        public static readonly string AircraftFolder = Path.Combine("aircraft", "schema-01");

        /// <summary>
        /// The root folder for all airline data.
        /// </summary>
        public static readonly string AirlineFolder = Path.Combine("airlines", "schema-01");

        /// <summary>
        /// The root folder for all airport data.
        /// </summary>
        public static readonly string AirportFolder = Path.Combine("airports", "schema-01");

        /// <summary>
        /// The root folder for all code-blocks data.
        /// </summary>
        public static readonly string CodeBlocksFolder = Path.Combine("code-blocks", "schema-01");

        /// <summary>
        /// The root folder for all country data.
        /// </summary>
        public static readonly string CountryFolder = Path.Combine("countries", "schema-01");

        /// <summary>
        /// The root folder for all model type data.
        /// </summary>
        public static readonly string ModelTypeFolder = Path.Combine("model-type", "schema-01");

        /// <summary>
        /// The root folder for all route data.
        /// </summary>
        public static readonly string RouteFolder = Path.Combine("routes", "schema-01");
    }
}
