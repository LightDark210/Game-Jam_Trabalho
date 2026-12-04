using System;

// Estrutura do JSON. Os nomes dos campos t�m de ser iguais aos do ficheiro .json
[Serializable]
public class DialogoEscolha
{
    public string texto;      // texto do bot�o
    public string proximo;    // id do pr�ximo n� ("fim" = termina)
    public string mudarCena;  // (opcional) nome da cena a carregar ao escolher
}

[Serializable]
public class DialogoNo
{
    public string id;         // identificador (s� preciso se for referenciado por "proximo")
    public string personagem; // nome mostrado na caixa do nome
    public string texto;      // fala
    public string proximo;    // vazio = n� seguinte da lista | "fim" = termina | id = salta para esse n�
    public string mudarCena;  // (opcional) cena a carregar depois de o jogador clicar neste n�
    public DialogoEscolha[] escolhas; // (opcional) se existir, mostra bot�es
    public string sprite;          // sprite ao centro (ex: "daniel")
    public string spriteEsquerda;  // sprite à esquerda (ex: "daniel")
    public string spriteDireita;    // sprite à direita (ex: "rem")
}

[Serializable]
public class DialogoDados
{
    public DialogoNo[] nos;
}