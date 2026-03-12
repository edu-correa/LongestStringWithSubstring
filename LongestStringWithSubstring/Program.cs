public class Program
{
    public static void Main (string[] args)
    {
        Console.WriteLine(LengthOfLongestSubstring("iuonzyzlclfudgrr"));
    }

    public static int LengthOfLongestSubstring(string s)
    {
        var textoSeparado = s.ToCharArray();
        List<char> maior = new();
        List<char> temp = new();
        for (int i = 0; i < textoSeparado.Length; i++)
        {
            var encontrou = temp.IndexOf(textoSeparado[i]);
            if (encontrou == -1)
            {
                temp.Add(textoSeparado[i]);
            }
            else if (encontrou == 0)
            {
                temp.RemoveAt(encontrou);
                temp.Add(textoSeparado[i]);
            }
            else
            {
                if (temp.Count() > maior.Count())
                {
                    maior = new List<char>(temp);
                    temp = temp.Skip(encontrou + 1).ToList();
                    temp.Add(textoSeparado[i]);
                } else
                {
                    temp = temp.Skip(encontrou + 1).ToList();
                    temp.Add(textoSeparado[i]);
                }
            }

            if (textoSeparado.Length - 1 == i && temp.Count() > maior.Count())
                maior = new List<char>(temp);
        }
        return maior.Count();
    }
}