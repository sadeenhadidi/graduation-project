using Mailjet.Client;
using Mailjet.Client.Resources;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Linq;

namespace VacationSystem.Services
{
  
        public class MailjetService
        {
            private readonly IConfiguration _configuration;
            private readonly MailjetClient _client;

            public MailjetService(
                IConfiguration configuration,
                MailjetClient client
                )
            {
                _configuration = configuration;
                _client = new MailjetClient(
                    _configuration["Mailjet:ApiKey"],
                    _configuration["Mailjet:SecretKey"]
                    );

            }
            public async Task<bool> SendEmail( string Email, string htmlpart)
            {
                var request = new MailjetRequest
                {
                    Resource = Send.Resource,
                }
                .Property(Send.FromEmail, "ygneemat@gmail.com")
                .Property(Send.FromName, "Vacation System")
                .Property(Send.Subject, "Vacation System")
                .Property(Send.HtmlPart, htmlpart)
                .Property(Send.Recipients, new JArray
                {
             new JObject
             {
                 {"Email", Email},
               
             }
                });

                MailjetResponse respons = await _client.PostAsync(request);
                return respons.IsSuccessStatusCode;
            }
        }

    }
