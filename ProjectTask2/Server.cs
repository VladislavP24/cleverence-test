using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTask2
{
    public static class Server
    {
        private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();
        private static int count;

        public static int GetCount()
        {
            _lock.EnterReadLock();
            try
            {
                return count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public static void AddToCount(int value)
        {
            _lock.EnterReadLock();
            try
            {
                count += value;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }
}
