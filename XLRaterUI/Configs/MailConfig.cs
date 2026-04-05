using System.Collections.Generic;
using Newtonsoft.Json;

namespace XLRaterUI.Configs
{
    public class MailConfig
    {
        public int Id { get; set; }
        public string To { get; set; }
        public string Cc { get; set; }
        public string Bcc { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        [JsonProperty("RangeNames")]
        public string RangeNames { get; set; }
        [JsonProperty("Attachments")]
        public string Attachments { get; set; }
        public bool SendMail { get; set; }
        public bool SendIndividualMail { get; set; }
        public bool IsHtmlBody { get; set; }
        public string ErrorLog { get; set; }
        public string ErrorLogCellAddress { get; set; }

        public MailConfig()
        {
        }

        public MailConfig(int id,
            string to,
            string cc,
            string bcc,
            string subject,
            string body,
            string rangeNames,
            string attachments,
            string sendMail,
            string errorLogCellAddress)
        {
            Id = id;
            To = to;
            Cc = cc;
            Bcc = bcc;
            Subject = subject;
            Body = body;
            RangeNames = rangeNames;//.Split(';');
            Attachments = attachments;//.Split(';');

            var sendMailParameter = DecodeSendMailParameters(sendMail);
            SendMail = sendMailParameter.SendMail.Contains("y");
            SendIndividualMail = sendMailParameter.SendIndividualMail.Contains("y");
            IsHtmlBody = sendMailParameter.BodyFormat.Contains("htm");

            ErrorLogCellAddress = errorLogCellAddress;
        }

        public MailConfig(int id)
        {
            Id = id;
            To = string.Empty;
            Cc = string.Empty;
            Bcc = string.Empty;
            Subject = string.Empty;
            Body = string.Empty;
            RangeNames = string.Empty;//.Split(';');
            Attachments = string.Empty;//.Split(';');           
            SendMail = false;
            SendIndividualMail = false;
            IsHtmlBody = false;
            ErrorLogCellAddress = string.Empty;
        }

        private static SendMailParameter DecodeSendMailParameters(string text)
        {
            List<SendMailParameter> parameterList;
            try
            {
                parameterList = JsonConvert.DeserializeObject<List<SendMailParameter>>(text);
            }
            catch
            {
                parameterList = null;
            }

            if (parameterList != null && parameterList.Count > 0)
                return new SendMailParameter
                    {SendMail = parameterList[0].SendMail.ToLower(), SendIndividualMail = parameterList[0].SendIndividualMail.ToLower(), BodyFormat = parameterList[0].BodyFormat.ToLower().Trim()};

            return new SendMailParameter { SendMail = text.ToLower(), SendIndividualMail = "no", BodyFormat = "text"};
        }

        public class SendMailParameter
        {
            [JsonProperty("Send Mail")]
            public string SendMail { get; set; }
            [JsonProperty("Send Individually")]
            public string SendIndividualMail { get; set; }
            [JsonProperty("Body Format")]
            public string BodyFormat { get; set; }
        }
    }
}