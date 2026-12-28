---
name: entregar
description: Roda dotnet format, dotnet build e dotnet test no PowerShell e, se os três passarem, faz git add, commit com a mensagem dada e push da branch atual no Git Bash.
argument-hint: "\"mensagem do commit\""
disable-model-invocation: true
---

# Entregar

Mensagem do commit: $ARGUMENTS

## 0. Conferir a mensagem

A mensagem do commit é o texto passado junto com `/entregar`, por exemplo `/entregar "feat: add product entity"`. Tire as aspas das pontas.

Se não veio mensagem nenhuma, **não rode nada**: responda pedindo a mensagem, com o exemplo acima.

## 1. Verificações do .NET (PowerShell)

Na raiz do repositório (onde está o `OrderFlow.slnx`), rode **na ferramenta PowerShell**, uma chamada por comando, nesta ordem:

1. `dotnet format`
2. `dotnet build`
3. `dotnet test`

Depois de cada um, confira `$LASTEXITCODE`: diferente de `0` é erro.

Se um falhar, **pare tudo**: não rode os comandos seguintes nem os de git. Comece a resposta com um aviso claro, por exemplo:

> ❌ **`dotnet build` falhou.** `dotnet test` não foi rodado e nada foi commitado.

Logo depois, mostre só as linhas que importam da saída (erros com arquivo e linha, ou o nome dos testes que falharam e a mensagem de cada um). Diga o que parece ser a causa, mas não corrija nada sem a pessoa pedir.

## 2. Commit e push (Git Bash)

Só se os três comandos acima passaram. Rode **na ferramenta Bash** (Git Bash), uma chamada por comando, nesta ordem:

1. `git add .`
2. `git commit -m "<mensagem>"`, com a mensagem exatamente como a pessoa escreveu
3. `git push origin "$(git branch --show-current)"`, para enviar a branch em que já se está

Antes do commit, rode `git status --short` e confira a lista. Se aparecer algo que parece segredo ou lixo de build (`.env`, `appsettings.*.local.json`, `bin/`, `obj/`, `TestResults/`, chaves, certificados), **pare antes do commit** e pergunte se é para incluir.

Se o commit falhar (por exemplo, nada para commitar) ou o push falhar (por exemplo, a branch remota tem commits que não estão aqui), avise qual comando falhou e mostre o erro. Não use `--force`, `--no-verify` nem `pull` sem a pessoa pedir.

## 3. Resposta final

Se tudo passou, responda curto:

> ✅ Entregue: format, build e test passaram (N testes). Commit `<hash curto>` "<mensagem>" enviado para `origin/<branch>`.

Se o `dotnet format` alterou arquivos, diga quais: eles entraram no commit.
