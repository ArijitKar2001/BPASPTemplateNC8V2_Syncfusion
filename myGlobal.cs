namespace BPASPTemplateNC8V2
{
    public class myGlobal
    {
        public string CUR_USER_ID { get; set; }
        public string CUR_USER_NAME { get; set; }
        public string CUR_USER_PASSWORD { get; set; }
        public string CUR_LOGIN_STATE { get; set; }
        public string CUR_SITEID { get; set; }

        public myGlobal()
        {
            //
        }

        public static string FooterText()
        {
            string ss = "Application name to put - Thin Client(version 8.0.0)(Build no: 11262024.03)";
            return ss;
        }
        public static string TitleText()
        {
            string ss = "Application name";
            return ss;
        }
    }
}
