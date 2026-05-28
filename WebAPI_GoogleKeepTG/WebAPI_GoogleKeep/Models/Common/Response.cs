namespace WebAPI_GoogleKeep.Models.Common
{
    public class Response
    {
        public bool IsSuccessStatusCode { get; set; }
        private string _StatusCode { get; set; }
        private string _Message { get; set; }
        private object _Content { get; set; }
        public string PdfByte { get; set; }
        public string StatusCode
        {
            get
            {
                return this._StatusCode;
            }
            set
            {
                if ((object.ReferenceEquals(this._StatusCode, value) != true))
                {
                    this._StatusCode = value;
                }
            }
        }
        public string Message
        {
            get
            {
                return this._Message;
            }
            set
            {
                if ((object.ReferenceEquals(this._Message, value) != true))
                {
                    this._Message = value;
                }
            }
        }

        public object Content
        {
            get
            {
                return this._Content;
            }
            set
            {
                if ((object.ReferenceEquals(this._Content, value) != true))
                {
                    this._Content = value;
                }
            }
        }

    }
}
