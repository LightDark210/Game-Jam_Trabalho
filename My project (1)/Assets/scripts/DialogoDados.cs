using System;

// Estrutura do JSON. Os nomes dos campos têm de ser iguais aos do ficheiro .json
[Serializable]
public class DialogoEscolha
{
    public string texto;      // texto do botão
    public string proximo;    // id do próximo nó ("fim" = termina)
    public string mudarCena;  // (opcional) nome da cena a carregar ao escolher
}

[Serializable]
public class DialogoNo
{
    public string id;         // identificador (só preciso se for referenciado por "proximo")
    public string personagem; // nome mostrado na caixa do nome
    public string texto;      // fala
    public string proximo;    // vazio = nó seguinte da lista | "fim" = termina | id = salta para esse nó
    public string mudarCena;  // (opcional) cena a carregar depois de o jogador clicar neste nó
    public DialogoEscolha[] escolhas; // (opcional) se existir, mostra botões
}

[Serializable]
public class DialogoDados
{
    public DialogoNo[] nos;
}