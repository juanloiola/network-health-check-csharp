using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace NetworkHealthCheck
{
    /// <summary>
    /// Verifica hosts (DNS, ping e portas TCP) e registra o resultado.
    /// Uso: dotnet run -- hosts.txt
    /// Cada linha do arquivo: host ou host:porta (ex.: 8.8.8.8, exemplo.com:443).
    /// Linhas vazias e começando com # são ignoradas.
    /// </summary>
    internal static class Program
    {
        private const int TimeoutMs = 2000;

        private static async Task<int> Main(string[] args)
        {
            if (args.Length != 1)
            {
                Console.WriteLine("Uso: NetworkHealthCheck <hosts.txt>");
                return 1;
            }

            var linhas = new List<string> { "host,porta,dns,ping,porta_aberta" };
            foreach (var linha in File.ReadAllLines(args[0]))
            {
                var entrada = linha.Trim();
                if (entrada.Length == 0 || entrada.StartsWith("#"))
                    continue;

                var (host, porta) = ParseEntrada(entrada);
                var dnsOk = await ResolveDnsAsync(host);
                var pingOk = dnsOk && await PingAsync(host);
                var portaOk = porta.HasValue && dnsOk
                              && await PortaAbertaAsync(host, porta.Value);

                Console.WriteLine(
                    $"{host,-30} DNS: {SimNao(dnsOk)}  Ping: {SimNao(pingOk)}"
                    + (porta.HasValue
                        ? $"  Porta {porta}: {SimNao(portaOk)}" : ""));
                linhas.Add(string.Join(",", host,
                    porta?.ToString() ?? "", dnsOk, pingOk,
                    porta.HasValue ? portaOk.ToString() : ""));
            }

            File.WriteAllLines("resultado.csv", linhas);
            Console.WriteLine("Resultado salvo em resultado.csv");
            return 0;
        }

        internal static (string Host, int? Porta) ParseEntrada(string entrada)
        {
            var partes = entrada.Split(':');
            if (partes.Length == 2 && int.TryParse(partes[1], out var porta))
                return (partes[0].Trim(), porta);
            return (entrada, null);
        }

        private static string SimNao(bool valor) => valor ? "OK" : "FALHA";

        private static async Task<bool> ResolveDnsAsync(string host)
        {
            try
            {
                var enderecos = await Dns.GetHostAddressesAsync(host);
                return enderecos.Length > 0;
            }
            catch (SocketException)
            {
                return false;
            }
        }

        private static async Task<bool> PingAsync(string host)
        {
            try
            {
                using var ping = new Ping();
                var resposta = await ping.SendPingAsync(host, TimeoutMs);
                return resposta.Status == IPStatus.Success;
            }
            catch (PingException)
            {
                return false;
            }
        }

        private static async Task<bool> PortaAbertaAsync(string host, int porta)
        {
            try
            {
                using var cliente = new TcpClient();
                var conexao = cliente.ConnectAsync(host, porta);
                var concluida = await Task.WhenAny(
                    conexao, Task.Delay(TimeoutMs));
                return concluida == conexao && cliente.Connected;
            }
            catch (SocketException)
            {
                return false;
            }
        }
    }
}
