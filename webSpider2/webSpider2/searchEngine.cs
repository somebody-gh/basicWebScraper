using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace webSpider2
{
    internal class searchEngine
    {
        // a table of the keywords, and webpages associated with that keyword.
        public Dictionary<string, List<webPage>> keyTable = new Dictionary<string, List<webPage>>();

        List<string> allURL = new List<string>(); // initialises the target url as a string.

        public string fixUrl(webPage p, string link) //normalises the url 
        {
            link = Regex.Replace(link, "\\?.*$", ""); 

            if (link.StartsWith("//"))
            {
                return p.getProtocol() + link;
            }

            if (link.StartsWith("/"))
            {
                return p.getDomain() + link;
            }

            else
            {
                return p.getDomain() + p.getPath() + link;
            }

            return link;
        }

        public void scour(webPage p) // recursively called to extract keywords and links from a webpage.
        {
            try
            {
                getHTML(p);
            }
            catch (Exception e) // handles when the engine fails to access the url.
            {
                Console.WriteLine($"failed to index url {e.Message} {p.url}");
                return;
            }
            string tHTML = p.allHTML;
            
            
            if(allURL.Contains(p.url)) // checks if the target url has already been indexed.
            {
                Console.WriteLine($"Already indexed {p.url}");
                return;
            }
            allURL.Add(p.url);
            foreach (Match m in Regex.Matches(tHTML, "<[aA][^>]+href\\s*=\\s*\"([^\"]*)")) // identifies all links to other webpages present in the scoured webpage.
            {
                string link = fixUrl(p, m.Groups[1].Value); // normalises the link and adds it to the webpage's "links" attribute.
                p.links.Add(link);
                Console.WriteLine(link); 
                webPage newP = new webPage(); // initialises a new webpage with the new link as it's url.
                newP.url = link;

                if (allURL.Count < 100) // the limit on how many webpages the spider can index.
                {
                    scour(newP); // if the total number of webpages indexed does not exceed the limit, calls the scour subprogram.
                }
               

            }
            foreach (Match m in Regex.Matches(tHTML, "[a-zA-Z]{3,}")) // specifies the conditions for a "keyword". currently just alphabetical strings of 3+ characters.
            {
                string newKey = m.Groups[0].Value;
               
                if (!p.keywords.Contains(newKey)){ // ensures the same keyword is not indexed twice for a given page.
                    p.keywords.Add(newKey);
                    if (!keyTable.ContainsKey(newKey)) // adds a keyword to the key table if not already present.
                    {
                        List<webPage> nLst = new List<webPage>();
                        keyTable.Add(newKey, nLst);
                        Console.WriteLine($"Adding {newKey} to index for {p.url}");
                    }
                    keyTable[newKey].Add(p);
                    
                }
            }
        }
        public void getHTML(webPage p) // fetches the HTML for a given webpage. 
        {
            WebClient w = new WebClient();
            Stream newStream = w.OpenRead(p.url);
            StreamReader newStreamReader = new StreamReader(newStream);
            p.allHTML = newStreamReader.ReadToEnd();
        }
    }

}
