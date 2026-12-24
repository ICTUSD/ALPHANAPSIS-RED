using CLINICA.BancoSangre.Entidades;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Api
{
    public static class Api_Reniec
    {
        public static async Task ConsultaRENIECDNI(string nroDNI)
        {
            string accessToken = Environment.GetEnvironmentVariable("FACTILIZA_API_TOKEN");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException("Configure la variable de entorno FACTILIZA_API_TOKEN.");
            }
            string apiUrl = "https://api.factiliza.com/v1/dni/info/" + nroDNI;

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();

                        var date = JsonConvert.DeserializeObject<DataReniecGen>(responseBody);

                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                    }
                }
                catch (HttpRequestException e)
                {

                }
            }
        }
    }
}
