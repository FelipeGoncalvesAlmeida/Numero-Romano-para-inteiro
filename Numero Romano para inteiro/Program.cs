public class Solution
{
    public int RomanToInt(string s)
    {
        int i = 0;
        int j = 1;

        int resposta = 0;

        while (i < s.Length)
        {
            if (j < s.Length && s[i] == 'I' && s[j] == 'V')
            {
                resposta += 4;
                i += 2;
                j = i + 1;

            } 
            else if (j < s.Length && s[i] == 'I' && s[j] == 'X')
            {
                resposta += 9;
                i += 2;
                j = i + 1;
            }
            else if (j < s.Length && s[i] == 'X' && s[j] == 'L')
            {
                resposta += 40;
                i += 2;
                j = i + 1;
            }
            else if (j < s.Length && s[i] == 'X' && s[j] == 'C')
            {
                resposta += 90;
                i += 2;
                j = i + 1;
            }
            else if (j < s.Length && s[i] == 'C' && s[j] == 'D')
            {
                resposta += 400;
                i += 2;
                j = i + 1;
            }
            else if (j < s.Length && s[i] == 'C' && s[j] == 'M')
            {
                resposta += 900;
                i += 2;
                j = i + 1;
            }
            else
            {

                if (s[i] == 'I')
                {
                    resposta += 1;
                }

                if (s[i] == 'V')
                {
                    resposta += 5;
                }

                if (s[i] == 'X')
                {
                    resposta += 10;
                }

                if (s[i] == 'L')
                {
                    resposta += 50;
                }

                if (s[i] == 'C')
                {
                    resposta += 100;
                }

                if (s[i] == 'D')
                {
                    resposta += 500;
                }

                if (s[i] == 'M')
                {
                    resposta += 1000;
                }
                i += 1;
                j = i + 1;
            }

            
        }

        return resposta;
    }
}

namespace Numero_Romano_para_inteiro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solucao = new Solution();
            int resultado = solucao.RomanToInt("MCMXCIV");
            Console.WriteLine(resultado);
        }
    }
}




// Lista, dicionario, objeto, stack