namespace esercizio3stringFunzioni
{
    internal class Program
    {
        static string es3(string frase)
        {
            string[] parole = frase.Split(' ');

            for(int i = 0; i < parole.Length; i++)
            {
                char[] lettere = parole[i].ToCharArray();
                lettere[0] = char.ToUpper(lettere[0]);

                for (int j = 1; j < lettere.Length; j++)
                {
                    lettere[j] = char.ToLower(lettere[j]);
                }

                parole[i] = new string(lettere);
            }
            
            string fraseFinale = string.Join(" ", parole);
            return fraseFinale;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dimmi una frase");
            string frase = Convert.ToString(Console.ReadLine());

            Console.WriteLine(es3(frase));
        }
    }
}
