public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result = new Dictionary<string , List<string>>();
        foreach(string word in strs){
            int [] count = new int[26];
            foreach(char c in word) {
                count[c - 'a']++;
            }
            string key = string.Join('#', count);

            if (!result.ContainsKey(key)) result[key] = new List<string>();
            result[key].Add(word);

           
        }
         return new List<List<string>>(result.Values);
        

       
        
    }
}
