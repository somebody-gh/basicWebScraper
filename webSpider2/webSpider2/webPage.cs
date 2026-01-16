using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace webSpider2
{
    internal class webPage
    {
        // the url of the webpage
        public string url;

        // any keywords associated with the webpage
        public List<string> keywords = new List<string>();

        // the html code of the webpage
        public string allHTML;

        // a list of all outgoing links on the website.
        public List<string> links = new List<string>(); 

        public string getProtocol() // returns the protocol of the url (http or https).
        {
            return Regex.Match(this.url, "^http[s]:").Value;
        }

        public string getDomain() // returns the domain of the url.
        {
            return Regex.Match(this.url, "^http[s]:\\/\\/[^\\/]+").Value;
        }

        public string getPath() // gets any additional paths to the webpage.
        {
            string domain = this.getDomain();
            string path = this.url.Replace(domain, "");
            string[] paths = path.Split('/');
            path = "";
            for (int i = 0; i < paths.Length-1; i++)
            {
                path += paths[i] + "/";
            }
            return path;
        }
    }
}
