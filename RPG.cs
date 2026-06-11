// ATIVIDADE 01

Console.WriteLine("Digite o nome do seu personagem:");
string nome = Console.ReadLine();

Console.WriteLine("Olá " + nome + ", sua jornada de 100 horas no mundo de C# começou. Boa sorte!");


// ATIVIDADE 02

Console.WriteLine("Digite a pontuação da primeira missão:");
int missao1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite a pontuação da segunda missão:");
int missao2 = Convert.ToInt32(Console.ReadLine());

int totalPontuacao = missao1 + missao2;

Console.WriteLine("Pontuação total acumulada: " + totalPontuacao);


// ATIVIDADE 03

Console.WriteLine("Digite o preço da poção:");
double precoPocao = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite a quantidade de poções:");
int quantidadePocoes = Convert.ToInt32(Console.ReadLine());

double totalCompra = precoPocao * quantidadePocoes;

Console.WriteLine("Valor total da compra: " + totalCompra + " moedas de ouro");


// ATIVIDADE 04

Console.WriteLine("Digite a distância em metros:");
int metros = Convert.ToInt32(Console.ReadLine());

int pixels = metros * 64;

Console.WriteLine("Valor convertido em pixels: " + pixels);


// ATIVIDADE 05

Console.WriteLine("Digite o XP da primeira partida:");
int xp1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o XP da segunda partida:");
int xp2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o XP da terceira partida:");
int xp3 = Convert.ToInt32(Console.ReadLine());

int mediaXp = (xp1 + xp2 + xp3) / 3;

Console.WriteLine("A média de XP é: " + mediaXp);


// ATIVIDADE 06

Console.WriteLine("Digite a temperatura em Celsius:");
int celsius = Convert.ToInt32(Console.ReadLine());

int fahrenheit = (celsius * 18 / 10) + 32;

Console.WriteLine("Temperatura em Fahrenheit: " + fahrenheit);


// ATIVIDADE 07

Console.WriteLine("Digite o ID da skin:");
int idSkin = Convert.ToInt32(Console.ReadLine());

int antecessor = idSkin - 1;
int sucessor = idSkin + 1;

Console.WriteLine("ID antecessor: " + antecessor);
Console.WriteLine("ID sucessor: " + sucessor);


// ATIVIDADE 08

Console.WriteLine("Digite o HP atual:");
int hpAtual = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o HP máximo:");
int hpMaximo = Convert.ToInt32(Console.ReadLine());

int porcentagemHp = (hpAtual * 100) / hpMaximo;

if (porcentagemHp < 20)
{
    Console.WriteLine("ALERTA: Vida Crítica! Use uma poção!");
}
else
{
    Console.WriteLine("HP Estável");
}


// ATIVIDADE 09

Console.WriteLine("Digite sua idade:");
int idade = Convert.ToInt32(Console.ReadLine());

if (idade >= 18)
{
    Console.WriteLine("Autorizado");
}
else
{
    Console.WriteLine("Não Autorizado");
}


// ATIVIDADE 10

Console.WriteLine("Digite as eliminações do Time Alpha:");
int alpha = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite as eliminações do Time Omega:");
int omega = Convert.ToInt32(Console.ReadLine());

if (alpha > omega)
{
    Console.WriteLine("Time Alpha venceu!");
}
else if (omega > alpha)
{
    Console.WriteLine("Time Omega venceu!");
}
else
{
    Console.WriteLine("Empate!");
}


// ATIVIDADE 11

Console.WriteLine("Digite o ID do jogador:");
int id = Convert.ToInt32(Console.ReadLine());

if (id % 2 == 0)
{
    Console.WriteLine("Magos do Alvorecer");
}
else
{
    Console.WriteLine("Guerreiros da Noite");
}


// ATIVIDADE 12

Console.WriteLine("Digite o usuário:");
string usuario = Console.ReadLine();

Console.WriteLine("Digite a senha:");
string senha = Console.ReadLine();

if (usuario == "godmode" && senha == "666")
{
    Console.WriteLine("Trapaça Ativada: Modo Imortal Habilitado");
}
else
{
    Console.WriteLine("Código Inválido");
}


// ATIVIDADE 13

Console.WriteLine("Digite o peso da mochila:");
double peso = Convert.ToDouble(Console.ReadLine());

if (peso <= 50)
{
    Console.WriteLine("Personagem consegue correr normalmente");
}
else
{
    Console.WriteLine("Sobrecarga de peso");
}


// ATIVIDADE 14

Console.WriteLine("Digite o MMR:");
int mmr = Convert.ToInt32(Console.ReadLine());

if (mmr < 1000)
{
    Console.WriteLine("Rank Bronze");
}
else if (mmr <= 2000)
{
    Console.WriteLine("Rank Prata");
}
else
{
    Console.WriteLine("Rank Ouro");
}


// ATIVIDADE 15

for (int i = 1; i <= 50; i++)
{
    Console.WriteLine("Inimigo #" + i + " gerado");
}


// ATIVIDADE 16

for (int i = 2; i <= 100; i += 2)
{
    Console.WriteLine(i);
}


// ATIVIDADE 17

for (int i = 10; i >= 0; i--)
{
    Console.WriteLine(i);
}

Console.WriteLine("FIGHT! COMEÇOU O ROUND!");


// ATIVIDADE 18

int totalMoedas = 0;

for (int i = 1; i <= 7; i++)
{
    Console.WriteLine("Digite as moedas do dia " + i + ":");
    int moedas = Convert.ToInt32(Console.ReadLine());

    totalMoedas += moedas;
}

Console.WriteLine("Total arrecadado: " + totalMoedas);


// ATIVIDADE 19

Console.WriteLine("Digite o dano base:");
int dano = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(dano + " x " + i + " = " + (dano * i));
}


// ATIVIDADE 20

string palavra = "";

while (palavra != "ABRACADABRA")
{
    Console.WriteLine("Digite a palavra-chave:");
    palavra = Console.ReadLine();
}

Console.WriteLine("Baú destravado!");


// ATIVIDADE 21

Console.WriteLine("Quantas salas terá a dungeon?");
int salas = Convert.ToInt32(Console.ReadLine());

int somaDificuldade = 0;

for (int i = 1; i <= salas; i++)
{
    Console.WriteLine("Digite a dificuldade da sala " + i + ":");
    int dificuldade = Convert.ToInt32(Console.ReadLine());

    somaDificuldade += dificuldade;
}

int mediaDificuldade = somaDificuldade / salas;

Console.WriteLine("Média da dungeon: " + mediaDificuldade);


// ATIVIDADE 22

int lootComum = 0;
int lootRaro = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite a raridade:");
    int raridade = Convert.ToInt32(Console.ReadLine());

    if (raridade < 50)
    {
        lootComum++;
    }
    else
    {
        lootRaro++;
    }
}

Console.WriteLine("Loot Comum: " + lootComum);
Console.WriteLine("Loot Raro: " + lootRaro);


// ATIVIDADE 23

int maiorPontuacao = 0;
int pontos = -1;

while (pontos != 0)
{
    Console.WriteLine("Digite a pontuação:");
    pontos = Convert.ToInt32(Console.ReadLine());

    if (pontos > maiorPontuacao)
    {
        maiorPontuacao = pontos;
    }
}

Console.WriteLine("Maior pontuação: " + maiorPontuacao);


// ATIVIDADE 24

int mana = 1000;

while (mana > 0)
{
    Console.WriteLine("Digite o gasto de mana:");
    int gasto = Convert.ToInt32(Console.ReadLine());

    mana -= gasto;

    Console.WriteLine("Mana restante: " + mana);
}

Console.WriteLine("Mana Esgotada! Recarregue.");


// ATIVIDADE 25

int totalKills = 0;
int maiorKills = 0;
string mvp = "";

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Digite o nome do jogador:");
    string jogador = Console.ReadLine();

    Console.WriteLine("Digite os kills:");
    int kills = Convert.ToInt32(Console.ReadLine());

    totalKills += kills;

    if (kills > maiorKills)
    {
        maiorKills = kills;
        mvp = jogador;
    }
}

Console.WriteLine("Total de kills do clã: " + totalKills);
Console.WriteLine("MVP da rodada: " + mvp);