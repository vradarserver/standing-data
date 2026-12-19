using System.Data;

namespace GitDB
{
    interface ICsvEntity
    {
        /// <summary>
        /// Load the entire content of the table / entity into RAM.
        /// </summary>
        /// <param name="connection"></param>
        void LoadCurrentState(IDbConnection connection);

        /// <summary>
        /// Returns a <see cref="VirtualFileSystem"/> holding the content of all files that fully describe
        /// the current state.
        /// </summary>
        /// <returns></returns>
        VirtualFileSystem WriteStateToVirtualFileSystem();
    }
}
