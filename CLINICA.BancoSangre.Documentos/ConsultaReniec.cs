using CLINICA.BancoSangre.Entidades;
using CLINICA.BancoSangre.Utilitarios;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CLINICA.BancoSangre.Documentos
{
    public static class ConsultaReniec
    {
        public static async Task ConsultaRENIECDNI(string nroDNI)
        {
            string accessToken = Settings.Get<string>("TOKENRENIEC");
            string apiUrl = "https://api.factiliza.com/v1/dni/info/" + Uri.EscapeDataString(nroDNI ?? string.Empty);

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

        public static DataReniecGen ConsultaDataReniec(string nroDNI)
        {
            string accessToken = Settings.Get<string>("TOKENRENIEC");

            try
            { 
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                WebRequest request = WebRequest.Create("https://api.factiliza.com/v1/dni/info/" + Uri.EscapeDataString(nroDNI ?? string.Empty));

                request.Headers["Authorization"] = "Bearer " + accessToken;
                request.PreAuthenticate = true;

                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Timeout = 10000;

                using (WebResponse response = request.GetResponse())
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    var responseString = reader.ReadToEnd();
                    var dataReniec = JsonConvert.DeserializeObject<DataReniecGen>(responseString);

                    return dataReniec ?? new DataReniecGen();
                }
            }
            catch (Exception e)
            {
                return new DataReniecGen();
            }
        }
    }
}
