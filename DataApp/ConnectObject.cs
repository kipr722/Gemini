namespace DairyApp.DataApp
{
    public static class ConnectObject
    {
        private static dairyEntities s_connect;

        public static dairyEntities GetConnect()
        {
            if (s_connect == null)
                s_connect = new dairyEntities();

            return s_connect;
        }
    }
}