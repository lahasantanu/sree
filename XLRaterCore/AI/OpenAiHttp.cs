using System;
using System.Net.Http;

namespace XLRaterCore.AI
{
    internal static class OpenAiHttp
    {
        public static readonly HttpClient Client;

        static OpenAiHttp()
        {
            Client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(120) // important safety
            };
        }
    }
}