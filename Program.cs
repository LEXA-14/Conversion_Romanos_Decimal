namespace Conversion_Romanos_Decimal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("------Conversor de numeros Romanos a Decimal------");
            Console.WriteLine();

            Console.WriteLine("Ingrese Numero Romano: ");
            string? NRomano = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(NRomano))
            {
                Console.WriteLine("Entrada no puede ser vacia, ingrese un numero");
            }

            int resultado = Romano_Decimal(NRomano);
            Console.WriteLine();
            Console.WriteLine($"Numero decimal de {NRomano.ToUpper()} es igual a {resultado}");

           
        }

        static int ValorNumerico(Char c)
        {
            Char R = Char.ToUpper(c);
            switch (R)
            {
                case 'I':return 1;   

                case 'V':return 5;
                   
                case 'X':return 10;   

                case 'L':return 50;   

                case 'C':return 100;  

                case 'D':return 500;
                   
                case 'M':return 1000;
                   
                default:Console.WriteLine("Numero no valido");
                    return -1;


            }
        }

        static int Romano_Decimal(string romano)
        {
            int total = 0;
            int i = 0;

            while (i < romano.Length)
            {
                int valorActual = ValorNumerico(romano[i]);

                if (valorActual == -1)
                {
                    throw new ArgumentException($"Caracter invalido: {romano[i]}");
                }

                if (i + 1 < romano.Length)
                {
                    int valorSiguiente = ValorNumerico(romano[i+1]);

                    if (valorSiguiente == -1)
                    {
                        throw new ArgumentException($"Caracter siguiente invalido: {romano[i + 1]}");
                    }

                    if (valorActual < valorSiguiente)
                    {
                        total += valorSiguiente - valorActual;
                        i += 2;
                        continue;
                    }
                }
                total += valorActual;
                i++;
            }
            return total;

        }
    }
}
