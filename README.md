# HS ParkControl

Sistema desktop de controle de estacionamento desenvolvido em **C# (.NET 11)** com **Windows Forms** e **SQLite**.

## Funcionalidades

- **Login e contas isoladas:** cadastro e autenticação com hash PBKDF2-SHA256 (`usuarios.db`). Cada conta possui um banco de dados SQLite exclusivo (`garagem_<id>.db`) salvo em `%LocalAppData%\HS ParkControl\`.
- **Visão Geral (Dashboard):** indicadores de vagas livres, veículos no pátio, saídas do dia e caixa do dia, com busca em tempo real e saída rápida.
- **Entradas e Saídas:** registro de veículos (Carro, Moto, Caminhonete) com cálculo automático de tarifa e tolerância configurável.
- **Mapa de Vagas:** grade interativa diferenciando vagas livres, ocupadas por avulsos e reservadas por mensalistas.
- **Mensalistas:** cadastro completo com vaga fixa reservada, **edição**, renovação (`+30d`), exclusão e isenção automática (`R$ 0,00`) na saída quando em dia.
- **Histórico e Comprovantes:** busca em tempo real, reemissão de recibo, **impressão direta** e exportação em `.txt`.
- **Fechamento do Dia / Relatório:** resumo por forma de pagamento por data com impressão direta e exportação em `.txt` e `.csv` (compatível com Excel).
- **Configurações e Backup:** ajuste de capacidade/tarifas e **backup/restauração** do banco `.db` da conta com validação automática.
- **Trocar Conta:** botão para voltar à tela de login sem fechar o aplicativo.

## Tecnologias

- C# / `.NET 11` (`net11.0-windows`)
- Windows Forms
- `Microsoft.Data.Sqlite` (SQLite)

## Como executar no Visual Studio

1. Abra `HS ParkControl.slnx` no Visual Studio.
2. Aguarde a restauração do pacote `Microsoft.Data.Sqlite`.
3. Pressione **F5** para compilar e executar.

## Como gerar o executável (`.exe`)

Execute o arquivo **`gerar_executavel.bat`** (dois cliques). Ele gera a versão pronta para teste na pasta `publish\`.
