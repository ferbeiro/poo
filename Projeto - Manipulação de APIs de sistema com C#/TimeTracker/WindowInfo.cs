namespace TimeTracker
{
    internal class WindowInfo
    {
        private string _application;
        private string _title;

        public string Application
        {
            get { return this._application; }
        }

        public string Title
        {
            get { return this._title; }
        }

        public WindowInfo(string application, string title)
        {
            this._application = application;
            this._title = title;
        }
    }
}