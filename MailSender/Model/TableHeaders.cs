namespace MailSender.Model
{
    public class TableHeaders
    {
        public string HeaderName { get; set; }

        public int ButtonBehavior { get; set; }

        public string UniqueName { get; set; }

        public TableHeaders(string headerName, int buttonBehavior)
        {
            this.HeaderName = headerName;
            this.ButtonBehavior = buttonBehavior;
        }

        public TableHeaders() { }
    }
}
