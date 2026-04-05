using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Exiled.API.Features;
using Newtonsoft.Json;

namespace hayabusaplugin.UDP
{
    public class UDP
    {
        public async Task ProcessJsonAsync()
        {
            Log.Info("Start UDP !");
            using (var udpClient = new System.Net.Sockets.UdpClient(60002))
            {
                while (true)
                {
                    var receivedResults = await udpClient.ReceiveAsync();
                    var json = Encoding.UTF8.GetString(receivedResults.Buffer);

                    // Example code to handle the received JSON data
                    var data = JsonConvert.DeserializeObject<Data>(json);
                    Log.Info(data.Command);
                    string response = Server.ExecuteCommand(command: data.Command, null);

                    var sendData = new Response { response = response };
                    var sendJson = JsonConvert.SerializeObject(sendData);
                    SendUDPData(sendJson);
                    Log.Info($"{response}を送信");

                }
            }
        }

        private void SendUDPData(string jsonData)
        {
            // 送信先のIPアドレスとポート番号を設定
            IPAddress ipAddress = IPAddress.Parse("127.0.0.1"); // 送信先のIPアドレス
            int port = 60003; // 送信先のポート番号

            // UDPクライアントを作成
            UdpClient udpClient = new UdpClient();

            try
            {
                //
                //
                //
                // データをバイト配列に変換して送信
                byte[] bytes = Encoding.UTF8.GetBytes(jsonData);
                udpClient.Send(bytes, bytes.Length, new IPEndPoint(ipAddress, port));
                Log.Info("送信した");
            }
            catch (Exception e)
            {
                Log.Error($"データの送信中にエラーが発生しました: {e.Message}");
            }
            finally
            {
                // UDPクライアントを閉じる
                udpClient.Close();
            }
        }

        public class Data
        {
            public string Command { get; set; }
        }

        public class Response
        {
            public string response { get; set; }
        }
    }
}