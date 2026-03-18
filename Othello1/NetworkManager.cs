using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public class NetworkManager
{
    
    private TcpListener server;
    private TcpClient client;
    private NetworkStream stream;
    private StreamWriter writer;
    private StreamReader reader;


    //intoarce ip-ul
    public static string AflaIp()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }
        return null;
    }

    public async Task StartServer(int port)
    {
        server = new TcpListener(IPAddress.Any, port);
        server.Start();
        client = await server.AcceptTcpClientAsync();

        //dupa conectare
        stream = client.GetStream();
        writer = new StreamWriter(stream) { AutoFlush = true };
        reader = new StreamReader(stream);
    }


    public async Task ConnectToServer(string ip, int port) 
    {
        client = new TcpClient();

      //opreste executia pana conectarea e gata
        await client.ConnectAsync(ip, port);

        stream = client.GetStream();
        writer = new StreamWriter(stream) { AutoFlush = true };
        reader = new StreamReader(stream);
    }


    public async Task<string> ReceiveMove()
    {
        if (reader != null)
            return await reader.ReadLineAsync();
        
        return null;
    }


    public async Task SendMove(int row, int col)
    {
        if (writer != null)
        {
            
            await writer.WriteLineAsync($"{row},{col}");
        }
    }

   
    public async Task TrimiteDimensiune(string config)//pt dialogbox
    {
        await writer.WriteLineAsync(config);
    }

    public async Task<string> PrimesteDimensiune()//pt dialogbox
    {
        if (reader != null)
        {
            return await reader.ReadLineAsync();
        }
        throw new Exception("Eroare: Reader neinitializat");
    }

    public void ElibereazaResurse()
    {
        if (stream != null) stream.Close();
        if(client!=null) client.Close();
        if(writer!=null) writer.Close();
        if (reader!=null) reader.Close();
        
    }

    public async Task<bool> ConnectWithTimeoutAsync(string ip, int port, int time_out)
    {
        Stopwatch watch = Stopwatch.StartNew();
        int delay = 2000;

        while (watch.Elapsed.TotalSeconds < time_out)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync(ip, port);

                //daca se ajunge aici inseamna ca a reusit conexiunea
                stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                watch.Stop();
                return true;
            }
            catch (SocketException)
            {
                //se asteapta putin inainte de a incerca din nou
                await Task.Delay(delay);

            }
        }

        //daca se ajunge aici inseamna ca a expirat timpul de asteptare
        watch.Stop();
        if (client != null)
            client.Close();

        MessageBox.Show("Timpul de conectare a expirat. Asigura-te ca serverul este pornit si incearca din nou.", "Eroare de conexiune", MessageBoxButtons.OK, MessageBoxIcon.Error);

        return false;
    }
}