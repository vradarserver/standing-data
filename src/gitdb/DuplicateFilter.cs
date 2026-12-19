using System.Collections.Generic;

namespace GitDB
{
    class DuplicateFilter
    {
        private HashSet<string> _AlreadyKnown = new HashSet<string>();

        public bool IsFirstInstance(string identifier, bool nullIsEmpty = true)
        {
            if(nullIsEmpty && identifier == null) {
                identifier = "";
            }
            var result = !_AlreadyKnown.Contains(identifier);
            if(result) {
                _AlreadyKnown.Add(identifier);
            }

            return result;
        }
    }
}
