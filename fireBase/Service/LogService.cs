using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fireBase.Service
{
    public class LogService: IAppLogger
    {
        private readonly string TAG = "Kasata";
        public void LogDebug(string message)
        {
#if ANDROID
            Android.util.Log.Debug(TAG,message);
#endif
            //Debug.WriteLine($"
        }
    }
}
