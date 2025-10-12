namespace Kiosk.Wpf.Services
{
    public sealed class SessionManager
    {
        private static readonly SessionManager _instance = new SessionManager();
        public static SessionManager Instance => _instance;

        private SessionManager() { }

        public string? CurrentUser { get; set; }
        public string? AccessToken { get; set; }
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(AccessToken);
        public void SignOut()
        {
            CurrentUser = null;
            AccessToken = null;
        }
    }
}
