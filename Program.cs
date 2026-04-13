/*
Heurísticas de Nielsen aplicadas:

#5 - Prevenção de Erros:
Ações críticas (como "Formatar Unidade" e "Reiniciar Servidor")
exigem confirmação dupla antes de executar.

#6 - Reconhecimento em vez de Recordação:
Menu fixo de comandos exibido o tempo todo, evitando que o usuário
tenha que memorizar comandos.

#10 - Ajuda e Documentação:
Comando "help" ou "?" mostra explicação de cada função sem sair do fluxo.

Extras avaliados:
- UX Writing: mensagens claras e explicativas
- Gestão de cores:
  Verde = sucesso
  Amarelo = atenção
  Vermelho = perigo
- Resiliência: tratamento de entradas inválidas
*/

using System;
using System.Text.RegularExpressions;
using System.Net.NetworkInformation; // <-- ADICIONADO

class Program
{
    static void Main()
    {
        while (true)
        {
            MostrarMenu();
            Console.Write("\nDigite um comando: ");
            string comando = Console.ReadLine()?.ToLower() ?? "";

            switch (comando)
            {
                case "1":
                case "ping":
                    ExecutarPing();
                    break;

                case "2":
                case "reiniciar":
                    ReiniciarServidor();
                    break;

                case "3":
                case "formatar":
                    FormatarUnidade();
                    break;

                case "help":
                case "?":
                    MostrarAjuda();
                    break;

                case "sair":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nEncerrando sistema...");
                    Console.ResetColor();
                    return;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nComando não reconhecido. Digite 'help' para ver as opções.");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void MostrarMenu()
    {
        //Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Console de Diagnóstico de Rede ===");
        Console.ResetColor();

        Console.WriteLine("\nComandos disponíveis:");
        Console.WriteLine("[1] Pingar IP");
        Console.WriteLine("[2] Reiniciar Servidor");
        Console.WriteLine("[3] Formatar Unidade");
        Console.WriteLine("[help ou ?] Ajuda");
        Console.WriteLine("[sair] Encerrar");

        Console.WriteLine("\n--------------------------------------");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Dica: você pode digitar o número ou o nome do comando.");
        Console.ResetColor();
    }

    static void MostrarAjuda()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n=== AJUDA ===");
        Console.ResetColor();

        Console.WriteLine("Pingar IP: Testa a conexão com um IP ou domínio (ex: 192.168.0.1 ou www.google.com).");
        Console.WriteLine("Reiniciar Servidor: Reinicia o servidor com confirmação.");
        Console.WriteLine("Formatar Unidade: Apaga TODOS os dados (ação crítica!).");
        Console.WriteLine("Você pode digitar 'sair' para encerrar o sistema.");
    }

    static void ExecutarPing()
    {
        Console.Write("\nDigite o IP ou domínio (ex: 192.168.0.1 ou www.google.com): ");
        string destino = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(destino))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nEntrada vazia! Digite um IP ou domínio válido.");
            Console.ResetColor();
            return;
        }

        try
        {
            Ping ping = new Ping();

            Console.WriteLine("\nEnviando pacotes...");

            PingReply reply = ping.Send(destino);

            if (reply.Status == IPStatus.Success)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nResposta de {reply.Address}");
                Console.WriteLine($"Tempo = {reply.RoundtripTime}ms");
                Console.WriteLine("Status: Conectado com sucesso!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nNão foi possível alcançar o destino.");
                Console.WriteLine("Verifique se o IP/domínio está correto.");
                Console.ResetColor();
            }
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nErro ao tentar pingar o endereço.");
            Console.WriteLine("Formato esperado:");
            Console.WriteLine("IP: xxx.xxx.xxx.xxx");
            Console.WriteLine("Domínio: www.exemplo.com");
            Console.ResetColor();
        }
    }

    static void ReiniciarServidor()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\nVocê está prestes a REINICIAR o servidor.");
    Console.Write("Deseja continuar? (s/n): ");
    Console.ResetColor();

    string confirmacao = Console.ReadLine()?.ToLower() ?? "";

    if (confirmacao == "s")
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nReiniciando servidor...");
        Console.ResetColor();

        System.Threading.Thread.Sleep(2000); // ⏳ pausa de 2 segundos

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Servidor reiniciado com sucesso!");
        Console.ResetColor();
    }
    else
    {
        Console.WriteLine("\nOperação cancelada.");
    }
}

    static void FormatarUnidade()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n⚠ ATENÇÃO: FORMATAÇÃO APAGARÁ TODOS OS DADOS ⚠");
        Console.Write("Digite 'CONFIRMAR' para continuar: ");
        Console.ResetColor();

        string confirmacao = Console.ReadLine() ?? "";

        if (confirmacao == "CONFIRMAR")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nFormatando unidade...");
            Console.WriteLine("Todos os dados foram apagados!");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("\nOperação cancelada com segurança.");
        }
    }

    static bool ValidarIP(string ip)
    {
        string padrao = @"^(\d{1,3}\.){3}\d{1,3}$";
        return Regex.IsMatch(ip, padrao);
    }
}