namespace webSpider2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nSearch = "d";
            Console.WriteLine("Enter the starting url.");
            string startPage = Console.ReadLine(); // initial webpage for search.
            webPage wikipedia = new webPage(); // initialises the starting webpage.
            wikipedia.url = startPage;

            searchEngine newEngine = new searchEngine(); // initialises the search engine and starts the indexing process.
            newEngine.scour(wikipedia); 

            while (nSearch != "") // cancels the search if the user enters no keyword.
            {
                Console.WriteLine("please enter a keyword for search."); 
                nSearch = Console.ReadLine();
                if (newEngine.keyTable.ContainsKey(nSearch))
                {
                    foreach (webPage p in newEngine.keyTable[nSearch]) // returns every page the keyword appears on.
                    {
                        Console.WriteLine($"Keyword appears on {p.url}");
                    }
                }
                else
                {
                    Console.WriteLine("keyword not found");
                }
            }


        }
    }
}