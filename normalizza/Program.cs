namespace normalizza
{
    internal class Program
    {
        static float[] Normalizza(int[] m)
        { 
            float [] mN = new float[m.Length];
            
            for (int i = 0; i < m.Length; i++)
            {
                if(m[i] == 0)
                {
                    mN[i]= (m[i] * 2 + m[i + 1]) / 3;
                }
                else if (m[i] == m.Length-1)
                {
                    mN[i] = (m[i] * 2 + m[i - 1]) / 3;
                }
                else
                {
                    mN[i] = (m[i] + m[i + 1] + m[i - 1]) / 3;
                }
            }
            return mN[];
        }           
        static void Main(string[] args)
        {
            
        }
    }
}
