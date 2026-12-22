<p align="center">
  <img src="docs/logo.png" alt="HS ParkControl" width="160" />
</p>

<h1 align="center">HS ParkControl</h1>

<p align="center">
  Sistema desktop de controle de estacionamento desenvolvido em <strong>C# (.NET 11)</strong> com <strong>Windows Forms</strong> e <strong>SQLite</strong>.
</p>

## Funcionalidades

- **Login e contas isoladas:** cadastro e autenticação com hash PBKDF2-SHA256. Cada conta possui seu próprio banco de dados SQLite exclusivo.
- **Visão Geral (Dashboard):** indicadores de vagas livres, veículos no pátio, saídas do dia e caixa do dia, com busca em tempo real e saída rápida.
- **Entradas e Saídas:** registro de veículos (Carro, Moto e Caminhonete) com cálculo automático de tarifa e tolerância configurável.
- **Mapa de Vagas:** grade interativa diferenciando vagas livres, ocupadas por avulsos e reservadas por mensalistas.
- **Mensalistas:** cadastro completo com vaga fixa reservada, **edição**, renovação (`+30d`), exclusão e isenção automática (`R$ 0,00`) na saída quando em dia.
- **Histórico e Comprovantes:** busca em tempo real, reemissão de recibo, **impressão direta** e exportação em `.txt`.
- **Fechamento do Dia / Relatório:** resumo por forma de pagamento por data com impressão direta e exportação em `.txt` e `.csv` (compatível com Excel).
- **Configurações e Backup:** ajuste de capacidade/tarifas e **backup/restauração** do banco `.db` da conta com validação automática.
- **Trocar Conta:** botão para voltar à tela de login sem fechar o aplicativo.

## Como usar

**Pelo executável (Windows 10 ou 11, 64 bits)**

1. Baixe o arquivo `.exe` mais recente na página de **Releases**.
2. Execute o instalador `HS-ParkControl-Setup-1.0.0.exe`. Não é preciso instalar o .NET.
3. No primeiro acesso, crie sua conta (usuário e senha).

Como o programa não tem assinatura digital, o Windows pode mostrar o aviso do SmartScreen. Clique em **"Mais informações"** e depois em **"Executar assim mesmo"**.

**Pelo código-fonte**

1. Instale o Visual Studio com a carga de trabalho de desenvolvimento para desktop com .NET e o SDK do .NET 11.
2. Abra o arquivo `.slnx` e execute o projeto (**F5**).

Os dados ficam na pasta `%LocalAppData%\HS ParkControl`, no próprio computador do usuário. Não existe usuário nem senha padrão: cada conta é criada por você e possui um banco de dados isolado.

## Próximos passos

- Uso em várias máquinas com banco de dados compartilhado
- Envio de comprovante pelo WhatsApp
- Relatório mensal consolidado com gráficos
- Controle de acesso por perfil (administrador e operador)

## Autor

**Henrique Santana**

- GitHub: `@HenriqueeSantana`
