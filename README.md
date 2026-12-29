# Network Health Check (C#)

Projeto de estudo: ferramenta de linha de comando que verifica uma lista de
hosts — resolução DNS, ping e porta TCP aberta — e salva o resultado em
`resultado.csv`.

É o tipo de checagem que faço no suporte quando um serviço "caiu": o nome
resolve? O host responde? A porta está aberta? Aqui isso vira um comando só.

## Como executar

Requer .NET SDK 6+.

```bash
dotnet new console -o . --force   # apenas na primeira vez, se não houver .csproj
dotnet run -- hosts-exemplo.txt
```

Formato do arquivo de hosts (um por linha, `#` comenta):

```text
8.8.8.8
1.1.1.1:53
exemplo.com:443
```

> Observação: alguns hosts bloqueiam ping (ICMP) mesmo estando no ar. Por isso
> o relatório separa DNS, ping e porta em vez de um único "online/offline".

## O que pratiquei

- `async`/`await` com timeout (`Task.WhenAny` + `Task.Delay`)
- DNS (`System.Net.Dns`), ICMP (`Ping`) e TCP (`TcpClient`)
- Leitura/escrita de arquivos e tratamento de exceções de rede

## Próximos passos

- [ ] Rodar as checagens em paralelo com limite de concorrência
- [ ] Histórico em SQLite e alerta quando um host cair
- [ ] Testes unitários do parser de entrada
