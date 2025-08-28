public class Program
{
    public static void Main(string[] args)
    {
        string[,] tabuleiro = new string[3, 3];
        int posicaoLinha, posicaoColuna, qtddJogadas = 1;
        char jogadorDaVez = "X" ;
        bool deuCerto;


        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                tabuleiro[i, j] = " ";
            }
        }

        Console.WriteLine("   |   |   |");
        Console.WriteLine("---+---+---");
        Console.WriteLine("   |   |   |");
        Console.WriteLine("---+---+---");
        Console.WriteLine("   |   |   |");

        do
        {
            Console.WriteLine("Quem começa ? digite 'X' ou 'O' ");
            jogadorDaVez = char.Parse(Console.ReadLine());
            if (jogadorDaVez != 'X' && jogadorDaVez != '0')
            {
                Console.WriteLine(" jogador invalido, tente novamente.");
            }
    
        }while (jogadorDaVez != 'X' && jogadorDaVez != '0');

        do
        {

            Console.WriteLine(" jogador {0}, escolha  a linha: ", jogadorDaVez);
            posicaoLinha = int.Parse(Console.ReadLine()) - 1;

            Console.WriteLine(" jogador {0}, escolha  a coluna: ", jogadorDaVez);
            posicaoColuna = int.Parse(Console.ReadLine()) - 1;

            if(posicaoLinha >= 3 || posicaoColuna >= 3 || posicaoLinha < 0 || posicaoColuna < 0)
            {
                Console.WriteLine("posicao invalida,tente novamente.");
            }
            else  
            {
                if (tabuleiro[posicaoLinha, posicaoColuna] == "")
                {
                    tabuleiro[posicaoLinha, posicaoColuna] = jogadorDaVez;
                    if(jogadorDaVez == "X")
                    {
                        jogadorDaVez = "O";
                    }
                    else
                    {
                        jogadorDaVez = "X";
                    }


                        qtddJogadas++;

                    Console.WriteLine(" {0}  | {1}  | {2} |", tabuleiro[0, 0], tabuleiro[0, 1], tabuleiro[0, 2]);
                    Console.WriteLine("----+---+---");
                    Console.WriteLine(" {0}  | {1} |  {2} |", tabuleiro[1, 0], tabuleiro[1, 1], tabuleiro[1, 2]);
                    Console.WriteLine("---+---+---");
                    Console.WriteLine(" {0}  | {1}  | {2} |", tabuleiro[2, 0], tabuleiro[2, 1], tabuleiro[2, 2]);

                }

                else
                {
                    Console.WriteLine("posicao ja esta ocupada. escolha outra!");
                }
            }

           

        } while (qtddJogadas <= 9);
    }






}

