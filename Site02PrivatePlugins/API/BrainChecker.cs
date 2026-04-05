using System.Net;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.IO;
using Exiled.API.Features;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Site02
{


    public class BrainChecker
    {
        public static void CheckVpn(string ipAddress, string userID)
        {
            if (string.IsNullOrWhiteSpace(ipAddress) || string.IsNullOrWhiteSpace(userID))
            {
                Log.Error("CheckVpn: ipAddress または userID が null または空です。");
                return;
            }

            ipAddress = ipAddress.Split(':')[0];

            string url = $"https://vpnapi.io/api/{ipAddress}?key=ddafdd3c49ef4cfcbc3484ad50d10ed9";
            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {                
                if (ipAddress.ToString().Contains("192.168"))
                {
                    Log.Warn("CheckVpn: ローカルIPアドレスです。");
                    return;
                }

                webRequest.SendWebRequest();

                while (!webRequest.isDone)
                {
                    // wait
                }

                if (webRequest.isNetworkError || webRequest.isHttpError)
                {
                    Log.Info($"WebRequest Error: {webRequest.error}");
                    return;
                }

                string responseJson = webRequest.downloadHandler.text;

                VPNResponse response = JsonConvert.DeserializeObject<VPNResponse>(responseJson);

                if (response?.security == null)
                {
                    Log.Error("APIレスポンスにSecurityが存在しません。");
                }

                if (response?.location == null)
                {
                    Log.Error("APIレスポンスにLocationが存在しません。");
                }

                bool IsVpn = response.security.vpn;
                bool Isproxy = response.security.proxy;
                bool Istor = response.security.tor;
                bool Isrelay = response.security.relay;
                string country_code = response.location.country_code;

                if (!IsVpn && !Isproxy && !Istor && !Isrelay && country_code == "JP")
                {
                    Log.Info($"安全なIP: {ipAddress}");
                    SaveIpCheckResult(ipAddress, true, userID);
                }
                else
                {
                    Log.Info($"不審なIP: {ipAddress}");
                    SaveIpCheckResult(ipAddress, false, userID);
                }
            }


        }

        public class VPNResponse
        {
            public string ip;
            public Security security;
            public Location location;
            public Network network;
        }

        [System.Serializable]
        public class Security
        {
            public bool vpn;
            public bool proxy;
            public bool tor;
            public bool relay;
        }

        [System.Serializable]
        public class Location
        {
            public string city;
            public string region;
            public string country;
            public string continent;
            public string region_code;
            public string country_code;
            public string continent_code;
            public string latitude;
            public string longitude;
            public string time_zone;
            public string locale_code;
            public string metro_code;
            public bool is_in_european_union;
        }

        [System.Serializable]
        public class Network
        {
            public string network;
            public string autonomous_system_number;
            public string autonomous_system_organization;
        }


        public static string _ipCheckResultsFilePath = Path.Combine(Paths.Configs, "DiscordBot", "PlayerIP.json");

        public static void SaveIpCheckResult(string ipAddress, bool isSecure, string userID)
        {
            var result = new IpCheckResult
            {
                IpAddress = ipAddress,
                IsSecure = isSecure,
                UserID = userID,
            };

            List<IpCheckResult> results;
            if (File.Exists(_ipCheckResultsFilePath))
            {
                string existingJson = File.ReadAllText(_ipCheckResultsFilePath);
                results = JsonConvert.DeserializeObject<List<IpCheckResult>>(existingJson);
            }
            else
            {
                results = new List<IpCheckResult>();
            }

            results.Add(result);

            string updatedJson = JsonConvert.SerializeObject(results, Formatting.Indented);
            File.WriteAllText(_ipCheckResultsFilePath, updatedJson);
        }
        public static IpCheckResult GetIpCheckResult(string ipAddress)
        {
            ipAddress = ipAddress.Split(':')[0];
            if (File.Exists(_ipCheckResultsFilePath))
            {
                string existingJson = File.ReadAllText(_ipCheckResultsFilePath);
                List<IpCheckResult> results = JsonConvert.DeserializeObject<List<IpCheckResult>>(existingJson);

                IpCheckResult result = results.FirstOrDefault(r => r.IpAddress == ipAddress);
                return result;
            }

            return null;
        }

        public class IpCheckResult
        {
            public string IpAddress { get; set; }
            public bool IsSecure { get; set; }
            public string UserID { get; set; }
        }
    }


}