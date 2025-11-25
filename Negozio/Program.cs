namespace Negozio
{
    internal class Program
    {
        static void Prodotto(string[] V1, int[] V2, float[] V3)
        {
            for(int i=0; i<V1.Length; i++)
            {
                Console.WriteLine(V1[i]);
            }
            for(int i=0; i<V2.Length; i++)
            {
                Console.WriteLine(V2[i]);
            }
            for(int i=0;i <V3.Length; i++)
            {
                Console.WriteLine(V3[i]);
            }
        }
        static float ValoreTotale(int[] V2,  float[] V3)
        {
            float ValoreTotale = 0;
            for(int i=0; i<V2.Length; i++)
            {
                for(int j=0; j<V3.Length; j++)
                {
                    ValoreTotale = ValoreTotale+(V2[i]*V3[j]);
                }
            }
            return ValoreTotale;
        }
        static bool Quantita(int[] V2, int x)
        {
            for(int i=0;  i<V2.Length; i++)
            {
                if (x < V2[i])
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
        static void Main(string[] args)
        {
            string[] Nomi = { "mele", "pere", "banane", "pesche" };
            int[] Quantità = { 15, 20, 13, 13 };
        }
    }
}
