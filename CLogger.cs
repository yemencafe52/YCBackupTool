namespace YCBackupTool
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    internal class Event
    {
        private string msg;
        private DateTime time;
        internal Event(string msg, DateTime time)
        {
            this.msg = msg;
            this.time = time;
        }

        internal string GetMessage
        {
            get
            {
                return this.msg;
            }
        }

        internal DateTime Time
        {
            get
            {
                return this.time;
            }
        }
    }
    internal static class LogManager
    {
        private static List<Event> events = new List<Event>();
        private static object mylocker2 = new object();
        internal static void AddNewEvent(Event e)
        {
            Task.Run(() =>
            {
                lock (mylocker2)
                {
                    bool res = false;

                    try
                    {
                        events.Add(e);

                        try
                        {
                            if (!(Directory.Exists(Config.GetLogPath)))
                            {
                                Directory.CreateDirectory(Config.GetLogPath);
                            }

                            string eventText = "[" + e.Time.ToString() + "] : " + e.GetMessage + ". \r\n";
                            File.AppendAllText(Config.GetLogPath + @"\YC@" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", eventText);

                        }
                        catch
                        {
                        }

                        res = true;

                    }
                    catch
                    { }

                    return res;
                }
            });
        }

        internal static bool ReadEvent(out Event e)
        {
            bool res = false;

            lock (mylocker2)
            {
                e = null;
                try
                {
                    if (events.Count > 0)
                    {
                        e = events[0];
                        events.RemoveAt(0);
                        res = true;
                    }
                }
                catch
                {

                }

                return res;
            }
        }
    }
}
