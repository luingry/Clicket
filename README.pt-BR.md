<p align="center">
  <img src="docs/images/icon.png" width="112" height="112" alt="Ícone do Clicket: um grilo verde cantando" />
</p>

<h1 align="center">Clicket</h1>

<p align="center">
  <strong>Faça uma vez. Repita com uma tecla.</strong><br />
  O Clicket grava seu teclado e mouse e repete tudo exatamente como você fez.
</p>

<p align="center">
  <a href="https://github.com/luingry/Clicket/releases/latest"><img src="https://img.shields.io/github/v/release/luingry/Clicket?style=flat-square&label=release&color=8FD14F" alt="Última versão" /></a>
  <img src="https://img.shields.io/badge/SwissTechKnife-m%C3%B3dulo-E8743C?style=flat-square" alt="Também é um módulo do SwissTechKnife" />
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Windows 10 | 11" />
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/idiomas-Portugu%C3%AAs%20%7C%20English-555?style=flat-square" alt="Português | English" />
  <img src="https://img.shields.io/badge/licen%C3%A7a-MIT-555?style=flat-square" alt="Licença MIT" />
</p>

<p align="center">
  <a href="https://github.com/luingry/Clicket/releases/latest"><b>⬇ Baixar para Windows</b></a>
  &nbsp;·&nbsp;
  <a href="#como-usar">Como usar</a>
  &nbsp;·&nbsp;
  <a href="#módulo-do-swisstechknife">Módulo do SwissTechKnife</a>
  &nbsp;·&nbsp;
  <a href="#para-desenvolvedores">Para desenvolvedores</a>
  &nbsp;·&nbsp;
  <a href="README.md">Read in English</a>
</p>

<p align="center">
  <img src="docs/images/settings-pt-BR.png" width="820" alt="A janela do Clicket em português, com as configurações abertas: idioma, atalhos e opções de gravação" />
</p>

## Por quê

Os mesmos dez cliques, todo dia. O mesmo formulário, o mesmo menu, o mesmo comando no mesmo jogo. Para automatizar, normalmente você teria que aprender a programar.

Com o Clicket, você faz uma vez enquanto ele observa. Depois, uma tecla faz por você.

- **Grava você de forma orgânica.** Teclas, cliques, a roda e o próprio trajeto do mouse, ponto a ponto, com o tempo real entre eles.
- **Reproduz exatamente.** Cada ponto gravado cai no seu horário original (99% em até 0,2 ms nos testes), então arrastos, desenhos e movimentos em jogos saem iguais toda vez.
- **Monta macros passo a passo.** Insira passos de teclado, mouse, texto, atraso, loop, imagem, comando e abrir, e edite qualquer um à direita. Sem programar.
- **Espera o que aparece na tela.** Um bloco Imagem procura uma imagem que você capturou, clica nela se quiser, e só então executa os passos de dentro dele.
- **Ou usa o seu próprio script.** Um passo Script roda PowerShell, e os parâmetros declarados no `param()` viram um formulário de configuração pronto (texto, números, liga/desliga, listas), como a GUI de um script do AutoHotkey.
- **Roda com qualquer atalho.** Qualquer combinação de teclas ou um botão lateral do mouse: uma vez, repetir N vezes, enquanto segurar ou alternar liga/desliga.
- **Não atrapalha.** Um app leve na área de notificação que não faz nada até você apertar um atalho. Uma tecla (Ctrl + Alt + End, por padrão) para todas as macros na hora e solta tudo que ainda estiver pressionado.
- **Painel de macros.** Um painel flutuante com suas macros favoritas que nunca rouba o foco: um clique executa direto na janela em que você está.
- **Fala seu idioma.** Português (Brasil) ou inglês, seguindo o SwissTechKnife automaticamente quando ele está instalado.

> O nome é *click* + *cricket* (grilo): o grilo não para de fazer clique. Suas macros também não.

## Começando

1. Baixe `Clicket-Setup-x.y.z.exe` na [página de versões](https://github.com/luingry/Clicket/releases/latest).
2. Abra o arquivo. A instalação leva poucos segundos e não pede senha de administrador.
3. Clique em **Gravar**, faça alguma coisa, clique em **Parar** e depois em **Executar**.

O instalador ainda não tem assinatura digital, então o Windows pode mostrar um aviso do SmartScreen: escolha **Mais informações** e depois **Executar assim mesmo**.

## Como usar

| Você quer… | Faça assim |
|---|---|
| Gravar uma macro | Clique em **Gravar**, faça as ações e clique em **Parar**. Para gravar de qualquer lugar, escolha um atalho de gravação nas Configurações (vem vazio, para não conflitar com seus outros apps) |
| Clicar o mais rápido possível | Cliques e teclas são instantâneos por padrão, como no AutoHotkey; ajuste **Tempo pressionado** no passo se um jogo precisar perceber o toque |
| Excluir uma macro | Passe o mouse sobre ela na lista e clique duas vezes na lixeira |
| Montar à mão | Clique em **Nova** e nos blocos de **Inserir**: cada passo entra depois do selecionado |
| Dar um atalho | Clique no campo **Atalho** e pressione as teclas (botão lateral do mouse também vale) |
| Testar | Clique em **Executar**: começa após 3 segundos, para dar tempo de ir para a janela de destino |
| Repetir uma parte | Selecione os passos e clique no botão de loop acima da lista |
| Ver o que uma macro fez | Clique no botão de relógio ao lado de **Executar**: uma janelinha mostra os últimos 60 segundos de execução, passo a passo, ao vivo |
| Esperar uma imagem | Insira **Imagem**, capture com **Capturar da tela** ou **Colar** (o que estiver no Ctrl + C), limite a busca a uma parte da tela com **Selecionar área** se quiser, ajuste o threshold com **Testar agora** e coloque dentro do bloco o que deve rodar quando ela aparecer |
| Parar tudo | **Ctrl + Alt + End**, de qualquer lugar |
| Mover ou editar passos | **Alt + ↑ / ↓** move, **Ctrl + D** duplica, **Del** exclui, **Ctrl + Z** desfaz, **Ctrl + C / V** copia passos entre macros |
| Compartilhar uma macro | **⋯ → Exportar** salva um arquivo `.clicket`; **Importar**, à esquerda, lê um, desativado e sem atalho; se ele executa programas, você vê antes o que será executado |

## Módulo do SwissTechKnife

O Clicket também é um módulo do [SwissTechKnife](https://github.com/luingry/SwissTechKnife), o app que reúne pequenas ferramentas para Windows. Abra o SwissTechKnife → **Módulos** → **Clicket** → **Instalar**. Ele roda dentro do SwissTechKnife, que passa a iniciá-lo com o Windows e a mostrar o ícone na área de notificação.

## Onde ficam seus dados

Macros e configurações ficam em `%APPDATA%\Clicket`, ou na pasta de dados do módulo, no SwissTechKnife. Nada do que você grava sai do seu computador.

- O Clicket observa teclado e mouse só para reconhecer os atalhos e, enquanto você grava, para capturar o que você faz.
- O que você digita durante uma gravação fica salvo na macro, então **não grave senhas**.
- Passos de imagem olham a tela só enquanto rodam, em memória. Só a imagem que você capturou fica salva na macro.

## Requisitos

Windows 10 ou 11. O .NET Framework 4.8 já faz parte do Windows.

## Para desenvolvedores

Veja a seção [For developers](README.md#for-developers) do README em inglês.

## Licença

[MIT](LICENSE) © luingry
