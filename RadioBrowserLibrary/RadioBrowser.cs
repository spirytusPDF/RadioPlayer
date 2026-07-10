using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace RadioBrowserLibrary
{
    //    order:
    //1) check if server is OK
    //de1.api.radio-browser.info/json/stats

    //2) get list of possible mirross
    //de1.api.radio-browser.info/json/servers

    //3) get list of countries:
    //de1.api.radio-browser.info/json/countries

    //4) get list of the stations by country code(iso)
    //de1.api.radio-browser.info/json/stations/search? countrycode = de

    //5) get top 10 popular stations:
    //de1.api.radio-browser.info/json/stations/topvote? offset = 0 & limit = 10

    public static class RadioUrl
    {
        public const string ServerInfoUrl = "https://de1.api.radio-browser.info/json/stats"; //SERVERINFO_URL
        public const string MirrorsInfoUrl = "https://de1.api.radio-browser.info/json/servers";
    }

    public class RadioBrowser
    {
        private HttpClient httpClient;

        public string ServerUrl { get; private set; } = string.Empty;


        public RadioBrowser()
        {
            httpClient = new HttpClient();
        }


        public async Task<bool> IsServerRunning()
        {
            if (await GetServerInfo() is ServerInfo serverInfo)
            {
                return serverInfo.IsRunning();
            }

            return false;
        }

        public async Task<ServerInfo> GetServerInfo()
        {
            ServerInfo serverInfo = null;

            try
            {
                string data = await httpClient.GetStringAsync(RadioUrl.ServerInfoUrl);
                serverInfo = Utility.JsonHelper<ServerInfo>.Deserialize(data);

                if (serverInfo.IsRunning())
                {
                    await UpdateServerUrl();
                }
            }
            catch (HttpRequestException re)
            {
                Debug.WriteLine("HttpRequestException: " + re.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception: " + ex.Message);
            }

            return serverInfo;
        }

        private async Task UpdateServerUrl()
        {
            try
            {
                string data = await httpClient.GetStringAsync(RadioUrl.MirrorsInfoUrl);
                List<MirrorInfo> mirrors = Utility.JsonHelper<List<MirrorInfo>>.Deserialize(data);
                // !!!
                // IEqualityComparer (not only dy name but also by ip address type
                // mirrors.Distinct()
                // OR
                // use Regex c# to detect real IPv4

                ServerUrl = mirrors.Any() ? string.Concat("https://", mirrors[0].Name) : string.Empty;
            }
            catch (HttpRequestException re)
            {
                Debug.WriteLine("HttpRequestException: " + re.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception: " + ex.Message);
            }
        }

        public async Task<List<CountryInfo>> GetCountries()
        {
            List<CountryInfo> countries = new();

            try
            {
                string data = await httpClient.GetStringAsync(ServerUrl + "/json/countries");
                countries = Utility.JsonHelper<List<CountryInfo>>.Deserialize(data);
            }
            catch (HttpRequestException re)
            {
                Debug.WriteLine("HttpRequestException: " + re.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception: " + ex.Message);
            }

            return countries;
        }
        public async Task<List<StationInfo>> GetStations(string countryCode, int offset = 0, int limit = 10)
        {
            List<StationInfo> stations = new();

            try
            {
                string data = await httpClient.GetStringAsync(ServerUrl +
    $"/json/stations/search?countrycode={countryCode}&offset={offset}&limit={limit}");
                stations = Utility.JsonHelper<List<StationInfo>>.Deserialize(data);
            }
            catch (HttpRequestException re)
            {
                Debug.WriteLine("HttpRequestException: " + re.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception: " + ex.Message);
            }

            return stations;
        }

        public async Task<List<StationInfo>> GetStationsByUids(List<string> uids)
        {
            string link = "http://de1.api.radio-browser.info/json/stations/byuuid?uuids=";
            foreach (string uid in uids)
            {
                link = string.Concat(link,","+ uid);
            }
            string data = await httpClient.GetStringAsync(link);
            List<StationInfo> stations = Utility.JsonHelper<List<StationInfo>>.Deserialize(data);
            return stations;
        }

    }

}
