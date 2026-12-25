# PhotoFace – Calradia

Projeto de mod para **Mount & Blade II: Bannerlord 1.2.12**.

## Objetivo

Transformar fotografias de referência (frontal, perfil e 3/4) em uma base de aparência ajustável para personagens do Bannerlord, incluindo protagonista, heróis e NPCs.

O projeto será desenvolvido em módulos. A primeira entrega é somente o **Core**, responsável pela inicialização do mod e pela estrutura inicial dos serviços.

## Estado atual

- [x] Repositório e estrutura inicial
- [x] Módulo Core (esqueleto)
- [ ] Validar compilação contra as DLLs da instalação 1.2.12
- [ ] Interface de configuração
- [ ] Editor de aparência
- [ ] Perfis faciais
- [ ] Importação e análise de fotografias
- [ ] Integração para editar heróis/NPCs

> **Aviso:** esta versão ainda não converte fotos em rostos e não deve ser considerada um mod funcional completo. A compatibilidade final depende de compilar e testar contra os assemblies exatos da versão instalada.

## Requisitos para compilar

- Windows
- Visual Studio 2022 (workload **Desenvolvimento para desktop com .NET**)
- .NET Framework 4.7.2 Developer Pack
- Mount & Blade II: Bannerlord 1.2.12 instalado

## Compilação

Abra `src/PhotoFace.Calradia.csproj` no Visual Studio. Confira se `BannerlordDir` aponta para a pasta correta do jogo e compile em **Release / x64**.

Por padrão, o projeto procura as DLLs em:

`$(BannerlordDir)\bin\Win64_Shipping_Client`

A saída é direcionada para:

`Modules\PhotoFaceCalradia\bin\Win64_Shipping_Client`

## Instalação

A pasta do módulo deve ficar em:

`Mount & Blade II Bannerlord\Modules\PhotoFaceCalradia\`

Ative **PhotoFace - Calradia** no launcher. Se o módulo não aparecer ou falhar ao carregar, confira primeiro as dependências e o caminho das DLLs.

## Princípios técnicos

O sistema deverá mapear estimativas faciais para os parâmetros e controles de FaceGen realmente disponíveis no Bannerlord. Não será feita uma conversão arbitrária de imagem para malha 3D. A semelhança dependerá da qualidade das fotos, dos parâmetros acessíveis e da validação no jogo.
