class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(IsRansomNote("a","b")); //output false
        Console.WriteLine(IsRansomNote("aa", "bb")); //output false
        Console.WriteLine(IsRansomNote("aa", "aab")); //output true
        Console.WriteLine(IsRansomNote("aab", "baa")); //output true
    }
    public static bool IsRansomNote(string ransomNote, string magazine)
    {
        Dictionary<char, int> map = new Dictionary<char, int>();
        foreach (char c in magazine)
        {
            if (map.ContainsKey(c))
            {
                map[c]++;
            }
            else
            {
                map[c] = 1;
            }
        }
        foreach(char c in ransomNote)
        {
            if(!map.ContainsKey(c) || map[c]==0)
            {
                return false; 
            }
            map[c]--;
        }
        return true;
    }
}