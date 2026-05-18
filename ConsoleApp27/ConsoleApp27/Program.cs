using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.IO;

class SimpleCharServer
{
    private const string f = "f.txt";

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();

        while (true)
        {
            Console.WriteLine("Ожидание клиента...");
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Клиент подключился");

            // Обрабатываем клиента в отдельном потоке
            Thread clientThread = new Thread(() => HandleClient(client));
            clientThread.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        FileStream fileStream = null;
        NetworkStream stream = null;

        try
        {
            stream = client.GetStream();

            // для дозаписи
            fileStream = new FileStream(f, FileMode.Append, FileAccess.Write, FileShare.Read);

            int b;
            while ((b = stream.ReadByte()) != -1)
            {
                // Записываем байт в файл
                fileStream.WriteByte((byte)b);
                fileStream.Flush();

                // выводим символ в консоль
                Console.Write((char)b);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Одна ошибка и ты ошибся " + ex.Message);
        }
        finally
        {
            // Закрываем ресурсы в обратном порядке
            if (fileStream != null)
                fileStream.Close();

            if (stream != null)
                stream.Close();

            client.Close();
            Console.WriteLine("\nТот самый кто отключился💀💀");
        }
    }
}